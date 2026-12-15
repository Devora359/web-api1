using Microsoft.AspNetCore.Mvc;
using Services;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class passwordController : ControllerBase
    {
        IStromgPassUserService stromgPassService;

        public passwordController(IStromgPassUserService stromgPassService)
        {
            this.stromgPassService = stromgPassService;
        }

        // POST api/<passwordController>
        [HttpPost]
        public IActionResult Post([FromBody] string password)
        {
            return Ok(stromgPassService.GetStrongPass(password));
        }
    }
}
