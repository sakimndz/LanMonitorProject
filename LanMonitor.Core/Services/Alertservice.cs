using LanMonitor.Core.Interfaces;
using LanMonitor.Core.Models;

namespace LanMonitor.Core.Services
{
    /// <summary>
    /// Manages alerts in memory for the current session.
    /// Fires an event whenever a new alert is raised so the UI can react immediately.
    /// </summary>
    public class AlertService : IAlertService
    {
        private int _nextId = 1;

        private readonly List<Alert> _alerts = new();
        private readonly object _lock = new();
        public event EventHandler<Alert>? AlertRaised;


        public void Raise(Alert alert)
        {
            lock (_lock)
            {
                alert.Id = _nextId++;
                _alerts.Add(alert);
            }

            AlertRaised?.Invoke(this, alert);
        }

        public IReadOnlyList<Alert> GetAll()
        {
            lock (_lock)
            {
                return _alerts.ToList();
            }
        }

        public IReadOnlyList<Alert> GetUnacknowledged()
        {
            lock (_lock)
            {
                return _alerts.Where(a => !a.IsAcknowledged).ToList();
            }
        }

        public void Acknowledge(int alertId)
        {
            lock (_lock)
            {
                var alert = _alerts.FirstOrDefault(a => a.Id == alertId);
                if (alert != null)
                    alert.IsAcknowledged = true;
            }
        }

        public void AcknowledgeAll()
        {
            lock (_lock)
            {
                foreach (var alert in _alerts)
                    alert.IsAcknowledged = true;
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _alerts.Clear();
                _nextId = 1;
            }
        }
    }
}