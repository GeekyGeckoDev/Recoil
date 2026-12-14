using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class PlaybookInfoDto
    {
        public Guid Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public IncidentCategory Category { get; set; }

        public Severity MinimumSeverity { get; set; }

        public List<PlaybookStepDto> Steps { get; set; } = new List<PlaybookStepDto>();

        public bool IsActive { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        public Guid CreatedBy { get; set; }

        public Guid ModifiedBy { get; set; }

    }

    public class PlaybookCreateDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public IncidentCategory IncidentCategory { get; set; }

        public Severity MinimumSeverity { get; set; }

        public List<PlaybookStepCreateDto> Steps { get; set; }

        public bool isActive { get; set; }

    }

    public class PlaybookUpdateDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public IncidentCategory IncidentCategory { get; set; }

        public Severity MinimumSeverity { get; set; }

        public List<PlaybookStepUpdateDto> Steps { get; set; }

        public bool isActive { get; set; }
    }

    public class PlaybookStepCreateDto
    {
        public int Order { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public PlaybookPhase Phase { get; set; }

        public bool IsRequired { get; set; }

        public List<string> ChecklistItems { get; set; } = [];
    }

    public class PlaybookStepUpdateDto
    {
        public int Order { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public PlaybookPhase Phase { get; set; }

        public bool IsRequired { get; set; }

        public List<string> ChecklistItems { get; set; }
    }

    public class PlaybookStepDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int StepOrder { get; set; }
        public bool IsRequired { get; set; }

        public PlaybookPhase Phase { get; set; }

        public List<string> CheckListItems { get; set; } = new List<string>();

    }
}
