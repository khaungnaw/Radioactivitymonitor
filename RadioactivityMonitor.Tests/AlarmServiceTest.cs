using Xunit;
using RadioactivityMonitor.Core.Services;
using RadioactivityMonitor.Core.Interfaces;
using Moq;

public class AlarmServiceTests
{
    [Theory]
    [InlineData(16.9, true)]
    [InlineData(17.0, false)]
    [InlineData(20.5, false)]
    [InlineData(21.1, true)]
    public void Alarm_Triggers_Correctly(double value, bool expected)
    {
        var stubSensor = new StudSensor(value);
        var alarm = new Alarm(stubSensor);
        alarm.Check();
        Assert.Equal(expected, alarm.AlarmOn);
    }

    private class StudSensor : ISensorProvider
    {
        private double value;
        public StudSensor(double inputReturnValue)
        {
            value = inputReturnValue;
        }

        public double NextMeasure()
        {
            return value;
        }
    }
}