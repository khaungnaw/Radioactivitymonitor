namespace RadioactivityMonitor.Infrastructure.External
{
    public class Sensor
    {
        private readonly Random _random = new Random();

        public double NextMeasure()
        {
            return 15 + _random.NextDouble() * 10; // 15–25
        }
    }
}
