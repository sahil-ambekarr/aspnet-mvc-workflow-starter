using System;
using System.Configuration;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using WorkflowStarter.Domain.DTOs;
using WorkflowStarter.Services;

namespace WorkflowStarter.Web.Controllers
{
    public class WorkflowJobsController : Controller
    {
        private readonly WorkflowOrchestrationService _service;

        public WorkflowJobsController(WorkflowOrchestrationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Submit(string externalRef, string content)
        {
            if (string.IsNullOrWhiteSpace(externalRef) || string.IsNullOrWhiteSpace(content))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Missing required input.");
            }

            var jobId = await _service.SubmitAsync(externalRef, content);
            return Json(new { jobId, status = "Pending" });
        }

        [HttpPost]
        public async Task<ActionResult> WebhookCallback(WebhookCallbackDto payload)
        {
            var expectedSecret = ConfigurationManager.AppSettings["WebhookSharedSecret"];
            var providedSecret = Request.Headers["X-Webhook-Secret"];

            if (string.IsNullOrEmpty(expectedSecret) || !string.Equals(expectedSecret, providedSecret, StringComparison.Ordinal))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }

            if (!ModelState.IsValid)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Invalid callback payload.");
            }

            await _service.ProcessCallbackAsync(payload);
            return Json(new { accepted = true, payload.JobId });
        }
    }
}
