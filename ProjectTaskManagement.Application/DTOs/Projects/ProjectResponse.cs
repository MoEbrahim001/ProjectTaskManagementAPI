using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectTaskManagement.Application.DTOs.Projects
{
    public class ProjectResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
