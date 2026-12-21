using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStore.Application.Exrensions
{
    public class InvalidObjectIdException :Exception
    {
        public InvalidObjectIdException(string message)
    : base(message)
        {
        }
    }
}
