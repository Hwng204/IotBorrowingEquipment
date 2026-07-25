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

            // Bật cờ cho phép kết nối gRPC HTTP/2 không qua TLS
            AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

            // Kết nối cổng 5035 dành riêng cho gRPC HTTP/2 Native
            var channel = GrpcChannel.ForAddress("http://localhost:5035");
            var client = new PenaltyNotification.PenaltyNotificationClient(channel);

            Console.WriteLine("Connecting to gRPC Server at http://localhost:5035...");
            Console.WriteLine("Waiting for notifications...\n");

            var cts = new CancellationTokenSource();

            try
            {
                // Gọi endpoint server streaming kết nối nhận thông báo vi phạm án phạt thời gian thực
                using var call = client.StreamPenalties(new Empty(), cancellationToken: cts.Token);

                // Lắng nghe stream bất đồng bộ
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
