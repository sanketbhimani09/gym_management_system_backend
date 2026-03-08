using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        private readonly TrainerRepository _trainerRepository;

        public TrainerController(TrainerRepository trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        [HttpGet]
        public IActionResult GetAllTrainers()
        {
            var trainers = _trainerRepository.SelectAll();
            return Ok(trainers);
        }

        [HttpGet("{id}")]
        public IActionResult GetTrainers(int id) 
        {
            var trainers = _trainerRepository.SelectByBranch(id);
            return Ok(trainers);
        }

        [HttpPost]
        public IActionResult InsertTrainer([FromBody] TrainerModel trainer)
        {
            if (trainer == null)
            {
                return BadRequest("Trainer is null.");
            }

            _trainerRepository.Insert(trainer);
            return Ok(new { message = "Trainer inserted successfully." });
        }

        [HttpPut]
        public IActionResult UpdateTrainer([FromBody] TrainerModel trainer)
        {
            if (trainer == null || trainer.TrainerID <= 0)
            {
                return BadRequest("Invalid Trainer.");
            }

            _trainerRepository.Update(trainer);
            return Ok(new { message = "Trainer updated successfully." });
        }

        [HttpDelete("{trainerID}")]
        public IActionResult DeleteTrainer(int trainerID)
        {
            if (trainerID <= 0)
            {
                return BadRequest("Invalid Trainer ID.");
            }

            _trainerRepository.Delete(trainerID);
            return Ok(new { message = "Trainer deleted successfully." });
        }
    }
}
