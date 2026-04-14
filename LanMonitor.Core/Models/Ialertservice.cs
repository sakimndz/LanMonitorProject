using LanMonitor.Core.Models;

namespace LanMonitor.Core.Interfaces
{
    public interface IAlertService
    {
        event EventHandler<Alert> AlertRaised;

        void Raise(Alert alert);

        IReadOnlyList<Alert> GetAll();

        IReadOnlyList<Alert> GetUnacknowledged();

        void Acknowledge(int alertId);

        void AcknowledgeAll();

        void Clear();
    }
}