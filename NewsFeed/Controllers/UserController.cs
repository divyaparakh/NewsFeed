using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NewsFeed.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // GET: api/User
        [HttpGet]
        public IActionResult GetUsers()
        {
            // Placeholder for getting users logic
            return Ok(new[] { "User1", "User2", "User3" });
        }
        // GET: api/User/5
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            // Placeholder for getting a specific user logic
            return Ok($"User{id}");
        }
        // POST: api/User
        [HttpPost]
        public IActionResult CreateUser([FromBody] string user)
        {
            // Placeholder for creating a user logic
            return CreatedAtAction(nameof(GetUser), new { id = 1 }, user);
        }
        // PUT: api/User/5
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] string user)
        {
            // Placeholder for updating a user logic
            return NoContent();
        }
        // DELETE: api/User/5
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            // Placeholder for deleting a user logic
            return NoContent();
        }
    }
}
