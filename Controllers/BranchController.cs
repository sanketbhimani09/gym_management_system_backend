using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly BranchRepository _branchRepository;
        public BranchController(BranchRepository branchRepository)
        {
            _branchRepository = branchRepository;
        }

        [HttpGet]
        public IActionResult GetAllBranches()
        {
            var branches = _branchRepository.GetAll();
            return Ok(branches);
        }
        [HttpGet("{id}")]
        public IActionResult GetBranches(int id)
        {
            var branch = _branchRepository.GetByID(id);
            return Ok(branch);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBranch(int id)
        {
            var isDeleted = _branchRepository.Delete(id);
            if (!isDeleted)
            {
                return NotFound(new { message = $"Branch with ID {id} not found." });
            }
            return NoContent();
        }

        [HttpPost]
        public IActionResult AddNewBranch([FromBody] BranchModel branchModel)
        {
            if (branchModel == null)
            {
                return BadRequest(new { message = "Branch data is invalid." });
            }
            bool isInserted = _branchRepository.Insert(branchModel);
            if (isInserted)
            {
                return Ok(new { message = "Branch added successfully." });
            }
            return StatusCode(500, new { message = "Failed to add branch." });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBranch(int id, [FromBody] BranchModel branchModel)
        {
            if (branchModel == null || branchModel.BranchID != id)
            {
                return BadRequest(new { message = "Invalid branch data." });
            }
            bool isUpdated = _branchRepository.Edit(branchModel);
            if (isUpdated)
            {
                return Ok(new { message = "Branch updated successfully." });
            }
            return NotFound(new { message = $"Branch with ID {id} not found." });
        }
    }
}
