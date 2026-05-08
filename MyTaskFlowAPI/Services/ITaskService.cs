using MyTaskFlowAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyTaskFlowAPI.Services
{
    public interface ITaskService
    {
        Task<Task_Item> CreateTaskAsync(Task_Item task, Guid userId);

        Task<IEnumerable<Task_Item>> GetTasksByWorkspaceAsync(Guid workspaceId);

        Task<Task_Item?> GetTaskAsync(Guid id);

        Task AssignTaskAsync(Guid taskId, Guid userId);

        Task UpdateStatusAsync(Guid taskId, int newStatus);

        Task<IEnumerable<Task_Item>> FilterTasksAsync(Guid? workspaceId, int? status, Guid currentUserId, bool isAdmin, Guid? assigneeId = null);

        Task UpdateTaskAsync(Task_Item task);

        Task DeleteTaskAsync(Guid id);
        Task<IEnumerable<TaskDto>> GetTasks(TaskQuery query, CurrentUser user);
        Task<TaskDto> GetById(Guid id, CurrentUser user);

    }
}