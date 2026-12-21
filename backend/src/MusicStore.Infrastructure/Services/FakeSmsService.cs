using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MusicStore.Application.Interface.Auth.Services;

namespace MusicStore.Infrastructure.Services
{
    public class FakeSmsService:ISmsService
    {
        private readonly ILogger<FakeSmsService> _logger;

        public FakeSmsService(ILogger<FakeSmsService> logger)
        {
            _logger = logger;
        }

        public Task SendOtpAsync(string mobileNumber, string code)
        {
            _logger.LogInformation("Fake SMS sent to {MobileNumber}. OTP: {Code}",mobileNumber,code);

            return Task.CompletedTask;
        }
    }
}
