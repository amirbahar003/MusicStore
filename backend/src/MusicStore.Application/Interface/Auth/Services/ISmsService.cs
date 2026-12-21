using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Application.Interface.Auth.Services
{
    public interface ISmsService
    {
        Task SendOtpAsync(string mobileNumber, string code);
    }
}
