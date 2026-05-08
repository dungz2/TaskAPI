using MyTaskFlowAPI.Data;
using MyTaskFlowAPI.DTOs.WorkSpaces;
using MyTaskFlowAPI.Models;
using MyTaskFlowAPI.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTaskFlowAPI.Services
{
    public class WorkSpaceService : IWorkSpaceService
    {
        private readonly IRepository<WorkSpace> _repo;
        private readonly IRepository<WorkspaceMember> _memberRepo;
        private readonly ApplicationDbContext _context;

        public WorkSpaceService(
            IRepository<WorkSpace> repo,
            IRepository<WorkspaceMember> memberRepo,
            ApplicationDbContext context)
        {
            _repo = repo;
            _memberRepo = memberRepo;
            _context = context;
        }

        // 🔥 CREATE WORKSPACE
        public async Task<WorkSpace> CreateWorkSpaceAsync(WorkSpace ws, Guid ownerId)
        {
            ws.ID = Guid.NewGuid();
            ws.OWNER_ID = ownerId;
            ws.CREATE_AT = DateTime.UtcNow;
            ws.IS_DELETE = false;

            await _repo.AddAsync(ws);

            // 👉 add owner vào member
            var member = new WorkspaceMember
            {
                WORKSPACEID = ws.ID,
                USERID = ownerId,
                ROLEINWORKSPACE = 0, // Owner
                JOINEDAT = DateTime.UtcNow
            };

            await _memberRepo.AddAsync(member);

            await _repo.SaveChangesAsync();

            return ws;
        }

        // 🔥 GET WORKSPACE THEO USER
        public async Task<IEnumerable<WorkSpaceDTO>> GetWorkSpacesByUserAsync(Guid userId)
        {
            var workspaces = await _context.WorkSpaces
                .Include(w => w.Owner)
                .Include(w => w.Members)
                .Where(w => !w.IS_DELETE && w.Members != null && w.Members.Any(m => m.USERID == userId))
                .ToListAsync();

            return workspaces.Select(MapToDTO);
        }

        // 🔥 GET ALL WORKSPACES (ADMIN)
        public async Task<IEnumerable<WorkSpaceDTO>> GetAllWorkSpacesAsync()
        {
            var workspaces = await _context.WorkSpaces
                .Include(w => w.Owner)
                .Include(w => w.Members)
                .Where(w => !w.IS_DELETE)
                .ToListAsync();

            return workspaces.Select(MapToDTO);
        }

        // 🔥 GET 1
        public async Task<WorkSpaceDTO?> GetWorkSpaceAsync(Guid id)
        {
            var ws = await _context.WorkSpaces
                .Include(w => w.Owner)
                .Include(w => w.Members)
                .FirstOrDefaultAsync(w => w.ID == id && !w.IS_DELETE);

            return ws != null ? MapToDTO(ws) : null;
        }

        // 🔥 UPDATE (chỉ owner)
        public async Task UpdateWorkSpaceAsync(WorkSpace ws, Guid userId)
        {
            var existing = await _repo.GetByIdAsync(ws.ID);

            if (existing == null)
                throw new Exception("Workspace not found");

            // ❗ chỉ owner được sửa
            if (existing.OWNER_ID != userId)
                throw new Exception("Permission denied");

            existing.NAME = ws.NAME;

            _repo.Update(existing);
            await _repo.SaveChangesAsync();
        }

        // 🔥 SOFT DELETE (chỉ owner)
        public async Task DeleteWorkSpaceAsync(Guid id, Guid userId)
        {
            var ws = await _repo.GetByIdAsync(id);

            if (ws == null)
                throw new Exception("Workspace not found");

            if (ws.OWNER_ID != userId)
                throw new Exception("Permission denied");

            ws.IS_DELETE = true;

            _repo.Update(ws);
            await _repo.SaveChangesAsync();
        }

        // 🔥 ADD MEMBER
        public async Task AddMemberAsync(Guid workspaceId, Guid userId, int role, Guid currentUserId)
        {
            var ws = await _repo.GetByIdAsync(workspaceId);

            if (ws == null)
                throw new Exception("Workspace not found");

            // ❗ chỉ owner được thêm
            if (ws.OWNER_ID != currentUserId)
                throw new Exception("Permission denied");

            var members = await _memberRepo.GetAllAsync();

            var exists = members.Any(x =>
                x.WORKSPACEID == workspaceId &&
                x.USERID == userId);

            if (exists)
                throw new Exception("User already in workspace");

            var member = new WorkspaceMember
            {
                WORKSPACEID = workspaceId,
                USERID = userId,
                ROLEINWORKSPACE = role,
                JOINEDAT = DateTime.UtcNow
            };

            await _memberRepo.AddAsync(member);
            await _memberRepo.SaveChangesAsync();
        }

        // 🔥 GET MEMBERS
        public async Task<IEnumerable<WorkspaceMember>> GetMembersAsync(Guid workspaceId)
        {
            var members = await _memberRepo.GetAllAsync();

            return members.Where(x => x.WORKSPACEID == workspaceId);
        }

        private WorkSpaceDTO MapToDTO(WorkSpace ws)
        {
            return new WorkSpaceDTO
            {
                Id = ws.ID,
                Name = ws.NAME,
                OwnerId = ws.OWNER_ID ?? Guid.Empty,
                OwnerName = ws.Owner?.FullName,
                CreateAt = ws.CREATE_AT,
                MemberCount = ws.Members?.Count ?? 0
            };
        }
    }
}