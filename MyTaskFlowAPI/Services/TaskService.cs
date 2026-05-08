using Microsoft.EntityFrameworkCore;
using MyTaskFlowAPI.Data;
using MyTaskFlowAPI.Models;
using MyTaskFlowAPI.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTaskFlowAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly IRepository<Task_Item> _repo;
        private readonly IRepository<WorkspaceMember> _memberRepo;
        private readonly ApplicationDbContext _context;

        public TaskService(
            IRepository<Task_Item> repo,
            IRepository<WorkspaceMember> memberRepo,
            ApplicationDbContext context)
        {
            _repo = repo;
            _memberRepo = memberRepo;
            _context = context;
        }

        // 🔥 CREATE TASK
        public async Task<Task_Item> CreateTaskAsync(Task_Item task, Guid userId)
        {
            task.Id = Guid.NewGuid();
            task.CREATE_AT = DateTime.UtcNow;
            task._Status = (int)TaskStatus.TODO;
            task.IS_DELETE = false;

            await _repo.AddAsync(task);
            await _repo.SaveChangesAsync();

            return task;
        }

        // 🔥 GET TASK BY WORKSPACE
        public async Task<IEnumerable<Task_Item>> GetTasksByWorkspaceAsync(Guid workspaceId)
        {
            var all = await _repo.GetAllAsync();
            return all.Where(x => x.WorkSpaceId == workspaceId && !x.IS_DELETE);
        }

        // 🔥 ASSIGN TASK
        public async Task AssignTaskAsync(Guid taskId, Guid userId)
        {
            var task = await _repo.GetByIdAsync(taskId);
            if (task == null) throw new Exception("Task not found");

            var members = await _memberRepo.GetAllAsync();
            var isMember = members.Any(x =>
                x.USERID == userId &&
                x.WORKSPACEID == task.WorkSpaceId);

            if (!isMember)
                throw new Exception("User not in workspace");

            task.ASSIGNED_USERID = userId;
            task.UPDATE_AT = DateTime.UtcNow;

            _repo.Update(task);
            await _repo.SaveChangesAsync();
        }

        // 🔥 UPDATE STATUS (có rule)
        public async Task UpdateStatusAsync(Guid taskId, int newStatus)
        {
            var task = await _repo.GetByIdAsync(taskId);
            if (task == null) throw new Exception("Task not found");

            if (task._Status == (int)TaskStatus.DONE &&
                newStatus == (int)TaskStatus.TODO)
            {
                throw new Exception("Cannot move DONE → TODO");
            }

            task._Status = newStatus;
            task.UPDATE_AT = DateTime.UtcNow;

            _repo.Update(task);
            await _repo.SaveChangesAsync();
        }

        // 🔥 SOFT DELETE
        public async Task DeleteTaskAsync(Guid id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) throw new Exception("Task not found");

            task.IS_DELETE = true;
            task.UPDATE_AT = DateTime.UtcNow;

            _repo.Update(task);
            await _repo.SaveChangesAsync();
        }

        // 🔥 GET 1 TASK
        public async Task<Task_Item?> GetTaskAsync(Guid id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null || task.IS_DELETE)
                return null;
            return task;
        }

        // 🔥 FILTER TASK
        public async Task<IEnumerable<Task_Item>> FilterTasksAsync(Guid? workspaceId, int? status, Guid currentUserId, bool isAdmin, Guid? assigneeId = null)
        {
            var tasksQuery = _context.TaskItems
                .Include(t => t.AssignedUser)
                .Where(x => !x.IS_DELETE)
                .AsQueryable();

            if (assigneeId.HasValue)
            {
                tasksQuery = tasksQuery.Where(x => x.ASSIGNED_USERID == assigneeId.Value);
            }
            else if (!isAdmin)
            {
                var memberWorkspaceIds = (await _memberRepo.GetAllAsync())
                    .Where(x => x.USERID == currentUserId && x.WORKSPACEID.HasValue)
                    .Select(x => x.WORKSPACEID!.Value)
                    .ToHashSet();

                tasksQuery = tasksQuery.Where(x => memberWorkspaceIds.Contains(x.WorkSpaceId));
            }

            if (workspaceId.HasValue)
                tasksQuery = tasksQuery.Where(x => x.WorkSpaceId == workspaceId.Value);

            if (status.HasValue)
                tasksQuery = tasksQuery.Where(x => x._Status == status.Value);

            return await tasksQuery.ToListAsync();
        }

        // 🔥 UPDATE BASIC INFO
        public async Task UpdateTaskAsync(Task_Item task)
        {
            var existing = await _repo.GetByIdAsync(task.Id);
            if (existing == null) throw new Exception("Task not found");

            existing.Title = task.Title;
            existing._Description = task._Description;
            existing._Priority = task._Priority;
            existing.DUEDATE = task.DUEDATE;
            existing.UPDATE_AT = DateTime.UtcNow;

            _repo.Update(existing);
            await _repo.SaveChangesAsync();
        }

        public async Task<IEnumerable<TaskDto>> GetTasks(TaskQuery query, CurrentUser user)
        {
            var allTasks = await _repo.GetAllAsync();
            var tasks = allTasks.Where(t => !t.IS_DELETE);

            if (!user.IsAdmin)
            {
                var workspaceIds = (await _memberRepo.GetAllAsync())
                    .Where(x => x.USERID == user.Id && x.WORKSPACEID.HasValue)
                    .Select(x => x.WORKSPACEID!.Value)
                    .ToHashSet();

                tasks = tasks.Where(t => workspaceIds.Contains(t.WorkSpaceId));
            }

            if (query.WorkspaceId.HasValue)
                tasks = tasks.Where(t => t.WorkSpaceId == query.WorkspaceId.Value);

            if (query.Status.HasValue)
                tasks = tasks.Where(t => t._Status == query.Status.Value);

            if (query.AssigneeId.HasValue)
                tasks = tasks.Where(t => t.ASSIGNED_USERID == query.AssigneeId.Value);

            tasks = tasks
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize);

            return tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title ?? string.Empty,
                Status = t._Status,
                WorkspaceId = t.WorkSpaceId
            });
        }

        public async Task<TaskDto> GetById(Guid id, CurrentUser user)
        {
            var task = await GetTaskAsync(id);
            if (task == null)
                throw new KeyNotFoundException("Task not found");

            if (!user.IsAdmin)
            {
                var workspaceIds = (await _memberRepo.GetAllAsync())
                    .Where(x => x.USERID == user.Id && x.WORKSPACEID.HasValue)
                    .Select(x => x.WORKSPACEID!.Value)
                    .ToHashSet();

                if (!workspaceIds.Contains(task.WorkSpaceId))
                    throw new UnauthorizedAccessException("Access denied");
            }

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title ?? string.Empty,
                Status = task._Status,
                WorkspaceId = task.WorkSpaceId
            };
        }
    }
}
