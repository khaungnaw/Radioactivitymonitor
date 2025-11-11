using Microsoft.Extensions.DependencyInjection;
using RadioactivityMonitor.Core.Interfaces;
using RadioactivityMonitor.Core.Services;
using RadioactivityMonitor.Infrastructure.Adapters;

class Program
{
    static void Main()
    {
        var services = new ServiceCollection();
        services.AddTransient<ISensorProvider, SensorAdapter>();
        services.AddTransient<Alarm>();

        var provider = services.BuildServiceProvider();

        var alarm = provider.GetRequiredService<Alarm>();
        alarm.Check();
        Console.WriteLine($"Alarm is {(alarm.AlarmOn ? "ON" : "OFF")}");
    }
}
