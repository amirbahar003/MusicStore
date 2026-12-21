using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Application.DTOS.Auth;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Auth.Services
{
    public interface IAuthServices
    {
        Task<User?> GetCurrentUserAsync(string userId);
        Task RequestOtpAsync(RequestOtpDto dto);

        Task<string> VerifyOtpAsync(VerifyOtpDto dto);

        Task<string> CompleteRegistrationAsync(CompleteRegistrationDto dto);

        Task <string> LoginAsync(LoginDto dto);

        Task ForgotPasswordAsync(ForgotPasswordDto dto);

        Task<string> VerifyForgotPasswordAsync(VerifyForgotPasswordDto dto);

        Task ResetPasswordAsync(ResetPasswordDto dto);
    }
}
