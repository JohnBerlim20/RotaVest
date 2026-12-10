using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RotaVest.Filters
{
    public class UsuarioLogadoAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var usuarioId = context.HttpContext.Session.GetInt32("UsuarioId");

            if (!usuarioId.HasValue)
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Login",
                    null
                );
            }
        }
    }
}
