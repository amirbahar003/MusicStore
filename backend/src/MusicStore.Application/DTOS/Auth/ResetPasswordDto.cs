using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Application.DTOS.Auth
{
    public class ResetPasswordDto
    {
        public string ResetToken { get; set; } = string.Empty;

        public string NewPassword { get; set; } = string.Empty;
    }
}
