using MyTaskFlowAPI.DTOs.WorkSpaces;
using MyTaskFlowAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyTaskFlowAPI.Services
{
    public interface IWorkSpaceService
    {
        Task<WorkSpace> CreateWorkSpaceAsync(WorkSpace ws, Guid ownerId);

        Task<IEnumerable<WorkSpaceDTO>> GetWorkSpacesByUserAsync(Guid userId);

        Task<IEnumerable<WorkSpaceDTO>> GetAllWorkSpacesAsync();

        Task<WorkSpaceDTO?> GetWorkSpaceAsync(Guid id);

        Task UpdateWorkSpaceAsync(WorkSpace ws, Guid userId);

        Task DeleteWorkSpaceAsync(Guid id, Guid userId);

        Task AddMemberAsync(Guid workspaceId, Guid userId, int role, Guid currentUserId);

        Task<IEnumerable<WorkspaceMember>> GetMembersAsync(Guid workspaceId);
    }
}