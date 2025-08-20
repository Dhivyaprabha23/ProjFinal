using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InvestmentPortfolioManagementApp.Filters
{
    public class AuthorizeAdminFilterAttribute : ActionFilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string username = context.HttpContext.Session.GetString("username");
            if(username!="Admin")
            {
                context.HttpContext.Session.SetString("Error","Unauthorized Access! Contact Administrator for using the resource with administrative priviledges!!");
                context.Result = new ViewResult
                {
                    ViewName = "Error"
                };
            }
        }
    }
}
