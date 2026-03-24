using System.Linq;
using ItemProcessingSystem.Models;

namespace ItemProcessingSystem.Services
{
    /// <summary>
    /// Implements authentication business logic.
    /// 
    /// WHY a Service Layer?
    /// Controllers should be THIN — they handle HTTP concerns (requests,
    /// responses, redirects). Business logic belongs in Services.
    /// 
    /// If you put validation and DB logic in controllers:
    ///   ❌ Code gets duplicated across controllers
    ///   ❌ Can't unit test business logic without HTTP context
    ///   ❌ Controllers become bloated and hard to maintain
    /// 
    /// With a Service Layer:
    ///   ✅ Business logic is centralized and reusable
    ///   ✅ Easy to unit test (just instantiate the service)
    ///   ✅ Controllers stay clean and focused
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public User ValidateUser(string email, string password)
        {
            // NOTE: In production, you would:
            // 1. Hash the input password with the same algorithm
            // 2. Compare the hash with the stored hash
            // Example: BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
            //
            // For this project, we use plain text comparison.
            // ALWAYS mention this trade-off in your interview!

            return _context.Users
                .FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public void RegisterUser(string email, string password)
        {
            // In production: hash the password before storing
            // var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new User
            {
                Email = email,
                Password = password  // plain text for demo purposes
            };

            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public bool EmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
    }
}
