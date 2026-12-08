using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmtpBannerChecker
{
    public class MainForm : Form
    {
        private Label lblHost;
        private TextBox txtHost;
        private Label lblPort;
        private TextBox txtPort;
        private Label lblTimeout;
        private NumericUpDown numTimeout;
        private Button btnQuery;
        private Button btnCancel;
        private Button btnClear;
        private Label lblOutput;
        private TextBox txtOutput;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        private CancellationTokenSource _cts;

        public MainForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "SMTP Banner 查詢工具 (Telnet Port 25)";
            this.Size = new Size(760, 500);
            this.MinimumSize = new Size(640, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Regular);
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                // Fallback to default icon if unavailable
            }

            // Top input panel
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 96;
            topPanel.Padding = new Padding(12);

            lblHost = new Label();
            lblHost.Text = "目標 IP / 主機名稱：";
            lblHost.AutoSize = true;
            lblHost.Location = new Point(14, 18);

            txtHost = new TextBox();
            txtHost.Location = new Point(150, 15);
            txtHost.Width = 260;
            txtHost.Text = "";

            lblPort = new Label();
            lblPort.Text = "Port：";
            lblPort.AutoSize = true;
            lblPort.Location = new Point(425, 18);

            txtPort = new TextBox();
            txtPort.Location = new Point(470, 15);
            txtPort.Width = 60;
            txtPort.Text = "25";

            lblTimeout = new Label();
            lblTimeout.Text = "逾時(秒)：";
            lblTimeout.AutoSize = true;
            lblTimeout.Location = new Point(545, 18);

            numTimeout = new NumericUpDown();
            numTimeout.Location = new Point(618, 15);
            numTimeout.Width = 60;
            numTimeout.Minimum = 1;
            numTimeout.Maximum = 60;
            numTimeout.Value = 10;

            btnQuery = new Button();
            btnQuery.Text = "查詢 SMTP Banner";
            btnQuery.Location = new Point(150, 52);
            btnQuery.Size = new Size(150, 32);
            btnQuery.BackColor = Color.FromArgb(0, 120, 215);
            btnQuery.ForeColor = Color.White;
            btnQuery.FlatStyle = FlatStyle.Flat;
            btnQuery.FlatAppearance.BorderSize = 0;
            btnQuery.Cursor = Cursors.Hand;
            btnQuery.Click += BtnQuery_Click;

            btnCancel = new Button();
            btnCancel.Text = "取消";
            btnCancel.Location = new Point(310, 52);
            btnCancel.Size = new Size(80, 32);
            btnCancel.Enabled = false;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += BtnCancel_Click;

            btnClear = new Button();
            btnClear.Text = "清除顯示";
            btnClear.Location = new Point(400, 52);
            btnClear.Size = new Size(90, 32);
            btnClear.Cursor = Cursors.Hand;
            btnClear.Click += BtnClear_Click;

            topPanel.Controls.Add(lblHost);
            topPanel.Controls.Add(txtHost);
            topPanel.Controls.Add(lblPort);
            topPanel.Controls.Add(txtPort);
            topPanel.Controls.Add(lblTimeout);
            topPanel.Controls.Add(numTimeout);
            topPanel.Controls.Add(btnQuery);
            topPanel.Controls.Add(btnCancel);
            topPanel.Controls.Add(btnClear);

            // Output label & panel
            Panel contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(12, 0, 12, 12);

            lblOutput = new Label();
            lblOutput.Text = "Telnet 查詢狀態與 SMTP Banner 結果：";
            lblOutput.Dock = DockStyle.Top;
            lblOutput.Height = 24;

            txtOutput = new TextBox();
            txtOutput.Dock = DockStyle.Fill;
            txtOutput.Multiline = true;
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Both;
            txtOutput.WordWrap = false;
            txtOutput.Font = new Font("Consolas", 10F, FontStyle.Regular);
            txtOutput.BackColor = Color.FromArgb(30, 30, 30);
            txtOutput.ForeColor = Color.FromArgb(230, 230, 230);

            contentPanel.Controls.Add(txtOutput);
            contentPanel.Controls.Add(lblOutput);

            // Status bar
            statusStrip = new StatusStrip();

            ToolStripStatusLabel lblAuthor = new ToolStripStatusLabel();
            lblAuthor.Text = "by ㄚ龍ㄟ唉製作";
            lblAuthor.ForeColor = Color.DimGray;
            lblAuthor.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblAuthor.Padding = new Padding(2, 0, 8, 0);

            lblStatus = new ToolStripStatusLabel();
            lblStatus.Text = "就緒 - 請輸入目標 IP 或主機名稱後點擊「查詢 SMTP Banner」";
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(6, 0, 0, 0);

            statusStrip.Items.Add(lblAuthor);
            statusStrip.Items.Add(lblStatus);

            this.Controls.Add(contentPanel);
            this.Controls.Add(topPanel);
            this.Controls.Add(statusStrip);

            this.AcceptButton = btnQuery;
            this.FormClosing += MainForm_FormClosing;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_cts != null)
            {
                _cts.Cancel();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
            lblStatus.Text = "已清除顯示內容";
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                _cts.Cancel();
                AppendLog("使用者已取消查詢。");
                lblStatus.Text = "已取消";
            }
        }

        private async void BtnQuery_Click(object sender, EventArgs e)
        {
            string host = txtHost.Text.Trim();
            if (string.IsNullOrEmpty(host))
            {
                MessageBox.Show("請輸入目標 IP 或主機名稱。", "輸入提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHost.Focus();
                return;
            }

            int port;
            if (!int.TryParse(txtPort.Text.Trim(), out port) || port < 1 || port > 65535)
            {
                MessageBox.Show("請輸入有效的 Port 號碼 (1 ~ 65535)。", "輸入提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPort.Focus();
                return;
            }

            int timeoutSeconds = (int)numTimeout.Value;

            SetBusyState(true);
            _cts = new CancellationTokenSource();

            AppendSeparator();
            AppendLog(string.Format("開始連線：telnet {0} {1} (逾時設定：{2} 秒)", host, port, timeoutSeconds));
            lblStatus.Text = string.Format("正在連線至 {0}:{1} ...", host, port);

            try
            {
                await QuerySmtpBannerAsync(host, port, timeoutSeconds * 1000, _cts.Token);
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "查詢已取消";
            }
            catch (TimeoutException ex)
            {
                AppendLog("[逾時] " + ex.Message);
                lblStatus.Text = "連線或讀取逾時";
            }
            catch (SocketException ex)
            {
                AppendLog(string.Format("[連線失敗] Socket 錯誤 ({0})：{1}", ex.SocketErrorCode, ex.Message));
                lblStatus.Text = "連線失敗：" + ex.SocketErrorCode;
            }
            catch (Exception ex)
            {
                AppendLog("[錯誤] " + ex.Message);
                lblStatus.Text = "發生錯誤";
            }
            finally
            {
                if (_cts != null)
                {
                    _cts.Dispose();
                    _cts = null;
                }
                SetBusyState(false);
            }
        }

        private async Task QuerySmtpBannerAsync(string host, int port, int timeoutMs, CancellationToken token)
        {
            using (TcpClient client = new TcpClient())
            {
                // 1. Connect with timeout and cancellation
                AppendLog("正在建立 TCP 連線...");
                Task connectTask = client.ConnectAsync(host, port);
                await WaitWithTimeoutAndCancel(connectTask, timeoutMs, token,
                    string.Format("連線至 {0}:{1} 逾時，請確認目標主機是否可達或防火牆是否阻擋 Port {1}。", host, port));

                IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
                string remoteInfo = remoteEndPoint != null
                    ? string.Format("{0}:{1}", remoteEndPoint.Address, remoteEndPoint.Port)
                    : string.Format("{0}:{1}", host, port);

                AppendLog(string.Format("TCP 連線成功 ({0})，等待伺服器回應 SMTP Banner...", remoteInfo));
                lblStatus.Text = "已連線，正在讀取 SMTP Banner...";

                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.ASCII))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.ASCII))
                {
                    writer.NewLine = "\r\n";
                    writer.AutoFlush = true;

                    // 2. Read SMTP Banner (supports multi-line 220- ... 220 ...)
                    List<string> bannerLines = new List<string>();
                    while (true)
                    {
                        Task<string> readTask = reader.ReadLineAsync();
                        string line = await WaitWithTimeoutAndCancel(readTask, timeoutMs, token,
                            "已建立連線，但等待伺服器回傳 SMTP Banner 逾時。");

                        if (line == null)
                        {
                            if (bannerLines.Count == 0)
                            {
                                AppendLog("[結束] 伺服器在回傳 Banner 前即關閉連線。");
                                lblStatus.Text = "連線被伺服器關閉";
                                return;
                            }
                            break;
                        }

                        bannerLines.Add(line);
                        AppendLog("<< " + line);

                        // RFC 5321: multi-line reply has '-' at index 3 (e.g. "220-..."), final line has ' ' or shorter
                        if (line.Length < 4 || line[3] != '-')
                        {
                            break;
                        }
                    }

                    AppendLog("成功取得 SMTP Banner！正在送出 QUIT 結束連線...");

                    // 3. Politely send QUIT
                    try
                    {
                        await writer.WriteLineAsync("QUIT");
                        AppendLog(">> QUIT");

                        Task<string> quitReadTask = reader.ReadLineAsync();
                        string quitReply = await WaitWithTimeoutAndCancel(quitReadTask, 3000, token, null);
                        if (!string.IsNullOrEmpty(quitReply))
                        {
                            AppendLog("<< " + quitReply);
                        }
                    }
                    catch
                    {
                        // Ignore errors while closing politely
                    }

                    AppendLog("連線已關閉，查詢完成。");
                    lblStatus.Text = string.Format("查詢完成 ({0})", remoteInfo);
                }
            }
        }

        private static async Task WaitWithTimeoutAndCancel(Task task, int timeoutMs, CancellationToken token, string timeoutMessage)
        {
            using (CancellationTokenSource delayCts = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                Task delayTask = Task.Delay(timeoutMs, delayCts.Token);
                Task completed = await Task.WhenAny(task, delayTask);
                if (completed == task)
                {
                    delayCts.Cancel();
                    await task;
                    return;
                }

                token.ThrowIfCancellationRequested();
                throw new TimeoutException(timeoutMessage ?? "作業逾時。");
            }
        }

        private static async Task<T> WaitWithTimeoutAndCancel<T>(Task<T> task, int timeoutMs, CancellationToken token, string timeoutMessage)
        {
            using (CancellationTokenSource delayCts = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                Task delayTask = Task.Delay(timeoutMs, delayCts.Token);
                Task completed = await Task.WhenAny(task, delayTask);
                if (completed == task)
                {
                    delayCts.Cancel();
                    return await task;
                }

                token.ThrowIfCancellationRequested();
                throw new TimeoutException(timeoutMessage ?? "作業逾時。");
            }
        }

        private void SetBusyState(bool busy)
        {
            txtHost.Enabled = !busy;
            txtPort.Enabled = !busy;
            numTimeout.Enabled = !busy;
            btnQuery.Enabled = !busy;
            btnCancel.Enabled = busy;
        }

        private void AppendSeparator()
        {
            if (txtOutput.TextLength > 0)
            {
                txtOutput.AppendText(Environment.NewLine + "------------------------------------------------------------" + Environment.NewLine);
            }
        }

        private void AppendLog(string message)
        {
            string line = string.Format("[{0:HH:mm:ss}] {1}", DateTime.Now, message);
            txtOutput.AppendText(line + Environment.NewLine);
            txtOutput.SelectionStart = txtOutput.TextLength;
            txtOutput.ScrollToCaret();
        }
    }
}
