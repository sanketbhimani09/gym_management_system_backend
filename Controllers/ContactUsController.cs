using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactUsController : ControllerBase
    {
        private readonly ContactUsRepository _contactUsRepository;
        public ContactUsController(ContactUsRepository contactUsRepository)
        {
            _contactUsRepository = contactUsRepository;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GetAllMessages()
        {
            var countries = _contactUsRepository.GetAll();
            return Ok(countries);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteMessages(int id)
        {
            var message = _contactUsRepository.Delete(id);
            if (!message)
            {
                return NotFound();
            }
            return NoContent();
        }   

        [HttpPost]
        public IActionResult AddNewmessage([FromBody] ContactUsModel contactUsModel)
        {
            if (contactUsModel == null)
            {
                return BadRequest();
            }
            bool isInserted = _contactUsRepository.Insert(contactUsModel);
            if (isInserted)
            {
                return Ok(new { message = "message Added successfully." });
            }
            return NoContent();
        }
    }
}
