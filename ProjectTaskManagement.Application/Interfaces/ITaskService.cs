using ProjectTaskManagement.Application.Common;
using ProjectTaskManagement.Application.DTOs.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTaskManagement.Application.Interfaces
{
    public interface ITaskService
    {
        Task<ApiResponse<TaskResponse>> CreateAsync(Guid projectId, CreateTaskRequest request, string userId);

        Task<ApiResponse<List<TaskResponse>>> GetByProjectAsync(Guid projectId, string userId);

        Task<ApiResponse<TaskResponse>> UpdateAsync(Guid id, UpdateTaskRequest request, string userId);

        Task<ApiResponse<TaskResponse>> UpdateStatusAsync(Guid id, UpdateTaskStatusRequest request, string userId);

        Task<ApiResponse<bool>> DeleteAsync(Guid id, string userId);
    }
}
