using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RingCentralWebhookDemo.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RingCentralWebhookDemo.Function
{
    public static class ProcessFaxQueue
    {
        [FunctionName("ProcessFaxQueue")]
        public static async Task Run(
            [QueueTrigger("fax-events", Connection = "AzureWebJobsStorage")] string message,
            ILogger log)
        {
            log.LogInformation($"📬 Processing fax queue message");

            var faxEvent = JsonConvert.DeserializeObject<dynamic>(message);
            string faxId = faxEvent?.body?.id?.ToString() ?? faxEvent?.id?.ToString();

            if (string.IsNullOrEmpty(faxId))
            {
                log.LogWarning("⚠️ Fax ID missing, skipping message");
                return;
            }

            if (await FaxRepository.AlreadyProcessedAsync(faxId))
            {
                log.LogInformation($"🔁 Fax {faxId} already processed — skipping.");
                return;
            }

            var msgInfo = await RingCentralService.GetFaxMessageByIdAsync(faxId);
            await RingCentralService.DownloadFaxAsync(msgInfo);

            await FaxRepository.MarkAsProcessedAsync(faxId, "webhook");
            log.LogInformation($"✅ Fax {faxId} processed successfully.");
        }
    }
}
