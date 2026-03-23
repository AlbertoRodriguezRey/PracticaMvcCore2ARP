using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace PracticaMvcCore2ARP.Filters
{
    public class AuthorizeLibrosAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            string controller = context.RouteData.Values["controller"].ToString();
            string action = context.RouteData.Values["action"].ToString();

            var idproducto = context.HttpContext.Request.Query["idproducto"];
            var accion = context.HttpContext.Request.Query["accion"];
            var id = context.RouteData.Values["id"];

            ITempDataProvider tempData = context.HttpContext.RequestServices.GetService<ITempDataProvider>();

            var TempData = tempData.LoadTempData(context.HttpContext);

            TempData["controller"] = controller;
            TempData["action"] = action;

            if (id != null)
            {
                TempData["id"] = id;
            }
            else
            {
                TempData.Remove("id");
            }

            tempData.SaveTempData(context.HttpContext, TempData);
            if (user.Identity.IsAuthenticated == false)
            {
                context.Result = this.GetRoute("Managed", "Login");
            }
        }

        private RedirectToRouteResult GetRoute(string controller, string accion)
        {
            RouteValueDictionary ruta = new RouteValueDictionary(
                new { controller = controller, action = accion }
                );
            RedirectToRouteResult result = new RedirectToRouteResult(ruta);
            return result;
        }
    }
}
