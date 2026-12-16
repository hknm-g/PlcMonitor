namespace PlcMonitor.Data;

/// <summary>模拟数据源：没有 PLC 时用它，随机游走产生接近真实的波动</summary>
public class MockDataSource : IDataSource
{
    private readonly Random _rnd = new();
    private double _temp = 45, _press = 1.2, _speed = 800;
    private int _count;

    public string Name => "模拟数据源";
    public bool IsConnected { get; private set; }

    public void Open() => IsConnected = true;
    public void Close() => IsConnected = false;

    public PlcData Read()
    {
        _temp  = Clamp(_temp  + (_rnd.NextDouble() - 0.48) * 1.6, 20, 95);
        _press = Clamp(_press + (_rnd.NextDouble() - 0.48) * 0.09, 0.4, 2.6);
        _speed = Clamp(_speed + (_rnd.NextDouble() - 0.5) * 40, 0, 1500);
        _count += _rnd.Next(0, 3);

        return new PlcData
        {
            Temperature = _temp,
            Pressure = _press,
            Speed = _speed,
            Count = _count
        };
    }

    private static double Clamp(double v, double min, double max)
        => v < min ? min : (v > max ? max : v);
}
