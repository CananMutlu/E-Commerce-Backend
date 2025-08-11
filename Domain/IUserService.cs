using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public interface IUserService
    {

      public  RegisterResultDto Register(string name, string email, string password); // YENİ DTO TANIMLADIM HATA MESAJLARINI AYRI AYRI VEREBİLMEK İÇİN (DÖNÜŞ TİPİ İÇİN)
        public User? Login(string email, string password);

    }
}
