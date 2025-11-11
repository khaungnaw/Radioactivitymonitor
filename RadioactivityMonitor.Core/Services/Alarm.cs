using RadioactivityMonitor.Core.Interfaces;

namespace RadioactivityMonitor.Core.Services
{
    public class Alarm
    {
        private readonly ISensorProvider _sensorProvider;
        // Sensor _sensor = new Sensor();

        private const double LowThreshold = 17;
        private const double HighThreshold = 21;

        bool _alarmOn = false;
        private long _alarmCount = 0;
        
        public Alarm(ISensorProvider sensorProvider){
            _sensorProvider = sensorProvider;
        }

        public void Check()
        {
            double value = _sensorProvider.NextMeasure();

            if (value < LowThreshold | HighThreshold  < value)
            {
                _alarmOn = true;
                _alarmCount += 1;
            }
        }

        public bool AlarmOn
        {
            get { return _alarmOn; }
        }
    }
}
