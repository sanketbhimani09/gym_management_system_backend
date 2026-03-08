using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembershipPlansController : ControllerBase
    {
        private readonly MembershipPlansRepository _repository;

        public MembershipPlansController(MembershipPlansRepository repository)
        {
            _repository = repository;
        }

        // GET: api/MembershipPlans
        [HttpGet]
        public IActionResult GetAllPlans()
        {
            var plans = _repository.GetAll();
            return Ok(plans);
        }

        // POST: api/MembershipPlans
        [HttpPost]
        public IActionResult AddPlan([FromBody] MembershipPlanModel plan)
        {
            if (plan == null)
            {
                return BadRequest("Plan data is null.");
            }

            bool isInserted = _repository.Insert(plan);
            if (isInserted)
            {
                return Ok(new { message = "Membership plan added successfully." });
            }

            return StatusCode(500, "An error occurred while adding the membership plan.");
        }

        // PUT: api/MembershipPlans/{id}
        [HttpPut("{id}")]
        public IActionResult UpdatePlan(int id, [FromBody] MembershipPlanModel plan)
        {
            if (plan == null || id != plan.MembershipPlanID)
            {
                return BadRequest("Plan data is invalid.");
            }

            bool isUpdated = _repository.Update(plan);
            if (isUpdated)
            {
                return Ok(new { message = "Membership plan updated successfully." });
            }

            return NotFound("Membership plan not found.");
        }

        // DELETE: api/MembershipPlans/{id}
        [HttpDelete("{id}")]
        public IActionResult DeletePlan(int id)
        {
            bool isDeleted = _repository.Delete(id);
            if (isDeleted)
            {
                return NoContent();
            }

            return NotFound("Membership plan not found.");
        }
    }
}
