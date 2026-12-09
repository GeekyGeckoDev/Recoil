using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs
{
    public class ConfigDto
    {

    }

    public class ConfigCreateDto
    {
        public string AlertValue { get; set; }

        public int FailureThreshold { get; set; }

        public int SuccessThreshold { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public Severity Severity { get; set; }

        public AlertSource Source { get; set; }

    }

    public class ConfigTableViewDto
    {
        public Guid Id { get; set; }
        public string AlertValue { get; set; }

        public int FailureThreshold { get; set; }

        public int SuccessThreshold { get; set; }

        public Severity Severity { get; set; }

        public bool IsActive { get; set; }

    }
}
