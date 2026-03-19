using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using System.Text.RegularExpressions;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private static List<User> users = new List<User>();
        private static int nextId = 1;

        // GET all users
        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(users);
        }

        // GET user by ID
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                    return NotFound($"User with ID {id} not found");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        // POST create user
        [HttpPost]
        public IActionResult CreateUser(User newUser)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(newUser.Name))
                    return BadRequest("Name is required");

                if (!IsValidEmail(newUser.Email))
                    return BadRequest("Invalid email format");

                newUser.Id = nextId++;
                users.Add(newUser);

                return CreatedAtAction(nameof(GetUser), new { id = newUser.Id }, newUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        // PUT update user
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, User updatedUser)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                    return NotFound($"User with ID {id} not found");

                if (string.IsNullOrWhiteSpace(updatedUser.Name))
                    return BadRequest("Name cannot be empty");

                if (!IsValidEmail(updatedUser.Email))
                    return BadRequest("Invalid email");

                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        // DELETE user
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                    return NotFound($"User with ID {id} not found");

                users.Remove(user);
                return Ok("User deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        // Email validation helper
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;

            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}