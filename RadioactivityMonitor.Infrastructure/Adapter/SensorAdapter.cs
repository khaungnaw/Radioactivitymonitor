using RadioactivityMonitor.Core.Interfaces;
using RadioactivityMonitor.Infrastructure.External;

namespace RadioactivityMonitor.Infrastructure.Adapters
{
    public class SensorAdapter : ISensorProvider
    {
        private readonly Sensor _sensor = new Sensor();

        public double NextMeasure()
        {
            return _sensor.NextMeasure();
        }
    }
}