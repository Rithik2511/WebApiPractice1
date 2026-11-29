using Microsoft.AspNetCore.Mvc;
namespace UI.Areas.Login.Controllers
{
    [Area("Login")]
    [ApiController]
    [Route("api/[area]/[controller]")]
    public class AccountController : Controller
    {
        [HttpGet("Index")]
        public IActionResult Index()
        {
            return Json("Hello From Rithik");
        }
    }
}
