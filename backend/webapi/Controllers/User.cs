using Microsoft.AspNetCore.Mvc;
using webapi.Models;

namespace webapi.Controllers
{
    [ApiController]
    [Route("users")]
    public class UserController : ControllerBase
    {
        public static List<User> s_users = [new("レオ", 27), new("ヒロト", 24), new("カホ", 32), new("ナホミ", 21)];

        [HttpGet("all")]
        public IActionResult GetAllUsers()
            => Ok(s_users);
    }
}
