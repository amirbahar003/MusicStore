using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Entities;
using MusicStore.Domain.Enums;

namespace MusicStore.Application.Interface.Auth.Repositories
{
    public interface IOtpRepository
    {
        Task AddAsync(OtpCode otpCode);

        Task<OtpCode?> GetLatestByMobileNumberAsync(string mobileNumber);

        Task UpdateAsync(OtpCode otpCode);

        Task<OtpCode?> GetByVerificationTokenHashAsync(string tokenHash);

        Task<OtpCode?> GetLatestByMobileNumberAsync(string mobileNumber,OtpPurpose purpose);

        Task<OtpCode?> GetByVerificationTokenHashAsync(string tokenHash,OtpPurpose purpose);

    }
}
