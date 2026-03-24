using System.Web.Mvc;
using ItemProcessingSystem.Models;
using ItemProcessingSystem.Services;
using ItemProcessingSystem.ViewModels;

namespace ItemProcessingSystem.Controllers
{
    /// <summary>
    /// Handles user authentication (Login, Logout, Register).
    /// 
    /// ARCHITECTURE NOTE:
    /// This controller is intentionally THIN. It:
    ///   1. Receives HTTP requests
    ///   2. Validates ModelState
    ///   3. Delegates to AuthService for business logic
    ///   4. Returns appropriate Views/Redirects
    /// 
    /// No database queries or business rules belong here!
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController()
        {
            // In a production app, use Dependency Injection (Unity/Ninject)
            // to inject IAuthService. For now, we instantiate manually.
            _authService = new AuthService(new AppDbContext());
        }

        // ─── LOGIN ───────────────────────────────────────────────────

        /// <summary>
        /// GET: /Account/Login
        /// Shows the login form.
        /// </summary>
        [HttpGet]
        public ActionResult Login()
        {
            // If already logged in, go to dashboard
            if (Session["UserId"] != null)
                return RedirectToAction("Index", "Item");

            return View(new LoginViewModel());
        }

        /// <summary>
        /// POST: /Account/Login
        /// Processes the login form submission.
        /// 
        /// PATTERN: POST-REDIRECT-GET
        /// On success → Redirect (prevents form resubmission on refresh)
        /// On failure → Return same View with errors (user stays on form)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]  // Prevents CSRF attacks!
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _authService.ValidateUser(model.Email, model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            // Store user info in Session
            // Session lives on the server, tied to browser cookie
            Session["UserId"] = user.Id;
            Session["UserEmail"] = user.Email;

            TempData["Success"] = "Welcome back, " + user.Email + "!";
            return RedirectToAction("Index", "Item");
        }

        // ─── REGISTER ────────────────────────────────────────────────

        [HttpGet]
        public ActionResult Register()
        {
            if (Session["UserId"] != null)
                return RedirectToAction("Index", "Item");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_authService.EmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(model);
            }

            _authService.RegisterUser(model.Email, model.Password);

            TempData["Success"] = "Registration successful! Please login.";
            return RedirectToAction("Login");
        }

        // ─── LOGOUT ──────────────────────────────────────────────────

        public ActionResult Logout()
        {
            Session.Clear();
            TempData["Success"] = "You have been logged out.";
            return RedirectToAction("Login");
        }
    }
}
