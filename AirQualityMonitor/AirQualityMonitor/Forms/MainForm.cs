using System.Data;
using AirQualityMonitor.Models;
using AirQualityMonitor.Services;

namespace AirQualityMonitor.Forms;

public class MainForm : Form
{
    private readonly ApiClient _apiClient;
    private readonly AlarmService _alarmService;
    private readonly DataCollectionService _dataService;
    private bool _uploadEnabled;

    private TableLayoutPanel _mainLayout;
    private Panel _connectionPanel;

    private TextBox _txtHost;
    private TextBox _txtPort;
    private TextBox _txtUsername;
    private TextBox _txtPassword;
    private Button _btnConnect;
    private Button _btnDisconnect;
    private Button _btnStart;
    private Button _btnStop;
    private Label _lblStatus;
    private Label _lblLastUpdate;
    private Label _lblDataCount;
    private CheckBox _chkUploadEnabled;
    private Label _lblUploadStatus;

    private GroupBox _grpDeviceList;
    private ListBox _lstDevices;

    private Panel _dataPanel;
    private GroupBox _grpStationInfo;
    private Label _lblStationName;
    private Label _lblOrgName;
    private Label _lblAddress;
    private Label _lblCoords;
    private Label _lblTimestamp;
    private DataGridView _dgvData;

    private TabControl _tabRight;
    private TabPage _tabLog;
    private ListBox _lstLog;
    private TabPage _tabUpload;
    private ListBox _lstUploadHistory;
    private TabPage _tabAlarm;
    private DataGridView _dgvAlarmThresholds;
    private Button _btnSaveAlarms;
    private CheckBox _chkAlarmEnabled;
    private CheckBox _chkSoundEnabled;

    private StatusStrip _statusBar;
    private ToolStripStatusLabel _statusServer;
    private ToolStripStatusLabel _statusConnection;
    private ToolStripStatusLabel _statusLastRefresh;
    private ToolStripStatusLabel _statusElapsed;

    private GroupBox _grpRefresh;
    private ComboBox _cmbRefreshInterval;
    private GroupBox _grpExport;
    private Button _btnExportCsv;
    private Button _btnExportExcel;
    private Button _btnExportJson;

    public MainForm()
    {
        _apiClient = new ApiClient();
        _alarmService = new AlarmService();
        _dataService = new DataCollectionService(_apiClient, _alarmService);

        InitializeComponent();
        LoadConfig();
        BindEvents();
    }

    private void InitializeComponent()
    {
        Text = "空气质量监测数据采集系统";
        Size = new Size(1280, 820);
        MinimumSize = new Size(1024, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(240, 242, 245);
        Font = new Font("Microsoft YaHei", 9F);

        _mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            Padding = new Padding(8)
        };
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(_mainLayout);

        CreateConnectionPanel();
        CreateBottomPanel();
        CreateDeviceListPanel();
        CreateDataPanel();
        CreateRightTabs();
        CreateStatusBar();

        _mainLayout.Controls.Add(_connectionPanel, 0, 0);
        _mainLayout.SetColumnSpan(_connectionPanel, 3);
        _mainLayout.Controls.Add(_grpDeviceList, 0, 1);
        _mainLayout.Controls.Add(_dataPanel, 1, 1);
        _mainLayout.Controls.Add(_tabRight, 2, 1);
    }

