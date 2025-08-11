using System.Text.RegularExpressions;
using Domain;
using BCrypt.Net;
namespace Infrastructure.Services

{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _dbContext;

        public UserService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public RegisterResultDto Register(string name, string email, string password)
        {
            if (!IsEmailValid(email))
                return new RegisterResultDto { Success = false, Message = "Geçersiz e-mail formatı." };

            if (!IsPasswordValid(password))
                return new RegisterResultDto { Success = false, Message = "Şifre en az 8 karakter, büyük harf, küçük harf, rakam ve özel karakter içermelidir." };

            if (_dbContext.Users.Any(u => u.Email == email))
                return new RegisterResultDto { Success = false, Message = "Bu email adresi zaten kayıtlı." };

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new User
            {
                Name = name,
                Email = email,
                PasswordHash = hashedPassword
            };

            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();

            return new RegisterResultDto
            {
                Success = true,
                Message = "Kayıt başarılı.",
                User = new UserDto { Name = user.Name, Email = user.Email }
            };
        }

        public User? Login(string email, string password)
        {
            var user = _dbContext.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return null;

            var isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!isPasswordCorrect) return null;

            return user;
        }

        // 📌 Gelişmiş email format kontrolü
        private bool IsEmailValid(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // 📌 Güçlü şifre kontrolü: 8 karakter, büyük harf, küçük harf, rakam, özel karakter
        private bool IsPasswordValid(string password)
        {
            return Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&.])[A-Za-z\d@$!%*?&.]{8,}$");
        }
    }
}
