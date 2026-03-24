using ItemProcessingSystem.Models;

namespace ItemProcessingSystem.Services
{
    /// <summary>
    /// Interface for authentication operations.
    /// 
    /// WHY an interface?
    /// - Enables Dependency Injection (swap implementations easily)
    /// - Makes unit testing possible (mock this in tests)
    /// - Follows the "D" in SOLID: Depend on abstractions, not concretions
    /// 
    /// INTERVIEW TIP: Always mention that interfaces enable testability
    /// and follow the Dependency Inversion Principle.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Validates user credentials against the database.
        /// Returns the User object if valid, null if invalid.
        /// </summary>
        User ValidateUser(string email, string password);

        /// <summary>
        /// Registers a new user with the given credentials.
        /// </summary>
        void RegisterUser(string email, string password);

        /// <summary>
        /// Checks if an email is already registered.
        /// </summary>
        bool EmailExists(string email);
    }
}
