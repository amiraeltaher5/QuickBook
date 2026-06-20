using Microsoft.AspNetCore.Mvc.Filters;

namespace QuickBookPro.Filters
{
    public class LogActionFilter : Attribute, IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var actionName = context.RouteData.Values["action"]?.ToString();
            var userName = context.HttpContext.User.Identity?.Name ?? "Anonymous";
            var time = DateTime.Now.ToString("HH:mm:ss");

            var log = $"[{time}] User: {userName} → Accessed: {actionName}";

            var logs = context.HttpContext.Session.GetString("Logs") ?? "";
            logs = log + "\n" + logs;
            context.HttpContext.Session.SetString("Logs", logs);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}