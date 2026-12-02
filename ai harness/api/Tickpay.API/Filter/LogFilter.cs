using Microsoft.AspNetCore.Mvc.Filters;

namespace templateAPI.Filter
{
    public class LogFilter : Attribute, IActionFilter
    {

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var path = context.HttpContext.Request.Path.Value;
            var pas = Newtonsoft.Json.JsonConvert.SerializeObject(context.ActionArguments);
           
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            var Result = context.Result;
        
        }
    }
}
    