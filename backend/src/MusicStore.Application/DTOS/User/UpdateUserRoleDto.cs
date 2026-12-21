using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Enums;

namespace MusicStore.Application.DTOS.User
{
    public class UpdateUserRoleDto
    {
        public UserRole Role { get; set; }
    }
}
