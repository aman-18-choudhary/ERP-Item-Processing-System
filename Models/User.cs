using System.ComponentModel.DataAnnotations;

namespace ItemProcessingSystem.Models
{
    /// <summary>
    /// Represents a user in the system.
    /// Maps to the Users table in the database.
    /// WHY: Simple authentication — stores credentials for login.
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(256)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(256)]
        public string Password { get; set; }
    }
}
