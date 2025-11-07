using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RingCentralWebhookDemo.Models
{
    public class FaxLog
    {
        public string id { get; set; }
        public string faxId { get; set; }
        public DateTime processedAt { get; set; }
        public string source { get; set; }
    }
}
