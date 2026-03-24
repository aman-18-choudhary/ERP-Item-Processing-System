using System.ComponentModel.DataAnnotations;

namespace ItemProcessingSystem.ViewModels
{
    /// <summary>
    /// ViewModel for the Login page.
    /// 
    /// WHY use a ViewModel instead of the User model?
    /// - The User model has an Id field that the login form doesn't need
    /// - ViewModels carry ONLY what the View needs — nothing more
    /// - This prevents "over-posting" attacks where a malicious user 
    ///   could submit extra form fields to modify data they shouldn't
    /// 
    /// INTERVIEW TIP: Explain the difference between Models and ViewModels.
    /// Models = database shape. ViewModels = UI shape.
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }
}
