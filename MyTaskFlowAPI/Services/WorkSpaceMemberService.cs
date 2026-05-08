using MyTaskFlowAPI.Models;
using MyTaskFlowAPI.Repositories;
using MyTaskFlowAPI.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MyTaskFlowAPI.Services
{
    public class WorkSpaceMemberService : IWorkSpaceMemberService
    {
        private readonly IRepository<WorkspaceMember> _repo;
        private readonly ApplicationDbContext _context;

        public WorkSpaceMemberService(IRepository<WorkspaceMember> repo, ApplicationDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<WorkspaceMember> AddMemberAsync(WorkspaceMember member)
        {
            member.JOINEDAT = DateTime.UtcNow;
            await _repo.AddAsync(member);
            await _repo.SaveChangesAsync();
            return member;
        }

        public async Task DeleteMemberAsync(Guid workspaceId, Guid userId)
        {
            var existing = await _repo.GetByIdAsync(workspaceId, userId);
            if (existing == null) throw new KeyNotFoundException("Member not found");
            _repo.Remove(existing);
            await _repo.SaveChangesAsync();
        }

        public async Task<WorkspaceMember?> GetMemberAsync(Guid workspaceId, Guid userId)
        {
            return await _repo.GetByIdAsync(workspaceId, userId);
        }

        public async Task<IEnumerable<WorkspaceMember>> GetMembersAsync()
        {
            return await _context.WorkspaceMembers
                .Include(m => m.User)
                .Include(m => m.WorkSpace)
                .ToListAsync();
        }
    }
}