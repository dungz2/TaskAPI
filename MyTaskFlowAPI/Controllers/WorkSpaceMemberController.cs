using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyTaskFlowAPI.Models;
using MyTaskFlowAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace MyTaskFlowAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class WorkSpaceMemberController : ControllerBase
    {
        private readonly IWorkSpaceMemberService _memberService;
        public WorkSpaceMemberController(IWorkSpaceMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkspaceMember>>> GetMembers()
        {
            var list = await _memberService.GetMembersAsync();
            return Ok(list);
        }

        [HttpGet("workspace/{workspaceId}/user/{userId}")]
        public async Task<ActionResult<WorkspaceMember>> GetMember(Guid workspaceId, Guid userId)
        {
            var member = await _memberService.GetMemberAsync(workspaceId, userId);
            if (member == null) return NotFound();
            return member;
        }

        [HttpPost]
        public async Task<ActionResult<WorkspaceMember>> PostMember(WorkspaceMember member)
        {
            var created = await _memberService.AddMemberAsync(member);
            return CreatedAtAction(nameof(GetMember), new { workspaceId = created.WORKSPACEID, userId = created.USERID }, created);
        }

        [HttpDelete("workspace/{workspaceId}/user/{userId}")]
        public async Task<IActionResult> DeleteMember(Guid workspaceId, Guid userId)
        {
            try
            {
                await _memberService.DeleteMemberAsync(workspaceId, userId);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
