using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemUserController : ControllerBase
    {
        private readonly SystemUserRepository _systemUsersRepository;

        public SystemUserController(SystemUserRepository systemUsersRepository)
        {
            _systemUsersRepository = systemUsersRepository;
        }

        // GET: api/SystemUsers
        [HttpGet]
        public IActionResult GetAllSystemUsers()
        {
            var users = _systemUsersRepository.GetAll();
            return Ok(users);
          
        }

        [HttpGet("{id}")]
        public IActionResult GetSystemUserById(int id)
        {
            var user = _systemUsersRepository.GetById(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }
            return Ok(user);
        }

        // PUT: api/SystemUsers/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateSystemUser(int id, [FromBody] SystemUserModel systemUserModel)
        {
            if (systemUserModel == null || id != systemUserModel.SystemUserID)
            {
                return BadRequest("User data is invalid.");
            }

            bool isUpdated = _systemUsersRepository.Update(systemUserModel);
            if (isUpdated)
            {
                return Ok(new { message = "User updated successfully." });
            }

            return NotFound("User not found.");
        }
    }
}
