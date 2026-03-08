using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Manu_Track.Filters
{
    /// <summary>
    /// Authorization filter to check user role without repeating code in every controller
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeRoleAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _requiredRoles;

        public AuthorizeRoleAttribute(params string[] roles)
        {
            _requiredRoles = roles.Select(r => r.ToLower()).ToArray();
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var userRole = context.HttpContext.Session.GetString("UserRole")?.ToLower();
            var userId = context.HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (_requiredRoles.Length > 0 && !_requiredRoles.Contains(userRole))
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
