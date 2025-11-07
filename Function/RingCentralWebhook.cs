using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RingCentralWebhookDemo.Function
{
    public static class RingCentralWebhook
    {
        [FunctionName("RingCentralWebhook")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", "get", Route = "Webhook")] HttpRequest req,
            [Queue("fax-events", Connection = "AzureWebJobsStorage")] IAsyncCollector<string> faxQueue,
            ILogger log)
        {
            log.LogInformation("📩 RingCentral webhook triggered");

            // Step 1: Handle webhook validation
            if (req.Headers.TryGetValue("Validation-Token", out var token))
            {
                log.LogInformation($"✅ Validation token received: {token}");
                var result = new OkObjectResult("");
                req.HttpContext.Response.Headers.Add("Validation-Token", token);
                return result;
            }

            // Step 2: Read incoming event JSON
            string body = await new StreamReader(req.Body).ReadToEndAsync();
            log.LogInformation($"Webhook payload: {body}");

            // Step 3: Add message to queue for background processing
            await faxQueue.AddAsync(body);

            return new OkResult();
        }
    }
}
