using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Application.DTOs.Projects;

public class CreateProjectRequest
{
    [Required(ErrorMessage = "Project name is required")]
    [MaxLength(150, ErrorMessage = "Project name cannot exceed 150 characters")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Project description cannot exceed 500 characters")]
    public string? Description { get; set; }
}