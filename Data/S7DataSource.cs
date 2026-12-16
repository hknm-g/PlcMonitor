using S7.Net;

namespace PlcMonitor.Data;

/// <summary>真实 PLC 数据源：到现场只要 new S7DataSource("192.168.0.1") 换掉模拟源即可</summary>
public class S7DataSource : IDataSource
{
    private readonly Plc _plc;

    public S7DataSource(string ip, CpuType cpu = CpuType.S71200, short slot = 1)
    {
        _plc = new Plc(cpu, ip, 0, slot);
    }

    public string Name => "S7 真实设备";
    public bool IsConnected => _plc.IsConnected;

    public void Open() => _plc.Open();
    public void Close() { if (_plc.IsConnected) _plc.Close(); }

    /// <summary>地址按你现场的 DB 块实际规划修改</summary>
    public PlcData Read()
    {
        return new PlcData
        {
            Temperature = Convert.ToDouble(_plc.Read("DB1.DBD0")) / 10.0,
            Pressure    = Convert.ToDouble(_plc.Read("DB1.DBD4")) / 100.0,
            Speed       = Convert.ToDouble(_plc.Read("DB1.DBW8")),
            Count       = Convert.ToInt32(_plc.Read("DB1.DBW10"))
        };
    }
}
