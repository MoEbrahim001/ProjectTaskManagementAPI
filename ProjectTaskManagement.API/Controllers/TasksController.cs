using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTaskManagement.Application.DTOs.Tasks;
using ProjectTaskManagement.Application.Interfaces;
using System.Security.Claims;

namespace ProjectTaskManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost("projects/{projectId}/tasks")]
    public async Task<IActionResult> Create(Guid projectId, CreateTaskRequest request)
    {
        var userId = GetUserId();

        var result = await _taskService.CreateAsync(projectId, request, userId);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    [HttpGet("projects/{projectId}/tasks")]
    public async Task<IActionResult> GetByProject(Guid projectId)
    {
        var userId = GetUserId();

        var result = await _taskService.GetByProjectAsync(projectId, userId);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    [HttpPut("tasks/{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateTaskRequest request)
    {
        var userId = GetUserId();

        var result = await _taskService.UpdateAsync(id, request, userId);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    [HttpPatch("tasks/{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateTaskStatusRequest request)
    {
        var userId = GetUserId();

        var result = await _taskService.UpdateStatusAsync(id, request, userId);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    [HttpDelete("tasks/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();

        var result = await _taskService.DeleteAsync(id, userId);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
}