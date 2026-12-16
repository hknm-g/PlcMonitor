namespace PlcMonitor.Data;

/// <summary>一次采集到的设备数据</summary>
public class PlcData
{
    public double Temperature { get; set; }   // 温度 ℃
    public double Pressure { get; set; }      // 压力 MPa
    public double Speed { get; set; }         // 转速 r/min
    public int Count { get; set; }            // 产量 件
    public DateTime Time { get; set; } = DateTime.Now;
}

/// <summary>数据源接口：界面只认这个接口，不关心数据从哪来</summary>
public interface IDataSource
{
    string Name { get; }
    bool IsConnected { get; }
    void Open();
    void Close();
    PlcData Read();
}
