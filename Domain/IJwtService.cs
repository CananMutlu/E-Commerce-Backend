using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public interface IJwtService
    {
        string CreateAccessToken(User user);
        (string token, DateTime expires) CreateRefreshToken();



    }
}
