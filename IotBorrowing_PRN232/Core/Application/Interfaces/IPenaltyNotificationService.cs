using IotBorrowing_PRN232.Grpc;

namespace IotBorrowing_PRN232.Core.Application.Interfaces
{
    public interface IPenaltyNotificationService
    {
        void NotifyPenalty(int userId, int borrowRequestId, string reason, DateTime endDate);
    }
}
