using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using RingCentralWebhookDemo.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RingCentralWebhookDemo.Function
{
    public static class CheckMissedFaxes
    {
        [FunctionName("CheckMissedFaxes")]
        public static async Task Run(
            [TimerTrigger("0 */10 * * * *")] TimerInfo timer, // every 10 minutes
            ILogger log)
        {
            log.LogInformation($"⏰ Timer check started at: {DateTime.UtcNow}");

            var missedFaxes = await RingCentralService.GetRecentInboundFaxesAsync();

            foreach (var msg in missedFaxes)
            {
                string faxId = msg.id.ToString();

                if (await FaxRepository.AlreadyProcessedAsync(faxId))
                {
                    log.LogInformation($"Fax {faxId} already processed — skipping.");
                    continue;
                }

                await RingCentralService.DownloadFaxAsync(msg);
                await FaxRepository.MarkAsProcessedAsync(faxId, "timer");
                log.LogInformation($"✅ Fax {faxId} processed via timer.");
            }
        }
    }
}
