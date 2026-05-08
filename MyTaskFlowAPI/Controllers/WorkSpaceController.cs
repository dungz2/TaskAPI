using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyTaskFlowAPI.DTOs.WorkSpaces;
using MyTaskFlowAPI.Models;
using MyTaskFlowAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MyTaskFlowAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class WorkSpaceController : BaseController
    {
        private readonly IWorkSpaceService _workSpaceService;
        public WorkSpaceController(IWorkSpaceService workSpaceService)
        {
            _workSpaceService = workSpaceService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkSpaceDTO>>> GetWorkSpaces()
        {
            var currentUser = GetCurrentUser();
            IEnumerable<WorkSpaceDTO> list;

            if (currentUser.IsAdmin)
            {
                list = await _workSpaceService.GetAllWorkSpacesAsync();
            }
            else
            {
                list = await _workSpaceService.GetWorkSpacesByUserAsync(currentUser.Id);
            }

            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkSpaceDTO>> GetWorkSpace(Guid id)
        {
            var ws = await _workSpaceService.GetWorkSpaceAsync(id);
            if (ws == null) return NotFound();
            return ws;
        }

        [HttpPost]
        public async Task<ActionResult<WorkSpace>> PostWorkSpace(WorkSpace ws)
        {
            var currentUser = GetCurrentUser();
            var created = await _workSpaceService.CreateWorkSpaceAsync(ws, currentUser.Id);
            return CreatedAtAction(nameof(GetWorkSpace), new { id = created.ID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkSpace(Guid id, WorkSpace ws)
        {
            if (id != ws.ID) return BadRequest();
            try
            {
                var currentUser = GetCurrentUser();
                await _workSpaceService.UpdateWorkSpaceAsync(ws, currentUser.Id);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkSpace(Guid id)
        {
            try
            {
                var currentUser = GetCurrentUser();
                await _workSpaceService.DeleteWorkSpaceAsync(id, currentUser.Id);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
