using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassesController : ControllerBase
    {
        private readonly ClassesRepository _classesRepository;

        public ClassesController(ClassesRepository classesRepository)
        {
            _classesRepository = classesRepository;
        }

        // GET: api/Classes
        [HttpGet]
        public IActionResult GetAllClasses()
        {
            var classes = _classesRepository.GetAll();
            return Ok(classes);
        }

        // POST: api/Classes
        //[Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddNewClass([FromBody] ClassesModel classesModel)
        {
            if (classesModel == null)
            {
                return BadRequest("Class data is null.");
            }

            bool isInserted = _classesRepository.Insert(classesModel);
            if (isInserted)
            {
                return Ok(new { message = "Class added successfully." });
            }

            return StatusCode(500, "An error occurred while adding the class.");
        }

        //[Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateClass(int id, [FromBody] ClassesModel classesModel)
        {
            if (classesModel == null || id != classesModel.ClassID)
            {
                return BadRequest("Class data is invalid.");
            }

            bool isUpdated = _classesRepository.Update(classesModel);
            if (isUpdated)  
            {
                return Ok(new { message = "Class updated successfully." });
            }

            return NotFound("Class not found.");
        }

        // DELETE: api/Classes/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteClass(int id)
        {
            bool isDeleted = _classesRepository.Delete(id);
            if (isDeleted)
            {
                return NoContent();
            }

            return NotFound("Class not found.");
        }
    }
}
