using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;

namespace CustomApiDemo.Filters
{
    public class AddCustomHeaderActionFilter : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            
            if (context.HttpContext.Response.StatusCode >= 200 &&
                context.HttpContext.Response.StatusCode < 300)
            {
                if (!context.HttpContext.Response.Headers.ContainsKey("X-Custom-Header"))
                {
                    context.HttpContext.Response.Headers.Add("X-Custom-Header", new StringValues("CustomApiDemo"));
                }
            }

            base.OnResultExecuting(context);
        }
    }
}
