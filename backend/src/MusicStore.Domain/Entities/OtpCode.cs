using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Common;
using MusicStore.Domain.Enums;

namespace MusicStore.Domain.Entities
{
    public class OtpCode: BaseEntity
    {
        public string MobileNumber { get; set; } = string.Empty;

        public string CodeHash { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; } = false;
        public string? VerificationTokenHash { get; set; }

        public DateTime? VerificationTokenExpiresAt { get; set; }

        public OtpPurpose Purpose { get; set; } = OtpPurpose.Registration;

    }
}
