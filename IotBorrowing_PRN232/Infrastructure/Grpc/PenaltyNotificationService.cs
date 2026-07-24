using IotBorrowing_PRN232.Core.Application.Interfaces;
using IotBorrowing_PRN232.Grpc;
using System.Threading.Channels;

namespace IotBorrowing_PRN232.Infrastructure.Grpc
{
    public class PenaltyNotificationService : IPenaltyNotificationService
    {
        private readonly Channel<PenaltyMessage> _channel;

        public PenaltyNotificationService()
        {
            _channel = Channel.CreateUnbounded<PenaltyMessage>();
        }

        public void NotifyPenalty(int userId, int borrowRequestId, string reason, DateTime endDate)
        {
            var msg = new PenaltyMessage
            {
                UserId = userId,
                BorrowRequestId = borrowRequestId,
                PenaltyReason = reason,
                EndDate = endDate.ToString("O")
            };
            _channel.Writer.TryWrite(msg);
        }

        public ChannelReader<PenaltyMessage> Reader => _channel.Reader;
    }
}
