using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WorkflowStarter.Domain.Entities;

namespace WorkflowStarter.Domain.Interfaces
{
    public interface IWorkflowJobRepository
    {
        Task CreatePendingJobAsync(Guid jobId, string externalRef, string payloadJson);
        Task CompleteJobWithItemsAsync(Guid jobId, string status, IEnumerable<WorkflowJobItem> items);
        Task<WorkflowJob?> GetByIdAsync(Guid jobId);
    }
}
