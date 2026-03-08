using GymManagementSystem.Data;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly MembersRepository _memberRepository;

        public MembersController(MembersRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        // GET: api/member
        [HttpGet]
        public IActionResult GetAllMembers()
        {
            var members = _memberRepository.GetAll();
            return Ok(members);
        }

        [HttpGet("{SystemUserID}")]
        public IActionResult BranchWiseAllMembers(int SystemUserID)
        {
            var members=_memberRepository.GetAllByBranch(SystemUserID);
            return Ok(members);
        }

        // POST: api/member
        [HttpPost]
        public IActionResult CreateMember([FromBody] RegisterMember registerMember)
        {
            if (registerMember == null)
            {
                return BadRequest("Invalid data.");
            }

            bool isInserted = _memberRepository.Insert(registerMember);
            if (isInserted)
            {
                return Ok("Member created successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while creating the member.");
            }
        }

        // DELETE: api/member/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteMember(int id)
        {
            bool isDeleted = _memberRepository.Delete(id);
            if (isDeleted)
            {
                return Ok("Member deleted successfully.");
            }
            else
            {
                return NotFound("Member not found.");
            }
        }

        // PUT: api/member
        [HttpPut("{id}")]
        public IActionResult EditMember(int id, [FromBody] RegisterMember registerMember)
        {
            if (registerMember == null)
            {
                return BadRequest("Invalid data.");
            }   

            bool isUpdated = _memberRepository.Edit(registerMember);
            if (isUpdated)
            {
                return Ok("Member details updated successfully.");
            }
            else
            {
                return StatusCode(500, "An error occurred while updating the member.");
            }
        }

        [HttpPost("UpdateMembershipPlan")]
        public IActionResult UpdateMembershipPlan([FromBody] UpdateMembershipPlanModel model)
        {
            if (model == null || model.MemberID <= 0 || model.MembershipPlanID <= 0)
            {
                return BadRequest("Invalid data.");
            }

            bool isUpdated = _memberRepository.UpdateMembershipPlan(model.MemberID, model.MembershipPlanID);

            if (isUpdated)
            {
                return Ok(new { message = "Membership Plan updated successfully." });
            }
            return StatusCode(500, "Error updating Membership Plan.");
        }

    }
}
