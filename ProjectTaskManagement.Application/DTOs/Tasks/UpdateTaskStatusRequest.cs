using ProjectTaskManagement.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ProjectTaskManagement.Application.DTOs.Tasks;

public class UpdateTaskStatusRequest
{
    [Range(1, 3, ErrorMessage = "Status must be 1 = Pending, 2 = InProgress, or 3 = Completed")]
    public TaskItemStatus Status { get; set; }
}