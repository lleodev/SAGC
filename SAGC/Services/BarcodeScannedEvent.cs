using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAGC.Services
{
    public class BarcodeScannedEvent
    {
        public string CheckoutId { get; set; }
        public string Barcode { get; set; }
        public string DeviceId { get; set; }
        public string EventId { get; set; }
        public DateTimeOffset ScannedAt { get; set; }
    }
}
