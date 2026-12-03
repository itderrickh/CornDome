using Microsoft.AspNetCore.Mvc;

namespace CornDome.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok(new {
                status = "Ok"
            });
        }
    }
}
