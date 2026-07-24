using Grpc.Net.Client;
using IotBorrowing_PRN232.Grpc;
using System.Threading;
using Grpc.Core;

namespace NotificationClient
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("    IoT Lab Notification Client (gRPC)  ");
            Console.WriteLine("========================================");

            // Connect to the gRPC server (Web API default URL for HTTPS is usually 5001 or HTTP 5000)
            // Note: Update the URL if your Web API is running on a different port (check Properties/launchSettings.json)
            var channel = GrpcChannel.ForAddress("http://localhost:5034");
            var client = new PenaltyNotification.PenaltyNotificationClient(channel);

            Console.WriteLine("Connecting to gRPC Server at http://localhost:5034...");
            Console.WriteLine("Waiting for notifications...\n");

            var cts = new CancellationTokenSource();

            try
            {
                // Call the server streaming endpoint
                using var call = client.StreamPenalties(new Empty(), cancellationToken: cts.Token);

                // Read incoming messages asynchronously
                await foreach (var message in call.ResponseStream.ReadAllAsync(cts.Token))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[PENALTY ALERT] {DateTime.Now:HH:mm:ss}");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"User ID:         {message.UserId}");
                    Console.WriteLine($"Borrow Request:  #{message.BorrowRequestId}");
                    Console.WriteLine($"Reason:          {message.PenaltyReason}");
                    Console.WriteLine($"End Date:        {message.EndDate}");
                    Console.ResetColor();
                    Console.WriteLine("----------------------------------------");
                }
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
            {
                Console.WriteLine("Stream cancelled by client.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error receiving stream: {ex.Message}");
            }

            Console.WriteLine("Disconnected.");
        }
    }
}
