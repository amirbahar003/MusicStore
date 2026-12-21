using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MusicStore.Application.Interface.Auth.Repositories;
using MusicStore.Domain.Entities;
using MusicStore.Domain.Enums;

namespace MusicStore.Infrastructure.Persistence.Repositories
{
    public class OtpRepository : IOtpRepository
    {
        private readonly IMongoCollection<OtpCode> _otpCodes;

        public OtpRepository(MongoDbContext context)
        {
            _otpCodes = context.Database.GetCollection<OtpCode>("OtpCodes");
        }
        public async Task AddAsync(OtpCode otpCode)
        {
            await _otpCodes.InsertOneAsync(otpCode);
        }

        public async Task<OtpCode?> GetByVerificationTokenHashAsync(string tokenHash)
        {
            return await _otpCodes.Find(x => x.VerificationTokenHash == tokenHash).FirstOrDefaultAsync();
        }

        public async Task<OtpCode?> GetByVerificationTokenHashAsync(string tokenHash,OtpPurpose purpose)
        {
            return await _otpCodes.Find(x =>x.VerificationTokenHash == tokenHash &&x.Purpose == purpose).FirstOrDefaultAsync();
        }

        public async Task<OtpCode?> GetLatestByMobileNumberAsync(string mobileNumber)
        {
            return await _otpCodes.Find(x => x.MobileNumber == mobileNumber).SortByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
        }

        public async Task<OtpCode?> GetLatestByMobileNumberAsync(
          string mobileNumber,
          OtpPurpose purpose)
        {
            return await _otpCodes.Find(x =>
                x.MobileNumber == mobileNumber &&
                x.Purpose == purpose
            )
            .SortByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();
        }
        public async Task UpdateAsync(OtpCode otpCode)
        {
            await _otpCodes.ReplaceOneAsync(x => x.Id == otpCode.Id,otpCode);
        }
    }
}
