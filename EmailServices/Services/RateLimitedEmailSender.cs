using EmailServices.Interface;

namespace EmailServices.Services
{
    public class SmartRateLimitedEmailSender : IEmailSender
    {
        private readonly IEmailSender _emailSender;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private DateTime _lastSent = DateTime.MinValue;
        private readonly TimeSpan _delayBetweenEmails;
        private readonly int _maxEmailsPerHour;
        private readonly Queue<DateTime> _sentTimes = new Queue<DateTime>();

        public SmartRateLimitedEmailSender(IEmailSender emailSender,
            TimeSpan? delayBetweenEmails = null,
            int maxEmailsPerHour = 100)
        {
            _emailSender = emailSender;
            _delayBetweenEmails = delayBetweenEmails ?? TimeSpan.FromSeconds(2);
            _maxEmailsPerHour = maxEmailsPerHour;
        }

        public async Task SendEmailAsync(string email, string subject, string body)
        {
            await _semaphore.WaitAsync();
            try
            {
                // Clean old timestamps (older than 1 hour)
                var oneHourAgo = DateTime.UtcNow.AddHours(-1);
                while (_sentTimes.Count > 0 && _sentTimes.Peek() < oneHourAgo)
                {
                    _sentTimes.Dequeue();
                }

                // Check hourly limit
                if (_sentTimes.Count >= _maxEmailsPerHour)
                {
                    var oldest = _sentTimes.Peek();
                    var waitTime = oldest.AddHours(1) - DateTime.UtcNow;
                    if (waitTime > TimeSpan.Zero)
                    {
                        await Task.Delay(waitTime);
                        _sentTimes.Dequeue(); // Remove the oldest after waiting
                    }
                }

                // Rate limit between individual emails
                var timeSinceLastEmail = DateTime.UtcNow - _lastSent;
                if (timeSinceLastEmail < _delayBetweenEmails)
                {
                    await Task.Delay(_delayBetweenEmails - timeSinceLastEmail);
                }

                await _emailSender.SendEmailAsync(email, subject, body);

                _lastSent = DateTime.UtcNow;
                _sentTimes.Enqueue(_lastSent);
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}

//This rate limiter acts as an insurance policy against hitting provider limits. 
//    It's especially crucial for free Gmail accounts where limits are strict and 
//    violations can have serious consequences for your account.
