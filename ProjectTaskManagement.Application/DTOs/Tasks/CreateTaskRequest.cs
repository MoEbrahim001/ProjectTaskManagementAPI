using ProjectTaskManagement.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Application.DTOs.Tasks;

public class CreateTaskRequest
{
    [Required(ErrorMessage = "Task title is required")]
    [MaxLength(150, ErrorMessage = "Task title cannot exceed 150 characters")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Task description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    [Range(1, 3, ErrorMessage = "Priority must be 1 = Low, 2 = Medium, or 3 = High")]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
}