using API_G02.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_G02.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        // MVC
        // 1- Primitive : form data - Routing values - Query string - default value
        // 2- Complex : same
        // APi 
        // 1- Primitive : Req Header(Path) >> Routing - query string
        // 2- Complex : Req body

        // How - cases - Customize >> Business case self 
        [HttpGet("{Age:int?}/{name:alpha?}")]
        // /api/test/Age/name  >> required/optional
        // /Cont/action/Id(optional)
        public IActionResult TestOne(int Age,string? name)
        {
            return Ok();
        }

        [HttpPost("{Name}")]
        public IActionResult testTwo([FromQuery]Department Dept,string Name)
        {
            return Ok();
        }
    }
}
