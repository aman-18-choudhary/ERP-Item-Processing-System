using System.Web.Mvc;
using System.Web.Routing;

namespace ItemProcessingSystem
{
    /// <summary>
    /// Configures URL routing for the MVC application.
    /// 
    /// WHY routing matters:
    /// Routes map incoming URLs to Controller Actions.
    /// e.g., /Item/Edit/5 → ItemController.Edit(id: 5)
    /// 
    /// The default route pattern: {controller}/{action}/{id}
    /// </summary>
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Account", action = "Login", id = UrlParameter.Optional }
            );
        }
    }
}
