using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserRepository _repo;

        public UsersController(UserRepository repo)
        {
            _repo = repo;
        }

        // GET: api/users
        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(_repo.GetAll());
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _repo.GetById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // Test: Get all users: curl -X GET http://localhost:5000/api/users
        // Test: Get user by ID: curl -X GET http://localhost:5000/api/users/1

        // POST: api/users
        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            var created = _repo.Add(user);
            return CreatedAtAction(nameof(GetUser), new { id = created.Id }, created);
        }

        // Test:create a new user:
        //  curl -X POST http://localhost:5000/api/users \
        // -H "Content-Type: application/json" \
        // -d '{"firstName":"John","lastName":"Doe","email":"john@example.com"}'


        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, User user)
        {
            var updated = _repo.Update(id, user);
            if (!updated) return NotFound();
            return NoContent();
        }

        // Test: update an existing user: 
        // curl -X PUT http://localhost:5000/api/users/1 \
        // -H "Content-Type: application/json" \
        // -d '{"firstName":"Johnny","lastName":"Doe","email":"johnny@example.com"}'


        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var deleted = _repo.Delete(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        // Test: delete a user by ID:
        // curl -X DELETE http://localhost:5000/api/users/1
    }
}
