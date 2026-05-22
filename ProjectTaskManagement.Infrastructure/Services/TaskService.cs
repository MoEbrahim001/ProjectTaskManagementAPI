using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Application.Common;
using ProjectTaskManagement.Application.DTOs.Tasks;
using ProjectTaskManagement.Application.Interfaces;
using ProjectTaskManagement.Domain.Entities;
using ProjectTaskManagement.Infrastructure.Persistence;

namespace ProjectTaskManagement.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly ApplicationDbContext _context;

    public TaskService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<TaskResponse>> CreateAsync(Guid projectId, CreateTaskRequest request, string userId)
    {
        var projectExists = await _context.Projects
            .AnyAsync(x => x.Id == projectId && x.UserId == userId);

        if (!projectExists)
            return ApiResponse<TaskResponse>.Fail("Project not found");

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            Priority = request.Priority,
            ProjectId = projectId
        };

        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();

        var response = MapToResponse(task);

        return ApiResponse<TaskResponse>.Succeed(response, "Task created successfully");
    }

    public async Task<ApiResponse<List<TaskResponse>>> GetByProjectAsync(Guid projectId, string userId)
    {
        var projectExists = await _context.Projects
            .AnyAsync(x => x.Id == projectId && x.UserId == userId);

        if (!projectExists)
            return ApiResponse<List<TaskResponse>>.Fail("Project not found");

        var tasks = await _context.Tasks
            .Where(x => x.ProjectId == projectId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new TaskResponse
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Status = x.Status,
                DueDate = x.DueDate,
                Priority = x.Priority,
                ProjectId = x.ProjectId,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<List<TaskResponse>>.Succeed(tasks);
    }

    public async Task<ApiResponse<TaskResponse>> UpdateAsync(Guid id, UpdateTaskRequest request, string userId)
    {
        var task = await _context.Tasks
            .Include(x => x.Project)
            .FirstOrDefaultAsync(x => x.Id == id && x.Project.UserId == userId);

        if (task is null)
            return ApiResponse<TaskResponse>.Fail("Task not found");

        task.Title = request.Title;
        task.Description = request.Description;
        task.DueDate = request.DueDate;
        task.Priority = request.Priority;

        await _context.SaveChangesAsync();

        return ApiResponse<TaskResponse>.Succeed(MapToResponse(task), "Task updated successfully");
    }

    public async Task<ApiResponse<TaskResponse>> UpdateStatusAsync(Guid id, UpdateTaskStatusRequest request, string userId)
    {
        var task = await _context.Tasks
            .Include(x => x.Project)
            .FirstOrDefaultAsync(x => x.Id == id && x.Project.UserId == userId);

        if (task is null)
            return ApiResponse<TaskResponse>.Fail("Task not found");

        task.Status = request.Status;

        await _context.SaveChangesAsync();

        return ApiResponse<TaskResponse>.Succeed(MapToResponse(task), "Task status updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id, string userId)
    {
        var task = await _context.Tasks
            .Include(x => x.Project)
            .FirstOrDefaultAsync(x => x.Id == id && x.Project.UserId == userId);

        if (task is null)
            return ApiResponse<bool>.Fail("Task not found");

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Succeed(true, "Task deleted successfully");
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            DueDate = task.DueDate,
            Priority = task.Priority,
            ProjectId = task.ProjectId,
            CreatedAt = task.CreatedAt
        };
    }
}