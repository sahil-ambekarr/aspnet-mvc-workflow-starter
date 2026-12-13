using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WorkflowStarter.Domain.Entities;

namespace WorkflowStarter.Domain.DTOs
{
    public class WebhookCallbackDto
    {
        [Required]
        public Guid JobId { get; set; }

        [Required]
        [StringLength(32)]
        public string Status { get; set; } = "Completed";

        public List<WorkflowJobItem> Items { get; set; } = new List<WorkflowJobItem>();
    }
}
