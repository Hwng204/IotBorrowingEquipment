using Grpc.Core;
using IotBorrowing_PRN232.Grpc;

namespace IotBorrowing_PRN232.Infrastructure.Grpc
{
    public class NotificationGrpcService : PenaltyNotification.PenaltyNotificationBase
    {
        private readonly PenaltyNotificationService _notificationService;

        public NotificationGrpcService(PenaltyNotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public override async Task StreamPenalties(Empty request, IServerStreamWriter<PenaltyMessage> responseStream, ServerCallContext context)
        {
            var reader = _notificationService.Reader;
            
            try
            {
                await foreach (var message in reader.ReadAllAsync(context.CancellationToken))
                {
                    await responseStream.WriteAsync(message);
                }
            }
            catch (OperationCanceledException)
            {
                // Client disconnected
            }
        }
    }
}
