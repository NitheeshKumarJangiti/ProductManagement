using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserMangement1.Models;

namespace UserMangement1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public UserController(ApplicationDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _dbContext.Users.ToList();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _dbContext.Users.Find(id);

            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpPut]
        public IActionResult UpdateUser(User user)
        {
            var existingUser = _dbContext.Users.Find(user.Id);

            if (existingUser == null)
            {
                return NotFound();
            }

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            _dbContext.SaveChanges();
            return  Ok(existingUser);

        }

        [HttpDelete]
        public IActionResult DeleteUser(int id)
        {
            var existingUser = _dbContext.Users.Find(id);

            if (existingUser == null)
            {
                return NotFound();
            }

            _dbContext.Users.Remove(existingUser);
            _dbContext.SaveChanges();
            return NoContent();
        }
    }
}
