using RingCentral;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RingCentralWebhookDemo.Services
{
    public static class RingCentralService
    {
        private static RestClient rc;

        static RingCentralService()
        {
            rc = new RestClient(
                Environment.GetEnvironmentVariable("RC_APP_CLIENT_ID"),
                Environment.GetEnvironmentVariable("RC_APP_CLIENT_SECRET"),
                Environment.GetEnvironmentVariable("RC_SERVER_URL"));
            rc.Authorize(Environment.GetEnvironmentVariable("RC_USER_JWT"), "https://platform.ringcentral.com").Wait();

            
        }

        public static async Task<List<RingCentral.GetMessageInfoResponse>> GetRecentInboundFaxesAsync()
        {
            var parameters = new ListMessagesParameters
            {
                messageType = new[] { "Fax" },                
                direction =new[] { "Inbound" },
                dateFrom = DateTime.UtcNow.AddMinutes(-10).ToString("o")
            };
            var list = await rc.Restapi().Account("~").Extension("~").MessageStore().List(parameters);
            return new List<GetMessageInfoResponse>(list.records);
        }

        public static async Task<GetMessageInfoResponse> GetFaxMessageByIdAsync(string faxId)
        {
            return await rc.Restapi().Account("~").Extension("~").MessageStore(faxId).Get();
        }

        public static async Task DownloadFaxAsync(GetMessageInfoResponse msg)
        {
            var attachment = await rc.Restapi()
                .Account("~")
                .Extension("~")
                .MessageStore(msg.id.ToString())
                .Content(msg.attachments[0].id.ToString())
                .Get();

            var fileName = $"fax_{msg.id}.pdf";
            var filePath = Path.Combine(Path.GetTempPath(), fileName);
            await File.WriteAllBytesAsync(filePath, attachment);
        }
    }
}
