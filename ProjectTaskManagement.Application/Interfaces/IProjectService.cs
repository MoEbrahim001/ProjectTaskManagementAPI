using ProjectTaskManagement.Application.Common;
using ProjectTaskManagement.Application.DTOs.Projects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTaskManagement.Application.Interfaces
{
    public interface IProjectService
    {
        Task<ApiResponse<ProjectResponse>> CreateAsync(CreateProjectRequest request, string userId);

        Task<ApiResponse<List<ProjectResponse>>> GetAllAsync(string userId);

        Task<ApiResponse<ProjectResponse>> GetByIdAsync(Guid id, string userId);

        Task<ApiResponse<ProjectResponse>> UpdateAsync(Guid id, UpdateProjectRequest request, string userId);

        Task<ApiResponse<bool>> DeleteAsync(Guid id, string userId);
    }
}
