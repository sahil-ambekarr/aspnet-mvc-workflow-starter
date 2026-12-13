using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WorkflowStarter.Domain.DTOs;
using WorkflowStarter.Domain.Interfaces;

namespace WorkflowStarter.Services
{
    public class WorkflowOrchestrationService
    {
        private readonly IWorkflowJobRepository _repository;
        private readonly HttpClient _httpClient;
        private readonly string _n8nWebhookUrl;

        public WorkflowOrchestrationService(
            IWorkflowJobRepository repository,
            HttpClient httpClient,
            string n8nWebhookUrl)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _n8nWebhookUrl = n8nWebhookUrl ?? throw new ArgumentNullException(nameof(n8nWebhookUrl));
        }

        public async Task<Guid> SubmitAsync(string externalRef, string rawContent)
        {
            if (string.IsNullOrWhiteSpace(externalRef))
                throw new ArgumentException("External reference is required.", nameof(externalRef));

            var jobId = Guid.NewGuid();
            var payload = JsonConvert.SerializeObject(new
            {
                job_id = jobId,
                external_ref = externalRef,
                content = rawContent
            });

            await _repository.CreatePendingJobAsync(jobId, externalRef, payload).ConfigureAwait(false);

            using (var content = new StringContent(payload, Encoding.UTF8, "application/json"))
            {
                var response = await _httpClient.PostAsync(_n8nWebhookUrl, content).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
            }

            return jobId;
        }

        public async Task ProcessCallbackAsync(WebhookCallbackDto callback)
        {
            if (callback == null)
                throw new ArgumentNullException(nameof(callback));

            await _repository.CompleteJobWithItemsAsync(
                callback.JobId,
                callback.Status,
                callback.Items).ConfigureAwait(false);
        }
    }
}
