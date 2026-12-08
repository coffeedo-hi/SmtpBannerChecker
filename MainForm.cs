using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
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
        private Button btnGeoIp;
        private Button btnPing;
        private Button btnCancel;
        private Button btnClear;
        private CheckBox chkAutoGeoIp;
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
            this.Text = "SMTP Banner 查詢工具 (Telnet / Geo-IP / Ping)";
            this.Size = new Size(760, 500);
            this.MinimumSize = new Size(740, 400);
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
            topPanel.Height = 122;
            topPanel.Padding = new Padding(12);

            lblHost = new Label();
            lblHost.Text = "目標 IP / 主機名稱：";
            lblHost.AutoSize = true;
            lblHost.Location = new Point(14, 18);

            txtHost = new TextBox();
            txtHost.Location = new Point(150, 15);
            txtHost.Width = 260;
            txtHost.MaxLength = 253;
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
            btnQuery.Size = new Size(148, 32);
            btnQuery.BackColor = Color.FromArgb(0, 120, 215);
            btnQuery.ForeColor = Color.White;
            btnQuery.FlatStyle = FlatStyle.Flat;
            btnQuery.FlatAppearance.BorderSize = 0;
            btnQuery.Cursor = Cursors.Hand;
            btnQuery.Click += BtnQuery_Click;

            btnGeoIp = new Button();
            btnGeoIp.Text = "查詢 Geo-IP 國家";
            btnGeoIp.Location = new Point(306, 52);
            btnGeoIp.Size = new Size(134, 32);
            btnGeoIp.BackColor = Color.FromArgb(16, 124, 65);
            btnGeoIp.ForeColor = Color.White;
            btnGeoIp.FlatStyle = FlatStyle.Flat;
            btnGeoIp.FlatAppearance.BorderSize = 0;
            btnGeoIp.Cursor = Cursors.Hand;
            btnGeoIp.Click += BtnGeoIp_Click;

            btnPing = new Button();
            btnPing.Text = "Ping 測試";
            btnPing.Location = new Point(448, 52);
            btnPing.Size = new Size(96, 32);
            btnPing.BackColor = Color.FromArgb(92, 45, 145);
            btnPing.ForeColor = Color.White;
            btnPing.FlatStyle = FlatStyle.Flat;
            btnPing.FlatAppearance.BorderSize = 0;
            btnPing.Cursor = Cursors.Hand;
            btnPing.Click += BtnPing_Click;

            btnCancel = new Button();
            btnCancel.Text = "取消";
            btnCancel.Location = new Point(552, 52);
            btnCancel.Size = new Size(72, 32);
            btnCancel.Enabled = false;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += BtnCancel_Click;

            btnClear = new Button();
            btnClear.Text = "清除顯示";
            btnClear.Location = new Point(632, 52);
            btnClear.Size = new Size(84, 32);
            btnClear.Cursor = Cursors.Hand;
            btnClear.Click += BtnClear_Click;

            chkAutoGeoIp = new CheckBox();
            chkAutoGeoIp.Text = "查詢 SMTP Banner 時自動透過 HTTPS 查詢外部 Geo-IP（預設關閉，避免未預期對外傳送目標 IP）";
            chkAutoGeoIp.AutoSize = true;
            chkAutoGeoIp.Location = new Point(150, 92);
            chkAutoGeoIp.Checked = false;
            chkAutoGeoIp.ForeColor = Color.FromArgb(70, 70, 70);

            topPanel.Controls.Add(lblHost);
            topPanel.Controls.Add(txtHost);
            topPanel.Controls.Add(lblPort);
            topPanel.Controls.Add(txtPort);
            topPanel.Controls.Add(lblTimeout);
            topPanel.Controls.Add(numTimeout);
            topPanel.Controls.Add(btnQuery);
            topPanel.Controls.Add(btnGeoIp);
            topPanel.Controls.Add(btnPing);
            topPanel.Controls.Add(btnCancel);
            topPanel.Controls.Add(btnClear);
            topPanel.Controls.Add(chkAutoGeoIp);

            // Output label & panel
            Panel contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(12, 0, 12, 12);

            lblOutput = new Label();
            lblOutput.Text = "查詢狀態與結果（SMTP Banner / Geo-IP / Ping）：";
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
            string host;
            if (!TryValidateHostInput(out host))
            {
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

                if (remoteEndPoint != null && chkAutoGeoIp.Checked)
                {
                    await TryLogGeoIpQuietlyAsync(remoteEndPoint.Address, Math.Min(timeoutMs, 8000), token);
                }

                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.ASCII))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.ASCII))
                {
                    writer.NewLine = "\r\n";
                    writer.AutoFlush = true;

                    // 2. Read SMTP Banner with line/size limits (anti-DoS)
                    const int maxBannerLines = 32;
                    const int maxLineChars = 1024;
                    const int maxTotalChars = 8192;
                    int totalChars = 0;

                    List<string> bannerLines = new List<string>();
                    while (true)
                    {
                        if (bannerLines.Count >= maxBannerLines || totalChars >= maxTotalChars)
                        {
                            AppendLog("[安全限制] 伺服器 Banner 回應超過安全上限，已中止繼續讀取。");
                            break;
                        }

                        string line = await ReadLineLimitedAsync(reader, maxLineChars, timeoutMs, token,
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

                        totalChars += line.Length;
                        string safeLine = SanitizeOutput(line);
                        bannerLines.Add(safeLine);
                        AppendLog("<< " + safeLine);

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

                        string quitReply = await ReadLineLimitedAsync(reader, maxLineChars, 3000, token, null);
                        if (!string.IsNullOrEmpty(quitReply))
                        {
                            AppendLog("<< " + SanitizeOutput(quitReply));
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

        private async void BtnGeoIp_Click(object sender, EventArgs e)
        {
            string host;
            if (!TryValidateHostInput(out host))
            {
                return;
            }

            int timeoutSeconds = (int)numTimeout.Value;

            SetBusyState(true);
            _cts = new CancellationTokenSource();

            AppendSeparator();
            AppendLog(string.Format("開始查詢 Geo-IP 國家：{0}", host));
            lblStatus.Text = string.Format("正在查詢 {0} 的 Geo-IP 資訊...", host);

            try
            {
                IPAddress ip = await ResolveHostToIpAsync(host, timeoutSeconds * 1000, _cts.Token);
                if (!string.Equals(host, ip.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    AppendLog(string.Format("DNS 解析結果：{0} -> {1}", host, ip));
                }

                await QueryAndDisplayGeoIpAsync(ip, timeoutSeconds * 1000, _cts.Token);
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "查詢已取消";
            }
            catch (TimeoutException ex)
            {
                AppendLog("[逾時] " + ex.Message);
                lblStatus.Text = "Geo-IP 查詢逾時";
            }
            catch (SocketException ex)
            {
                AppendLog(string.Format("[DNS 解析失敗] ({0})：{1}", ex.SocketErrorCode, ex.Message));
                lblStatus.Text = "DNS 解析失敗";
            }
            catch (Exception ex)
            {
                AppendLog("[錯誤] " + ex.Message);
                lblStatus.Text = "Geo-IP 查詢失敗";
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

        private async Task TryLogGeoIpQuietlyAsync(IPAddress ip, int timeoutMs, CancellationToken token)
        {
            try
            {
                if (IsPrivateOrLocalIp(ip))
                {
                    AppendLog(string.Format("[Geo-IP] {0} 為區域網路 / 本機位址（無公開國家資訊）", ip));
                    return;
                }

                GeoIpResult info = await FetchGeoIpAsync(ip.ToString(), timeoutMs, token);
                if (info != null)
                {
                    AppendLog(string.Format("[Geo-IP] 國家：{0} ({1}) | 地區：{2} | ISP：{3}",
                        SanitizeOutput(info.Country), SanitizeOutput(info.CountryCode),
                        SanitizeOutput(info.LocationText), SanitizeOutput(info.IspText)));
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                // Keep SMTP banner query unaffected if Geo-IP lookup fails
            }
        }

        private async Task QueryAndDisplayGeoIpAsync(IPAddress ip, int timeoutMs, CancellationToken token)
        {
            if (IsPrivateOrLocalIp(ip))
            {
                AppendLog(string.Format("[Geo-IP] {0} 為區域網路 / 本機位址，無公開國家資訊。", ip));
                lblStatus.Text = string.Format("Geo-IP 查詢完成：{0} (區網/本機 IP)", ip);
                return;
            }

            GeoIpResult info = await FetchGeoIpAsync(ip.ToString(), timeoutMs, token);
            if (info == null)
            {
                AppendLog("[Geo-IP] 無法取得國家資訊，請確認網路連線或稍後再試。");
                lblStatus.Text = "Geo-IP 查詢失敗";
                return;
            }

            AppendLog(string.Format("  IP 位址   ：{0}", SanitizeOutput(info.Ip)));
            AppendLog(string.Format("  所屬國家  ：{0} ({1})", SanitizeOutput(info.Country), SanitizeOutput(info.CountryCode)));
            if (!string.IsNullOrEmpty(info.LocationText))
            {
                AppendLog(string.Format("  地區/城市 ：{0}", SanitizeOutput(info.LocationText)));
            }
            if (!string.IsNullOrEmpty(info.IspText))
            {
                AppendLog(string.Format("  ISP / 組織：{0}", SanitizeOutput(info.IspText)));
            }
            AppendLog("Geo-IP 查詢完成。");
            lblStatus.Text = string.Format("Geo-IP 查詢完成：{0} - {1} ({2})",
                SanitizeOutput(info.Ip), SanitizeOutput(info.Country), SanitizeOutput(info.CountryCode));
        }

        private static async Task<IPAddress> ResolveHostToIpAsync(string host, int timeoutMs, CancellationToken token)
        {
            IPAddress parsed;
            if (IPAddress.TryParse(host, out parsed))
            {
                return parsed;
            }

            Task<IPAddress[]> dnsTask = Dns.GetHostAddressesAsync(host);
            IPAddress[] addresses = await WaitWithTimeoutAndCancel(dnsTask, timeoutMs, token,
                string.Format("解析主機名稱 {0} 逾時。", host));

            if (addresses == null || addresses.Length == 0)
            {
                throw new Exception("找不到對應的 IP 位址。");
            }

            foreach (IPAddress addr in addresses)
            {
                if (addr.AddressFamily == AddressFamily.InterNetwork)
                {
                    return addr;
                }
            }

            return addresses[0];
        }

        private static bool IsPrivateOrLocalIp(IPAddress ip)
        {
            if (ip == null)
            {
                return true;
            }

            if (ip.IsIPv4MappedToIPv6)
            {
                ip = ip.MapToIPv4();
            }

            if (IPAddress.IsLoopback(ip) || IPAddress.Any.Equals(ip) || IPAddress.IPv6Any.Equals(ip))
            {
                return true;
            }

            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                byte[] b = ip.GetAddressBytes();
                if (b[0] == 0) return true;                                // 0.0.0.0/8
                if (b[0] == 10) return true;                               // 10.0.0.0/8 (RFC 1918)
                if (b[0] == 100 && b[1] >= 64 && b[1] <= 127) return true; // 100.64.0.0/10 (CGNAT)
                if (b[0] == 127) return true;                              // 127.0.0.0/8 (Loopback)
                if (b[0] == 169 && b[1] == 254) return true;               // 169.254.0.0/16 (Link-local)
                if (b[0] == 172 && b[1] >= 16 && b[1] <= 31) return true;  // 172.16.0.0/12 (RFC 1918)
                if (b[0] == 192 && b[1] == 168) return true;               // 192.168.0.0/16 (RFC 1918)
                if (b[0] >= 224) return true;                              // 224.0.0.0/4 Multicast & 240.0.0.0/4 Reserved
                return false;
            }

            if (ip.AddressFamily == AddressFamily.InterNetworkV6)
            {
                if (ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal || ip.IsIPv6Multicast)
                {
                    return true;
                }
                byte[] b = ip.GetAddressBytes();
                // Unique Local Address (fc00::/7)
                if ((b[0] & 0xFE) == 0xFC)
                {
                    return true;
                }
            }

            return false;
        }

        private static async Task<GeoIpResult> FetchGeoIpAsync(string ip, int timeoutMs, CancellationToken token)
        {
            // Enforce TLS 1.2 for HTTPS requests on .NET Framework 4.x
            try
            {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
            }
            catch
            {
            }

            // Primary API (HTTPS only): ipwho.is
            try
            {
                string primaryUrl = "https://ipwho.is/" + Uri.EscapeDataString(ip);
                string primaryJson = await HttpGetStringAsync(primaryUrl, timeoutMs, token);
                GeoIpResult result = ParseIpWhoIsResponse(primaryJson, ip);
                if (result != null)
                {
                    return result;
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                // Fall through to HTTPS backup API
            }

            // Backup API (HTTPS only): ipapi.co
            string backupUrl = "https://ipapi.co/" + Uri.EscapeDataString(ip) + "/json/";
            string backupJson = await HttpGetStringAsync(backupUrl, timeoutMs, token);
            return ParseIpApiCoResponse(backupJson, ip);
        }

        private static async Task<string> HttpGetStringAsync(string url, int timeoutMs, CancellationToken token)
        {
            const int maxResponseChars = 65536; // 64 KB limit (anti-DoS)
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Timeout = timeoutMs;
            request.ReadWriteTimeout = timeoutMs;
            request.AllowAutoRedirect = false;
            request.UserAgent = "SmtpBannerChecker/1.1";

            using (token.Register(delegate { try { request.Abort(); } catch { } }))
            {
                Task<WebResponse> respTask = request.GetResponseAsync();
                using (WebResponse response = await WaitWithTimeoutAndCancel(respTask, timeoutMs, token, "Geo-IP 查詢連線逾時。"))
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    StringBuilder sb = new StringBuilder();
                    char[] buf = new char[4096];
                    while (true)
                    {
                        Task<int> readTask = reader.ReadAsync(buf, 0, buf.Length);
                        int read = await WaitWithTimeoutAndCancel(readTask, timeoutMs, token, "讀取 Geo-IP 回應逾時。");
                        if (read <= 0)
                        {
                            break;
                        }
                        sb.Append(buf, 0, read);
                        if (sb.Length > maxResponseChars)
                        {
                            throw new Exception("Geo-IP 回應內容超過安全大小上限（64 KB），已中止讀取。");
                        }
                    }
                    return sb.ToString();
                }
            }
        }

        private static GeoIpResult ParseIpApiCoResponse(string json, string fallbackIp)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> dict = serializer.Deserialize<Dictionary<string, object>>(json);
            if (dict == null) return null;

            object errObj;
            if (dict.TryGetValue("error", out errObj) && errObj is bool && (bool)errObj)
            {
                string reason = GetDictString(dict, "reason");
                throw new Exception("Geo-IP API 回傳失敗：" + SanitizeOutput(reason));
            }

            GeoIpResult res = new GeoIpResult();
            res.Ip = GetDictString(dict, "ip");
            if (string.IsNullOrEmpty(res.Ip)) res.Ip = fallbackIp;
            res.Country = GetDictString(dict, "country_name");
            res.CountryCode = GetDictString(dict, "country_code");
            res.Region = GetDictString(dict, "region");
            res.City = GetDictString(dict, "city");
            res.Isp = GetDictString(dict, "org");
            res.Org = "";
            return res;
        }

        private static GeoIpResult ParseIpWhoIsResponse(string json, string fallbackIp)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> dict = serializer.Deserialize<Dictionary<string, object>>(json);
            if (dict == null) return null;

            object successObj;
            if (dict.TryGetValue("success", out successObj) && successObj is bool && !(bool)successObj)
            {
                string msg = GetDictString(dict, "message");
                throw new Exception("Geo-IP API 回傳失敗：" + msg);
            }

            GeoIpResult res = new GeoIpResult();
            res.Ip = GetDictString(dict, "ip");
            if (string.IsNullOrEmpty(res.Ip)) res.Ip = fallbackIp;
            res.Country = GetDictString(dict, "country");
            res.CountryCode = GetDictString(dict, "country_code");
            res.Region = GetDictString(dict, "region");
            res.City = GetDictString(dict, "city");

            object connObj;
            if (dict.TryGetValue("connection", out connObj) && connObj is Dictionary<string, object>)
            {
                Dictionary<string, object> conn = (Dictionary<string, object>)connObj;
                res.Isp = GetDictString(conn, "isp");
                res.Org = GetDictString(conn, "org");
            }
            return res;
        }

        private static string GetDictString(Dictionary<string, object> dict, string key)
        {
            object val;
            if (dict.TryGetValue(key, out val) && val != null)
            {
                return val.ToString();
            }
            return "";
        }

        private class GeoIpResult
        {
            public string Ip;
            public string Country;
            public string CountryCode;
            public string Region;
            public string City;
            public string Isp;
            public string Org;

            public string LocationText
            {
                get
                {
                    if (!string.IsNullOrEmpty(Region) && !string.IsNullOrEmpty(City) &&
                        !string.Equals(Region, City, StringComparison.OrdinalIgnoreCase))
                    {
                        return Region + " / " + City;
                    }
                    return !string.IsNullOrEmpty(City) ? City : Region;
                }
            }

            public string IspText
            {
                get
                {
                    if (!string.IsNullOrEmpty(Isp) && !string.IsNullOrEmpty(Org) &&
                        !string.Equals(Isp, Org, StringComparison.OrdinalIgnoreCase))
                    {
                        return Isp + " (" + Org + ")";
                    }
                    return !string.IsNullOrEmpty(Isp) ? Isp : Org;
                }
            }
        }

        private async void BtnPing_Click(object sender, EventArgs e)
        {
            string host;
            if (!TryValidateHostInput(out host))
            {
                return;
            }

            int timeoutSeconds = (int)numTimeout.Value;
            int pingTimeoutMs = Math.Min(timeoutSeconds * 1000, 5000);
            const int pingCount = 4;

            SetBusyState(true);
            _cts = new CancellationTokenSource();

            AppendSeparator();
            AppendLog(string.Format("開始 Ping 測試：{0}（共 {1} 次，單次逾時：{2} 秒）", host, pingCount, pingTimeoutMs / 1000));
            lblStatus.Text = string.Format("正在 Ping {0} ...", host);

            try
            {
                IPAddress ip = await ResolveHostToIpAsync(host, timeoutSeconds * 1000, _cts.Token);
                if (!string.Equals(host, ip.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    AppendLog(string.Format("Ping {0} [{1}] (使用 32 位元組的資料)：", host, ip));
                }
                else
                {
                    AppendLog(string.Format("Ping {0} (使用 32 位元組的資料)：", ip));
                }

                byte[] buffer = Encoding.ASCII.GetBytes("SmtpBannerCheckerPingPayload1234");
                PingOptions options = new PingOptions(128, true);

                int sent = 0;
                int received = 0;
                long minRtt = long.MaxValue;
                long maxRtt = 0;
                long totalRtt = 0;

                using (Ping ping = new Ping())
                {
                    for (int i = 1; i <= pingCount; i++)
                    {
                        _cts.Token.ThrowIfCancellationRequested();
                        sent++;
                        lblStatus.Text = string.Format("正在 Ping {0} ({1}/{2})...", ip, i, pingCount);

                        Task<PingReply> pingTask = ping.SendPingAsync(ip, pingTimeoutMs, buffer, options);
                        PingReply reply = await WaitWithTimeoutAndCancel(pingTask, pingTimeoutMs + 1000, _cts.Token, "Ping 要求逾時。");

                        if (reply.Status == IPStatus.Success)
                        {
                            received++;
                            long rtt = reply.RoundtripTime;
                            totalRtt += rtt;
                            if (rtt < minRtt) minRtt = rtt;
                            if (rtt > maxRtt) maxRtt = rtt;

                            string ttlText = reply.Options != null ? reply.Options.Ttl.ToString() : "-";
                            AppendLog(string.Format("  [{0}/{1}] 回覆自 {2}: 位元組={3} 時間={4}ms TTL={5}",
                                i, pingCount, reply.Address, reply.Buffer.Length, rtt, ttlText));
                        }
                        else if (reply.Status == IPStatus.TimedOut)
                        {
                            AppendLog(string.Format("  [{0}/{1}] 要求等候逾時 (TimedOut)。", i, pingCount));
                        }
                        else
                        {
                            AppendLog(string.Format("  [{0}/{1}] Ping 失敗：{2}", i, pingCount, reply.Status));
                        }

                        if (i < pingCount)
                        {
                            await Task.Delay(600, _cts.Token);
                        }
                    }
                }

                int lost = sent - received;
                int lossPercent = sent > 0 ? (lost * 100 / sent) : 0;
                AppendLog(string.Format("Ping 統計資料 ({0})：", ip));
                AppendLog(string.Format("  封包：已傳送 = {0}，已收到 = {1}，已遺失 = {2} ({3}% 遺失)",
                    sent, received, lost, lossPercent));

                if (received > 0)
                {
                    long avgRtt = totalRtt / received;
                    AppendLog(string.Format("  來回時間 (毫秒)：最小值 = {0}ms，最大值 = {1}ms，平均 = {2}ms",
                        minRtt, maxRtt, avgRtt));
                    lblStatus.Text = string.Format("Ping 完成 ({0})：收到 {1}/{2}，平均 {3}ms", ip, received, sent, avgRtt);
                }
                else
                {
                    lblStatus.Text = string.Format("Ping 完成 ({0})：100% 封包遺失", ip);
                }
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "Ping 測試已取消";
            }
            catch (TimeoutException ex)
            {
                AppendLog("[逾時] " + ex.Message);
                lblStatus.Text = "Ping 測試逾時";
            }
            catch (SocketException ex)
            {
                AppendLog(string.Format("[DNS 解析失敗] ({0})：{1}", ex.SocketErrorCode, ex.Message));
                lblStatus.Text = "DNS 解析失敗";
            }
            catch (PingException ex)
            {
                string detail = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                AppendLog("[Ping 錯誤] " + detail);
                lblStatus.Text = "Ping 測試失敗";
            }
            catch (Exception ex)
            {
                AppendLog("[錯誤] " + ex.Message);
                lblStatus.Text = "Ping 測試失敗";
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

        private bool TryValidateHostInput(out string host)
        {
            host = txtHost.Text.Trim();
            if (string.IsNullOrEmpty(host))
            {
                MessageBox.Show("請輸入目標 IP 或主機名稱。", "輸入提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHost.Focus();
                return false;
            }

            if (host.Length > 253 || Uri.CheckHostName(host) == UriHostNameType.Unknown)
            {
                MessageBox.Show("請輸入合法的 IP 位址或網域名稱（不可包含空白或特殊字元）。", "輸入格式錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHost.Focus();
                return false;
            }

            return true;
        }

        private static async Task<string> ReadLineLimitedAsync(StreamReader reader, int maxChars, int timeoutMs, CancellationToken token, string timeoutMessage)
        {
            StringBuilder sb = new StringBuilder();
            char[] ch = new char[1];
            bool anyRead = false;

            while (true)
            {
                Task<int> readTask = reader.ReadAsync(ch, 0, 1);
                int n = await WaitWithTimeoutAndCancel(readTask, timeoutMs, token, timeoutMessage);
                if (n <= 0)
                {
                    return anyRead ? sb.ToString() : null;
                }

                anyRead = true;
                char c = ch[0];
                if (c == '\n')
                {
                    break;
                }
                if (c == '\r')
                {
                    continue;
                }

                if (sb.Length < maxChars)
                {
                    sb.Append(c);
                }
                else
                {
                    sb.Append(" ...[已截斷]");
                    break;
                }
            }

            return sb.ToString();
        }

        private static string SanitizeOutput(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "";
            }

            StringBuilder sb = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '\t')
                {
                    sb.Append(' ');
                    continue;
                }
                if (char.IsControl(c))
                {
                    continue;
                }
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.Format)
                {
                    continue;
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        private void SetBusyState(bool busy)
        {
            txtHost.Enabled = !busy;
            txtPort.Enabled = !busy;
            numTimeout.Enabled = !busy;
            btnQuery.Enabled = !busy;
            btnGeoIp.Enabled = !busy;
            btnPing.Enabled = !busy;
            chkAutoGeoIp.Enabled = !busy;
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