    private void CreateConnectionPanel()
    {
        _connectionPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 8)
        };

        var titleLabel = new Label
        {
            Text = "服务器连接设置",
            Font = new Font("Microsoft YaHei", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            Location = new Point(12, 8),
            AutoSize = true
        };

        var yInput = 40;
        var xStart = 12;
        var lblWidth = 40;
        var txtWidth = 110;
        var gap = 10;

        AddLabelTextBox(_connectionPanel, "服务器:", ref xStart, yInput, lblWidth, txtWidth, out _txtHost, "10.x.x.x");
        xStart += txtWidth + gap;
        AddLabelTextBox(_connectionPanel, "端口:", ref xStart, yInput, 35, 60, out _txtPort, "5656");
        xStart += 60 + gap;
        AddLabelTextBox(_connectionPanel, "用户名:", ref xStart, yInput, 50, 90, out _txtUsername, "Eco2026");
        xStart += 90 + gap;
        AddLabelTextBox(_connectionPanel, "密码:", ref xStart, yInput, 35, 90, out _txtPassword, "Eco2026");
        _txtPassword.UseSystemPasswordChar = true;
        xStart += 90 + gap + 20;

        _btnConnect = CreateButton("连接服务器", xStart, yInput - 2, 90);
        _btnConnect.BackColor = Color.FromArgb(39, 174, 96);
        _connectionPanel.Controls.Add(_btnConnect);

        xStart += 95;
        _btnDisconnect = CreateButton("断开", xStart, yInput - 2, 70);
        _btnDisconnect.BackColor = Color.FromArgb(231, 76, 60);
        _btnDisconnect.Enabled = false;
        _connectionPanel.Controls.Add(_btnDisconnect);

        xStart += 75;
        _btnStart = CreateButton("开始采集", xStart, yInput - 2, 85);
        _btnStart.BackColor = Color.FromArgb(41, 128, 185);
        _btnStart.Enabled = false;
        _connectionPanel.Controls.Add(_btnStart);

        xStart += 90;
        _btnStop = CreateButton("停止采集", xStart, yInput - 2, 85);
        _btnStop.BackColor = Color.FromArgb(149, 165, 166);
        _btnStop.Enabled = false;
        _connectionPanel.Controls.Add(_btnStop);

        xStart += 95;
        _chkUploadEnabled = new CheckBox
        {
            Text = "启用上报 (POST /api/v1/status/data)",
            Location = new Point(xStart, yInput + 2),
            AutoSize = true,
            Checked = false,
            Font = new Font("Microsoft YaHei", 8.5F),
            ForeColor = Color.FromArgb(44, 62, 80)
        };
        _connectionPanel.Controls.Add(_chkUploadEnabled);

        var yStatus = 72;
        _lblStatus = new Label
        {
            Text = "状态: 未连接",
            Location = new Point(12, yStatus),
            AutoSize = true,
            ForeColor = Color.FromArgb(127, 140, 141)
        };
        _connectionPanel.Controls.Add(_lblStatus);

        _lblLastUpdate = new Label
        {
            Text = "最近更新: --",
            Location = new Point(200, yStatus),
            AutoSize = true,
            ForeColor = Color.FromArgb(127, 140, 141)
        };
        _connectionPanel.Controls.Add(_lblLastUpdate);

        _lblDataCount = new Label
        {
            Text = "数据条数: 0",
            Location = new Point(450, yStatus),
            AutoSize = true,
            ForeColor = Color.FromArgb(127, 140, 141)
        };
        _connectionPanel.Controls.Add(_lblDataCount);

        _lblUploadStatus = new Label
        {
            Text = "上报: 未启用",
            Location = new Point(600, yStatus),
            AutoSize = true,
            ForeColor = Color.FromArgb(127, 140, 141)
        };
        _connectionPanel.Controls.Add(_lblUploadStatus);
    }

    private void CreateBottomPanel()
    {
        _grpRefresh = new GroupBox
        {
            Text = "刷新间隔",
            Location = new Point(12, 0),
            Size = new Size(140, 80),
            Font = new Font("Microsoft YaHei", 8F)
        };

        _cmbRefreshInterval = new ComboBox
        {
            Location = new Point(10, 25),
            Size = new Size(120, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbRefreshInterval.Items.AddRange(new object[] { "5 秒", "10 秒", "30 秒", "60 秒", "120 秒", "300 秒" });
        _cmbRefreshInterval.SelectedIndex = 0;
        _grpRefresh.Controls.Add(_cmbRefreshInterval);

        _grpExport = new GroupBox
        {
            Text = "数据导出",
            Location = new Point(160, 0),
            Size = new Size(310, 80),
            Font = new Font("Microsoft YaHei", 8F)
        };

        _btnExportCsv = new Button
        {
            Text = "导出 CSV",
            Location = new Point(10, 25),
            Size = new Size(90, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(52, 152, 219),
            ForeColor = Color.White
        };
        _grpExport.Controls.Add(_btnExportCsv);

        _btnExportExcel = new Button
        {
            Text = "导出 Excel",
            Location = new Point(108, 25),
            Size = new Size(90, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(39, 174, 96),
            ForeColor = Color.White
        };
        _grpExport.Controls.Add(_btnExportExcel);

        _btnExportJson = new Button
        {
            Text = "导出 JSON",
            Location = new Point(206, 25),
            Size = new Size(90, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(155, 89, 182),
            ForeColor = Color.White
        };
        _grpExport.Controls.Add(_btnExportJson);
    }

    private void CreateDeviceListPanel()
    {
        _grpDeviceList = new GroupBox
        {
            Text = "设备列表",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 8, 0),
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold)
        };

        _lstDevices = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Microsoft YaHei", 9F),
            BorderStyle = BorderStyle.FixedSingle,
            IntegralHeight = false
        };
        _grpDeviceList.Controls.Add(_lstDevices);
    }

    private void CreateDataPanel()
    {
        _dataPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 8, 0)
        };

        _grpStationInfo = new GroupBox
        {
            Text = "站点信息",
            Dock = DockStyle.Top,
            Height = 95,
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold)
        };

        _lblStationName = new Label
        {
            Text = "站点: --",
            Location = new Point(12, 22),
            AutoSize = true,
            Font = new Font("Microsoft YaHei", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80)
        };
        _grpStationInfo.Controls.Add(_lblStationName);

        _lblOrgName = new Label
        {
            Text = "组织: --",
            Location = new Point(300, 22),
            AutoSize = true,
            ForeColor = Color.FromArgb(52, 73, 94)
        };
        _grpStationInfo.Controls.Add(_lblOrgName);

        _lblAddress = new Label
        {
            Text = "地址: --",
            Location = new Point(12, 48),
            AutoSize = true,
            ForeColor = Color.FromArgb(52, 73, 94)
        };
        _grpStationInfo.Controls.Add(_lblAddress);

        _lblCoords = new Label
        {
            Text = "经纬度: --",
            Location = new Point(300, 48),
            AutoSize = true,
            ForeColor = Color.FromArgb(52, 73, 94)
        };
        _grpStationInfo.Controls.Add(_lblCoords);

        _lblTimestamp = new Label
        {
            Text = "更新时间: --",
            Location = new Point(12, 72),
            AutoSize = true,
            ForeColor = Color.FromArgb(52, 73, 94)
        };
        _grpStationInfo.Controls.Add(_lblTimestamp);

        _dataPanel.Controls.Add(_grpStationInfo);

        var splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 280,
            IsSplitterFixed = false,
            Panel1MinSize = 200
        };

        var paramPanel = new Panel { Dock = DockStyle.Fill };
        var paramLabel = new Label
        {
            Text = "监测数据",
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            Padding = new Padding(4, 4, 0, 0)
        };

        _dgvData = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Microsoft YaHei", 9F),
                ForeColor = Color.FromArgb(44, 62, 80),
                SelectionBackColor = Color.FromArgb(52, 152, 219),
                SelectionForeColor = Color.White
            }
        };

        _dgvData.Columns.Add(new DataGridViewTextBoxColumn { Name = "Parameter", HeaderText = "参数", DataPropertyName = "Parametr" });
        _dgvData.Columns.Add(new DataGridViewTextBoxColumn { Name = "Value", HeaderText = "数值", DataPropertyName = "Value" });
        _dgvData.Columns.Add(new DataGridViewTextBoxColumn { Name = "Unit", HeaderText = "单位", DataPropertyName = "Unit" });

        _dgvData.EnableHeadersVisualStyles = false;
        _dgvData.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(44, 62, 80),
            ForeColor = Color.White,
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleCenter
        };

        paramPanel.Controls.Add(_dgvData);
        paramPanel.Controls.Add(paramLabel);

        var rightPanel = new Panel { Dock = DockStyle.Fill };
        rightPanel.Controls.Add(_grpRefresh);
        rightPanel.Controls.Add(_grpExport);

        splitContainer.Panel1.Controls.Add(paramPanel);
        splitContainer.Panel2.Controls.Add(rightPanel);

        _dataPanel.Controls.Add(splitContainer);
    }

    private void CreateRightTabs()
    {
        _tabRight = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Microsoft YaHei", 9F)
        };

        _tabLog = new TabPage("运行日志");
        _lstLog = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 8.5F),
            BorderStyle = BorderStyle.None,
            IntegralHeight = false,
            HorizontalScrollbar = true
        };
        _tabLog.Controls.Add(_lstLog);

        _tabUpload = new TabPage("上报记录");
        _lstUploadHistory = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 8.5F),
            BorderStyle = BorderStyle.None,
            IntegralHeight = false,
            HorizontalScrollbar = true
        };
        _tabUpload.Controls.Add(_lstUploadHistory);

        _tabAlarm = new TabPage("报警设置");
        CreateAlarmTab();

        _tabRight.TabPages.Add(_tabLog);
        _tabRight.TabPages.Add(_tabUpload);
        _tabRight.TabPages.Add(_tabAlarm);
    }

    private void CreateAlarmTab()
    {
        _chkAlarmEnabled = new CheckBox
        {
            Text = "启用报警",
            Location = new Point(12, 12),
            AutoSize = true,
            Checked = true,
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold)
        };

        _chkSoundEnabled = new CheckBox
        {
            Text = "声音提示",
            Location = new Point(120, 12),
            AutoSize = true,
            Checked = false
        };

        _dgvAlarmThresholds = new DataGridView
        {
            Location = new Point(12, 40),
            Size = new Size(270, 220),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Microsoft YaHei", 9F) }
        };

        _dgvAlarmThresholds.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Parameter", HeaderText = "参数", ReadOnly = true, Width = 100
        });
        _dgvAlarmThresholds.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Threshold", HeaderText = "报警阈值", Width = 80
        });
        _dgvAlarmThresholds.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Unit", HeaderText = "单位", ReadOnly = true, Width = 60
        });

        _dgvAlarmThresholds.EnableHeadersVisualStyles = false;
        _dgvAlarmThresholds.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(44, 62, 80),
            ForeColor = Color.White,
            Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold)
        };

        _btnSaveAlarms = new Button
        {
            Text = "保存报警设置",
            Location = new Point(12, 270),
            Size = new Size(120, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White
        };

        _tabAlarm.Controls.Add(_chkAlarmEnabled);
        _tabAlarm.Controls.Add(_chkSoundEnabled);
        _tabAlarm.Controls.Add(_dgvAlarmThresholds);
        _tabAlarm.Controls.Add(_btnSaveAlarms);
    }

    private void CreateStatusBar()
    {
        _statusBar = new StatusStrip
        {
            BackColor = Color.FromArgb(44, 62, 80),
            ForeColor = Color.White,
            Font = new Font("Microsoft YaHei", 8F)
        };

        _statusServer = new ToolStripStatusLabel
        {
            Text = "服务器: --",
            ForeColor = Color.FromArgb(189, 195, 199)
        };
        _statusConnection = new ToolStripStatusLabel
        {
            Text = "连接: 未连接",
            ForeColor = Color.FromArgb(231, 76, 60)
        };
        _statusLastRefresh = new ToolStripStatusLabel
        {
            Text = "最近刷新: --",
            ForeColor = Color.FromArgb(189, 195, 199)
        };
        _statusElapsed = new ToolStripStatusLabel
        {
            Text = "刷新耗时: --",
            ForeColor = Color.FromArgb(189, 195, 199),
            Margin = new Padding(20, 0, 0, 0)
        };

        _statusBar.Items.Add(_statusServer);
        _statusBar.Items.Add(new ToolStripSeparator());
        _statusBar.Items.Add(_statusConnection);
        _statusBar.Items.Add(new ToolStripSeparator());
        _statusBar.Items.Add(_statusLastRefresh);
        _statusBar.Items.Add(new ToolStripSeparator());
        _statusBar.Items.Add(_statusElapsed);

        Controls.Add(_statusBar);
    }

    private void LoadConfig()
    {
        var cfg = AppConfig.Settings;
        _txtHost.Text = cfg.Server.Host;
        _txtPort.Text = cfg.Server.Port.ToString();
        _txtUsername.Text = cfg.Server.Username;
        _txtPassword.Text = cfg.Server.Password;

        var intervalIndex = cfg.Refresh.IntervalSeconds switch
        {
            5 => 0, 10 => 1, 30 => 2, 60 => 3, 120 => 4, 300 => 5, _ => 0
        };
        _cmbRefreshInterval.SelectedIndex = intervalIndex;

        _chkAlarmEnabled.Checked = cfg.Alarms.Enabled;
        _chkSoundEnabled.Checked = cfg.Alarms.SoundEnabled;
        _alarmService.Enabled = cfg.Alarms.Enabled;
        _alarmService.SoundEnabled = cfg.Alarms.SoundEnabled;
        _alarmService.LoadThresholds(cfg.Alarms.Thresholds);

        RefreshAlarmGrid();
        UpdateStatusBar();

        _statusServer.Text = $"服务器: {cfg.Server.Host}:{cfg.Server.Port}";

        if (cfg.Refresh.AutoStart)
        {
            BeginInvoke(async () =>
            {
                _apiClient.Configure(cfg.Server.Host, cfg.Server.Port, cfg.Server.Username, cfg.Server.Password);
                var connected = await _dataService.ConnectAsync();
                if (connected)
                {
                    _dataService.Start();
                    SetConnectedState(true);
                }
                else
                {
                    LogService.Warn("自动连接失败，请检查服务器配置");
                }
            });
        }
    }

    private void BindEvents()
    {
        _btnConnect.Click += async (s, e) => await ConnectAsync();
        _btnDisconnect.Click += (s, e) => Disconnect();
        _btnStart.Click += (s, e) => StartCollection();
        _btnStop.Click += (s, e) => StopCollection();

        _chkUploadEnabled.CheckedChanged += (s, e) =>
        {
            _uploadEnabled = _chkUploadEnabled.Checked;
            _lblUploadStatus.Text = _uploadEnabled ? "上报: 已启用" : "上报: 未启用";
            _lblUploadStatus.ForeColor = _uploadEnabled ? Color.FromArgb(39, 174, 96) : Color.FromArgb(127, 140, 141);
            LogService.Info(_uploadEnabled ? "数据上报已启用 (POST /api/v1/status/data)" : "数据上报已禁用");
        };

        _cmbRefreshInterval.SelectedIndexChanged += (s, e) =>
        {
            var seconds = _cmbRefreshInterval.SelectedIndex switch
            {
                0 => 5, 1 => 10, 2 => 30, 3 => 60, 4 => 120, 5 => 300, _ => 5
            };
            _dataService.SetInterval(seconds);
            AppConfig.Settings.Refresh.IntervalSeconds = seconds;
            AppConfig.Save();
        };

        _dataService.OnDataReceived += OnDataReceived;
        _dataService.OnUploadCompleted += OnUploadCompleted;
        _dataService.OnStatusChanged += OnStatusChanged;
        _dataService.OnRefreshCompleted += OnRefreshCompleted;
        _dataService.OnError += OnError;

        _alarmService.OnAlarmTriggered += OnAlarmTriggered;
        _alarmService.OnAlarmCleared += OnAlarmCleared;

        LogService.OnLogAdded += OnLogAdded;

        _lstDevices.SelectedIndexChanged += OnDeviceSelected;

        _btnExportCsv.Click += (s, e) => ExportData("csv");
        _btnExportExcel.Click += (s, e) => ExportData("xlsx");
        _btnExportJson.Click += (s, e) => ExportData("json");

        _btnSaveAlarms.Click += (s, e) => SaveAlarmSettings();
        _chkAlarmEnabled.CheckedChanged += (s, e) =>
        {
            _alarmService.Enabled = _chkAlarmEnabled.Checked;
            AppConfig.Settings.Alarms.Enabled = _chkAlarmEnabled.Checked;
        };
        _chkSoundEnabled.CheckedChanged += (s, e) =>
        {
            _alarmService.SoundEnabled = _chkSoundEnabled.Checked;
            AppConfig.Settings.Alarms.SoundEnabled = _chkSoundEnabled.Checked;
        };

        FormClosing += (s, e) =>
        {
            _dataService.Stop();
            SaveConnectionConfig();
            AppConfig.Save();
        };
    }

    private async Task ConnectAsync()
    {
        SaveConnectionConfig();

        var cfg = AppConfig.Settings;
        _apiClient.Configure(cfg.Server.Host, cfg.Server.Port, cfg.Server.Username, cfg.Server.Password);

        SetUiEnabled(false);
        _btnConnect.Enabled = false;

        var connected = await _dataService.ConnectAsync();

        if (connected)
        {
            SetConnectedState(true);
            await _dataService.FetchOnceAsync();
        }
        else
        {
            MessageBox.Show("连接服务器失败，请检查服务器地址和认证信息。", "连接失败",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            _btnConnect.Enabled = true;
            SetConnectedState(false);
        }
    }

    private void Disconnect()
    {
        _dataService.Stop();
        SetConnectedState(false);
        _lblStatus.Text = "状态: 已断开";
        _lblStatus.ForeColor = Color.FromArgb(127, 140, 141);
        _statusConnection.Text = "连接: 已断开";
        _statusConnection.ForeColor = Color.FromArgb(231, 76, 60);
        _btnConnect.Enabled = true;
        _btnDisconnect.Enabled = false;
        _btnStart.Enabled = false;
        _btnStop.Enabled = false;
        LogService.Info("已断开服务器连接");
    }

    private void StartCollection()
    {
        _dataService.Start();
        _btnStart.Enabled = false;
        _btnStop.Enabled = true;
    }

    private void StopCollection()
    {
        _dataService.Stop();
        _btnStart.Enabled = true;
        _btnStop.Enabled = false;
        _lblStatus.Text = "状态: 已停止";
        _lblStatus.ForeColor = Color.FromArgb(243, 156, 18);
        _statusConnection.Text = "连接: 已连接（停止采集）";
        _statusConnection.ForeColor = Color.FromArgb(243, 156, 18);
    }

    private void SetConnectedState(bool connected)
    {
        _btnConnect.Enabled = !connected;
        _btnDisconnect.Enabled = connected;
        _btnStart.Enabled = connected;
        _btnStop.Enabled = false;

        if (connected)
        {
            _lblStatus.Text = "状态: 已连接";
            _lblStatus.ForeColor = Color.FromArgb(39, 174, 96);
            _statusConnection.Text = "连接: 已连接";
            _statusConnection.ForeColor = Color.FromArgb(39, 174, 96);
        }
    }

    private void OnDataReceived(List<DeviceDataResponse> data)
    {
        if (InvokeRequired)
        {
            Invoke(() => OnDataReceived(data));
            return;
        }

        UpdateDeviceList(data);
        _lblDataCount.Text = $"数据条数: {data.Count}";

        if (data.Count > 0)
        {
            _lstDevices.SelectedIndex = 0;
        }

        if (_uploadEnabled && data.Count > 0)
        {
            _ = UploadAllStationsAsync(data);
        }
    }

    private async Task UploadAllStationsAsync(List<DeviceDataResponse> data)
    {
        foreach (var station in data)
        {
            var request = ConvertToUploadRequest(station);
            try
            {
                await _dataService.UploadDataAsync(request);
            }
            catch
            {
            }
        }
    }

    private UploadRequest ConvertToUploadRequest(DeviceDataResponse station)
    {
        var statusJson = new Dictionary<string, object>();

        if (station.Devices.Count > 0)
        {
            var device = station.Devices[0];
            foreach (var param in device.Data)
            {
                statusJson[param.Parametr] = new Dictionary<string, object>
                {
                    ["value"] = param.Value,
                    ["unit"] = param.Unit
                };
            }
        }

        return new UploadRequest
        {
            DeviceName = station.Name,
            Organization = station.OrganizationName,
            Status = "online",
            StatusJson = statusJson
        };
    }

    private void UpdateDeviceList(List<DeviceDataResponse> data)
    {
        var selectedIndex = _lstDevices.SelectedIndex;
        _lstDevices.Items.Clear();

        foreach (var station in data)
        {
            _lstDevices.Items.Add(station.Name);
        }

        if (selectedIndex >= 0 && selectedIndex < _lstDevices.Items.Count)
            _lstDevices.SelectedIndex = selectedIndex;
        else if (_lstDevices.Items.Count > 0)
            _lstDevices.SelectedIndex = 0;
    }

    private void OnDeviceSelected(object? sender, EventArgs e)
    {
        if (_lstDevices.SelectedIndex < 0) return;

        var data = _dataService.LastData;
        if (_lstDevices.SelectedIndex >= data.Count) return;

        var station = data[_lstDevices.SelectedIndex];
        DisplayStationData(station);
    }

    private void DisplayStationData(DeviceDataResponse station)
    {
        _lblStationName.Text = $"站点: {station.Name}";
        _lblOrgName.Text = $"组织: {station.OrganizationName}";
        _lblAddress.Text = $"地址: {station.Address}";
        _lblCoords.Text = $"经纬度: {station.Latitude}, {station.Longitude}";
        _lblTimestamp.Text = $"更新时间: {station.Timestamp}";

        _dgvData.Rows.Clear();

        if (station.Devices.Count > 0)
        {
            var device = station.Devices[0];
            foreach (var param in device.Data)
            {
                var rowIndex = _dgvData.Rows.Add(param.Parametr, param.Value, param.Unit);

                if (_alarmService.Enabled)
                {
                    var thresholds = _alarmService.GetThresholds();
                    if (thresholds.TryGetValue(param.Parametr, out var threshold) && param.Value > threshold)
                    {
                        _dgvData.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230);
                        _dgvData.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                    }
                }
            }
        }

        _dgvData.ClearSelection();
    }

    private void OnUploadCompleted(UploadResponse response)
    {
        if (InvokeRequired)
        {
            Invoke(() => OnUploadCompleted(response));
            return;
        }

        var status = response.Success ? "成功" : "失败";
        var msg = $"[{DateTime.Now:HH:mm:ss}] 上报{status}: {response.Message}";
        _lstUploadHistory.Items.Add(msg);
        if (_lstUploadHistory.Items.Count > 500)
            _lstUploadHistory.Items.RemoveAt(0);
        _lstUploadHistory.TopIndex = _lstUploadHistory.Items.Count - 1;

        _lblUploadStatus.Text = response.Success ? "上报: 成功" : $"上报: 失败";
        _lblUploadStatus.ForeColor = response.Success ? Color.FromArgb(39, 174, 96) : Color.FromArgb(231, 76, 60);
    }

    private void OnStatusChanged(string status)
    {
        if (InvokeRequired)
        {
            Invoke(() => OnStatusChanged(status));
            return;
        }
        _lblStatus.Text = $"状态: {status}";
    }

    private void OnRefreshCompleted(TimeSpan elapsed, DateTime updateTime)
    {
        if (InvokeRequired)
        {
            Invoke(() => OnRefreshCompleted(elapsed, updateTime));
            return;
        }
        _lblLastUpdate.Text = $"最近更新: {updateTime:HH:mm:ss}";
        _statusLastRefresh.Text = $"最近刷新: {updateTime:HH:mm:ss}";
        _statusElapsed.Text = $"刷新耗时: {elapsed.TotalMilliseconds:F0}ms";
    }

    private void OnError(string message)
    {
    }

    private void OnLogAdded(string message)
    {
        if (InvokeRequired)
        {
            Invoke(() => OnLogAdded(message));
            return;
        }

        _lstLog.Items.Add(message);
        if (_lstLog.Items.Count > 1000)
            _lstLog.Items.RemoveAt(0);

        _lstLog.TopIndex = _lstLog.Items.Count - 1;
    }

    private void OnAlarmTriggered(string parameter, double value, double threshold)
    {
        if (InvokeRequired)
        {
            Invoke(() => OnAlarmTriggered(parameter, value, threshold));
            return;
        }

        _connectionPanel.BackColor = Color.FromArgb(255, 200, 200);

        if (_alarmService.SoundEnabled)
        {
            try { System.Media.SystemSounds.Beep.Play(); } catch { }
        }

        var timer = new System.Windows.Forms.Timer { Interval = 2000 };
        timer.Tick += (s, e) =>
        {
            if (!_alarmService.HasActiveAlarms())
                _connectionPanel.BackColor = Color.White;
            timer.Stop();
            timer.Dispose();
        };
        timer.Start();
    }

    private void OnAlarmCleared()
    {
        if (InvokeRequired)
        {
            Invoke(() => OnAlarmCleared());
            return;
        }
        _connectionPanel.BackColor = Color.White;
    }

    private void ExportData(string format)
    {
        if (_dataService.LastData.Count == 0)
        {
            MessageBox.Show("没有数据可以导出。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var filter = format switch
        {
            "csv" => "CSV 文件|*.csv",
            "xlsx" => "Excel 文件|*.xlsx",
            "json" => "JSON 文件|*.json",
            _ => "所有文件|*.*"
        };

        using var dialog = new SaveFileDialog
        {
            Filter = filter,
            FileName = $"空气质量数据_{DateTime.Now:yyyyMMdd_HHmmss}.{format}",
            DefaultExt = format,
            Title = "导出数据"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            switch (format)
            {
                case "csv":
                    ExportService.ExportToCsv(_dataService.LastData, dialog.FileName);
                    break;
                case "xlsx":
                    ExportService.ExportToExcel(_dataService.LastData, dialog.FileName);
                    break;
                case "json":
                    ExportService.ExportToJson(_dataService.LastData, dialog.FileName);
                    break;
            }

            LogService.Info($"数据导出成功: {dialog.FileName}");
            MessageBox.Show($"数据已导出到:\n{dialog.FileName}", "导出成功",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            LogService.Error($"导出失败: {ex.Message}", ex);
            MessageBox.Show($"导出失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveAlarmSettings()
    {
        AppConfig.Settings.Alarms.Enabled = _chkAlarmEnabled.Checked;
        AppConfig.Settings.Alarms.SoundEnabled = _chkSoundEnabled.Checked;
        AppConfig.Settings.Alarms.Thresholds.Clear();

        foreach (DataGridViewRow row in _dgvAlarmThresholds.Rows)
        {
            if (row.Cells[0].Value != null && row.Cells[1].Value != null)
            {
                var param = row.Cells[0].Value.ToString()!;
                if (double.TryParse(row.Cells[1].Value.ToString(), out var threshold))
                {
                    AppConfig.Settings.Alarms.Thresholds[param] = threshold;
                }
            }
        }

        _alarmService.LoadThresholds(AppConfig.Settings.Alarms.Thresholds);
        AppConfig.Save();
        LogService.Info("报警设置已保存");
        MessageBox.Show("报警设置已保存。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

        if (_dataService.LastData.Count > 0)
        {
            OnDataReceived(_dataService.LastData);
        }
    }

    private void RefreshAlarmGrid()
    {
        _dgvAlarmThresholds.Rows.Clear();
        var thresholds = _alarmService.GetThresholds();

        var defaultThresholds = new Dictionary<string, (double value, string unit)>
        {
            ["CO"] = (10, "mg/m³"),
            ["NO"] = (5, "mg/m³"),
            ["NO₂"] = (1, "mg/m³"),
            ["SO₂"] = (2, "mg/m³"),
            ["PM₂.₅"] = (75, "mg/m³"),
            ["PM₁₀"] = (150, "mg/m³"),
            ["温度"] = (50, "℃"),
            ["湿度"] = (95, "%"),
            ["风速"] = (20, "m/s"),
            ["排放流速"] = (30, "m³/s"),
            ["大气压力"] = (1050, "hPa")
        };

        foreach (var kv in defaultThresholds)
        {
            var threshold = thresholds.TryGetValue(kv.Key, out var t) ? t : kv.Value.value;
            _dgvAlarmThresholds.Rows.Add(kv.Key, threshold, kv.Value.unit);
        }
    }

    private void SaveConnectionConfig()
    {
        var cfg = AppConfig.Settings;
        cfg.Server.Host = _txtHost.Text.Trim();
        if (int.TryParse(_txtPort.Text.Trim(), out var port))
            cfg.Server.Port = port;
        cfg.Server.Username = _txtUsername.Text.Trim();
        cfg.Server.Password = _txtPassword.Text;
        AppConfig.Save();
    }

    private void SetUiEnabled(bool enabled)
    {
        foreach (Control c in _connectionPanel.Controls)
        {
            if (c is Button b && b != _btnConnect)
                b.Enabled = enabled;
        }
    }

    private void UpdateStatusBar()
    {
        var cfg = AppConfig.Settings;
        _statusServer.Text = $"服务器: {cfg.Server.Host}:{cfg.Server.Port}";
    }

    private void AddLabelTextBox(Panel parent, string labelText, ref int x, int y,
        int lblWidth, int txtWidth, out TextBox textBox, string defaultValue)
    {
        var label = new Label
        {
            Text = labelText,
            Location = new Point(x, y + 3),
            Size = new Size(lblWidth, 20),
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.FromArgb(44, 62, 80)
        };
        parent.Controls.Add(label);

        textBox = new TextBox
        {
            Location = new Point(x + lblWidth + 2, y),
            Size = new Size(txtWidth, 24),
            Text = defaultValue,
            BorderStyle = BorderStyle.FixedSingle
        };
        parent.Controls.Add(textBox);
    }

    private Button CreateButton(string text, int x, int y, int width)
    {
        return new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 30),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            Font = new Font("Microsoft YaHei", 8.5F),
            Cursor = Cursors.Hand,
            FlatAppearance = { BorderSize = 0 }
        };
    }
}
