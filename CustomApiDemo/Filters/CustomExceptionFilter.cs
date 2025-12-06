using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using CustomApiDemo.Exceptions;

namespace CustomApiDemo.Filters
{
    public class CustomExceptionFilter : ExceptionFilterAttribute
    {
        private readonly ILogger<CustomExceptionFilter> _logger;

        public CustomExceptionFilter(ILogger<CustomExceptionFilter> logger)
        {
            _logger = logger;
        }

        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is BadRequestForBusinessException ex)
            {
                _logger.LogWarning("Custom Exception handled: " + ex.Message);

                context.Result = new BadRequestObjectResult(new
                {
                    error = "BadRequestForBusiness",
                    message = ex.Message
                });

                context.ExceptionHandled = true;
            }
        }
    }
}
