using Microsoft.AspNetCore.Mvc;

namespace msServer.Controller
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new[] { "user1", "user2" });
        }


        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { id, name = "user" + id });
        }

        [HttpPost]
        public IActionResult Create([FromBody] object body)
        {
            return Ok("created");
        }
    }
}
