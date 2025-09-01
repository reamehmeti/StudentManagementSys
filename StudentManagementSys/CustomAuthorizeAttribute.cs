using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace StudentManagementSys
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);
            if (filterContext.Result is HttpUnauthorizedResult)
            {
                var route_values = new RouteValueDictionary
                {
                    ["controller"] = "Account"
                };
                if (filterContext.HttpContext.User.Identity.IsAuthenticated)
                {
                    route_values["action"] = "Denied";
                }
                else
                {
                    route_values["action"] = "Login";
                    route_values["returnUrl"] = filterContext.HttpContext.Request.Url.PathAndQuery;
                }
                filterContext.Result = new RedirectToRouteResult(route_values);
            }
        }
    }
}