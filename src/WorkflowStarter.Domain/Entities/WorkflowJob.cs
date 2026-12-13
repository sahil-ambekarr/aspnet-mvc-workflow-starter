using System;
using System.Collections.Generic;

namespace WorkflowStarter.Domain.Entities
{
    public class WorkflowJob
    {
        public Guid JobId { get; set; }
        public string ExternalRef { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public string? PayloadJson { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
        public List<WorkflowJobItem> Items { get; set; } = new List<WorkflowJobItem>();
    }

    public class WorkflowJobItem
    {
        public string LineKey { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
