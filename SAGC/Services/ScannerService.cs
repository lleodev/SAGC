using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAGC.Services
{
    public class ScannerService
    {
        private HubConnection _connection;
        public Action<BarcodeScannedEvent> BarcodeReceived;

        public async Task ConnectionAsync(string checkoutId)
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("http://10.252.135.170:5000/hubs/scanner")
                .WithAutomaticReconnect()
                .Build();

            _connection.On<BarcodeScannedEvent>("BarcodeScanned",
                data => BarcodeReceived?.Invoke(data));

            await _connection.StartAsync();

            await _connection.InvokeAsync(
                "JoinCheckout",
                checkoutId
            );
        }
        public async Task DisconnectAsync()
        {
        if (_connection != null)
            await _connection.DisposeAsync();
        }
    }
}
