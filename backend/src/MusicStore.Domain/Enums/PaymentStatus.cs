using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Domain.Enums
{
    public enum PaymentStatus
    {
        Pending = 1,
        WaitingForAdminApproval = 2,
        Approved = 3,
        Rejected = 4,
        Failed = 5
    }
}
