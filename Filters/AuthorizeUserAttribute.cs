using System.Web.Mvc;
using System.Web.Routing;

namespace ItemProcessingSystem.Filters
{
    /// <summary>
    /// Custom authorization filter that checks if a user is logged in.
    /// 
    /// WHY a custom filter instead of checking Session in every action?
    ///   ❌ Without filter: You'd write if(Session["UserId"] == null) in EVERY action
    ///   ✅ With filter:    Just add [AuthorizeUser] on the controller — DRY principle!
    /// 
    /// HOW IT WORKS:
    ///   1. Before EVERY action in the decorated controller runs,
    ///      OnActionExecuting fires first
    ///   2. It checks if UserId exists in Session
    ///   3. If not → redirect to login page
    ///   4. If yes → let the action run normally
    /// 
    /// USAGE:
    ///   [AuthorizeUser]
    ///   public class ItemController : Controller { ... }
    /// </summary>
    public class AuthorizeUserAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["UserId"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "Login" }
                    });
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
