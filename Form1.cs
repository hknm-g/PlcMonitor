using PlcMonitor.Data;
using System.Drawing.Drawing2D;

namespace PlcMonitor;

public partial class Form1 : Form
{
    private readonly IDataSource _source;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 500 };
    private readonly Queue<double> _history = new();
    private const int MaxPoints = 120;

    private Label _lblState = null!, _lblTemp = null!, _lblPress = null!, _lblSpeed = null!, _lblCount = null!;
    private Button _btnStart = null!, _btnStop = null!;
    private Panel _chart = null!;
    private ListBox _lstAlarm = null!;

    public Form1()
    {
        InitializeComponent();

        // ★ 到现场只改这一行：new S7DataSource("192.168.0.1", CpuType.S71200, 1)
        _source = new MockDataSource();

        BuildUI();
        _timer.Tick += OnTick;
        FormClosing += (_, _) => { _timer.Stop(); _source.Close(); };
    }

    // ================= 界面 =================
    private void BuildUI()
    {
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.None;
        Text = "设备运行监控上位机";
        ClientSize = new Size(940, 640);
        BackColor = Color.FromArgb(28, 32, 40);
        ForeColor = Color.White;
        Font = new Font("微软雅黑", 10F);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var top = new Panel { Location = new Point(0, 0), Size = new Size(940, 58), BackColor = Color.FromArgb(20, 24, 30) };
        top.Controls.Add(new Label
        {
            Text = "设备运行监控",
            Location = new Point(18, 7),
            Size = new Size(300, 24),
            Font = new Font("微软雅黑", 12F, FontStyle.Bold)
        });
        _lblState = new Label
        {
            Text = "未连接",
            Location = new Point(18, 32),
            Size = new Size(500, 18),
            ForeColor = Color.Gray,
            Font = new Font("微软雅黑", 9F)
        };
        top.Controls.Add(_lblState);

        _btnStart = MakeButton("开始采集", new Point(724, 13), Color.FromArgb(0, 120, 215));
        _btnStop = MakeButton("停止", new Point(832, 13), Color.FromArgb(88, 94, 104));
        _btnStop.Enabled = false;
        _btnStart.Click += (_, _) => StartCollect();
        _btnStop.Click += (_, _) => StopCollect();
        top.Controls.Add(_btnStart);
        top.Controls.Add(_btnStop);
        Controls.Add(top);

        _lblTemp = MakeCard("温度 ℃", new Point(18, 74));
        _lblPress = MakeCard("压力 MPa", new Point(248, 74));
        _lblSpeed = MakeCard("转速 r/min", new Point(478, 74));
        _lblCount = MakeCard("累计产量 件", new Point(708, 74));

        _chart = new Panel
        {
            Location = new Point(18, 184),
            Size = new Size(904, 250),
            BackColor = Color.FromArgb(20, 24, 30)
        };
        _chart.Paint += (_, e) => DrawTrend(e.Graphics);
        Controls.Add(_chart);

        _lstAlarm = new ListBox
        {
            Location = new Point(18, 450),
            Size = new Size(904, 172),
            BackColor = Color.FromArgb(20, 24, 30),
            ForeColor = Color.FromArgb(230, 180, 90),
            BorderStyle = BorderStyle.None,
            Font = new Font("微软雅黑", 9F),
            IntegralHeight = false
        };
        Controls.Add(_lstAlarm);

        ResumeLayout();
    }

    private Button MakeButton(string text, Point p, Color color) => new()
    {
        Text = text,
        Location = p,
        Size = new Size(96, 32),
        BackColor = color,
        ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("微软雅黑", 9F)
    };

    private Label MakeCard(string title, Point p)
    {
        var card = new Panel { Location = p, Size = new Size(212, 92), BackColor = Color.FromArgb(38, 44, 54) };
        card.Controls.Add(new Label
        {
            Text = title,
            Location = new Point(14, 9),
            Size = new Size(184, 20),
            ForeColor = Color.FromArgb(150, 160, 175),
            Font = new Font("微软雅黑", 9F)
        });
        var value = new Label
        {
            Text = "--",
            Location = new Point(12, 32),
            Size = new Size(188, 50),
            ForeColor = Color.FromArgb(90, 200, 255),
            Font = new Font("Segoe UI", 24F, FontStyle.Bold)
        };
        card.Controls.Add(value);
        Controls.Add(card);
        return value;
    }

    // ================= 趋势图 =================
    private void DrawTrend(Graphics g)
    {
        int w = _chart.ClientSize.Width, h = _chart.ClientSize.Height;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(20, 24, 30));

        using (var f = new Font("微软雅黑", 9F))
        using (var b = new SolidBrush(Color.FromArgb(150, 160, 175)))
            g.DrawString("温度趋势（每格 25 ℃，横向约 60 秒）", f, b, 10, 6);

        using (var pen = new Pen(Color.FromArgb(45, 52, 64)))
            for (int i = 1; i <= 4; i++)
                g.DrawLine(pen, 10, 26 + (h - 40) * i / 4, w - 10, 26 + (h - 40) * i / 4);

        if (_history.Count < 2) return;

        var pts = _history.ToArray();
        var path = new PointF[pts.Length];
        for (int i = 0; i < pts.Length; i++)
        {
            float x = 10 + (w - 20) * (float)i / (MaxPoints - 1);
            float y = 26 + (h - 40) * (float)((100 - pts[i]) / 100.0);
            path[i] = new PointF(x, y);
        }
        using (var line = new Pen(Color.FromArgb(90, 200, 255), 2f))
            g.DrawLines(line, path);
    }

    // ================= 采集 =================
    private void StartCollect()
    {
        try
        {
            _source.Open();
            _timer.Start();
            _btnStart.Enabled = false;
            _btnStop.Enabled = true;
            _lblState.Text = $"已连接 · {_source.Name}";
            _lblState.ForeColor = Color.FromArgb(120, 200, 130);
        }
        catch (Exception ex)
        {
            _lblState.Text = "连接失败：" + ex.Message;
            _lblState.ForeColor = Color.FromArgb(230, 100, 100);
        }
    }

    private void StopCollect()
    {
        _timer.Stop();
        _source.Close();
        _btnStart.Enabled = true;
        _btnStop.Enabled = false;
        _lblState.Text = "已停止";
        _lblState.ForeColor = Color.Gray;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        try
        { 
            var d = _source.Read();

            _lblTemp.Text = d.Temperature.ToString("F1");
            _lblPress.Text = d.Pressure.ToString("F2");
            _lblSpeed.Text = d.Speed.ToString("F0");
            _lblCount.Text = d.Count.ToString();
            _lblState.Text = $"已连接 · {_source.Name} · 最后更新 {DateTime.Now:HH:mm:ss}";
            _lblState.ForeColor = Color.FromArgb(120, 200, 130);

            _history.Enqueue(d.Temperature);
            while (_history.Count > MaxPoints) _history.Dequeue();
            _chart.Invalidate();

            if (d.Temperature > 60)
                AddAlarm($"[警告] 温度过高 {d.Temperature:F1} ℃");
            if (d.Pressure > 2.2)
                AddAlarm($"[警告] 压力过高 {d.Pressure:F2} MPa");
        }
        catch (Exception ex)
        {
            AddAlarm("[故障] " + ex.Message);
            StopCollect();
        }
    }

    private void AddAlarm(string msg)
    {
        _lstAlarm.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}  {msg}");
        while (_lstAlarm.Items.Count > 50)
            _lstAlarm.Items.RemoveAt(_lstAlarm.Items.Count - 1);
    }
}
