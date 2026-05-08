using MyTaskFlowAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace MyTaskFlowAPI.Services
{
    public interface IWorkSpaceMemberService
    {
        Task<IEnumerable<WorkspaceMember>> GetMembersAsync();
        Task<WorkspaceMember?> GetMemberAsync(Guid workspaceId, Guid userId);
        Task<WorkspaceMember> AddMemberAsync(WorkspaceMember member);
        Task DeleteMemberAsync(Guid workspaceId, Guid userId);
    }
}