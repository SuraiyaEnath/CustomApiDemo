using Microsoft.AspNetCore.Mvc;
using CustomApiDemo.Exceptions;

namespace CustomApiDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        // GET /api/test?throwError=true
        [HttpGet]
        public IActionResult Test([FromQuery] bool? throwError)
        {
            if (throwError == true)
            {
                
                throw new BadRequestForBusinessException("You triggered a business rule error.");
            }

            return Ok(new { message = "Success" });
        }
    }
}
