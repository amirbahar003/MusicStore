using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicStore.Domain.Entities;

namespace MusicStore.Application.Interface.Auth.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
