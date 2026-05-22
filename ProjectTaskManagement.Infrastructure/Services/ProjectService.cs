using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Application.Common;
using ProjectTaskManagement.Application.DTOs.Projects;
using ProjectTaskManagement.Application.Interfaces;
using ProjectTaskManagement.Domain.Entities;
using ProjectTaskManagement.Infrastructure.Persistence;

namespace ProjectTaskManagement.Infrastructure.Services;

public class ProjectService : IProjectService
{
    private readonly ApplicationDbContext _context;

    public ProjectService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<ProjectResponse>> CreateAsync(CreateProjectRequest request, string userId)
    {
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            UserId = userId
        };

        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();

        var response = new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt
        };

        return ApiResponse<ProjectResponse>.Succeed(response, "Project created successfully");
    }

    public async Task<ApiResponse<List<ProjectResponse>>> GetAllAsync(string userId)
    {
        var projects = await _context.Projects
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ProjectResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<List<ProjectResponse>>.Succeed(projects);
    }

    public async Task<ApiResponse<ProjectResponse>> GetByIdAsync(Guid id, string userId)
    {
        var project = await _context.Projects
            .Where(x => x.Id == id && x.UserId == userId)
            .Select(x => new ProjectResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (project is null)
            return ApiResponse<ProjectResponse>.Fail("Project not found");

        return ApiResponse<ProjectResponse>.Succeed(project);
    }

    public async Task<ApiResponse<ProjectResponse>> UpdateAsync(Guid id, UpdateProjectRequest request, string userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (project is null)
            return ApiResponse<ProjectResponse>.Fail("Project not found");

        project.Name = request.Name;
        project.Description = request.Description;

        await _context.SaveChangesAsync();

        var response = new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt
        };

        return ApiResponse<ProjectResponse>.Succeed(response, "Project updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id, string userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (project is null)
            return ApiResponse<bool>.Fail("Project not found");

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Succeed(true, "Project deleted successfully");
    }
}