# SmtpBannerChecker — Windows SMTP Banner / Geo-IP / Ping 查詢工具

![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D7)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.x%20(Built--in)-5C2D91)
![Language](https://img.shields.io/badge/Language-C%23%20WinForms-107C41)

**SmtpBannerChecker** 是一款專為 Windows 10 / 11 設計的輕量級桌面診斷工具，結合 **SMTP Banner 查詢（Telnet Port 25）**、**Geo-IP 國家查詢** 與 **ICMP Ping 測試** 三大常用網管功能。

無需開啟 Windows 選用的「Telnet 用戶端」功能，也無需額外安裝 .NET Runtime，下載單一執行檔即可直接使用。

---

## 目錄

- [系統需求](#系統需求)
- [下載與啟動](#下載與啟動)
- [介面與操作說明](#介面與操作說明)
- [功能使用範例](#功能使用範例)
  - [1. 查詢 SMTP Banner](#1-查詢-smtp-banner)
  - [2. 查詢 Geo-IP 國家](#2-查詢-geo-ip-國家)
  - [3. Ping 測試](#3-ping-測試)
- [常見問題 (FAQ)](#常見問題-faq)
- [安全性設計](#安全性設計)
- [自行修改與重新編譯](#自行修改與重新編譯)
- [專案檔案結構](#專案檔案結構)

---

## 系統需求

- **作業系統**：Windows 10 / Windows 11（64 位元或 32 位元）
- **執行環境**：Windows 內建 .NET Framework 4.x（免額外安裝）
- **網路權限**：
  - SMTP Banner 查詢：需可對外連線至目標主機的 Port 25（或指定 Port）
  - Geo-IP 查詢：需可透過 HTTPS 連線至 `ipwho.is` 或 `ipapi.co`
  - Ping 測試：需允許 ICMP Echo 封包進出

---

## 下載與啟動

1. 前往本專案頁面點選 **`SmtpBannerChecker.exe`**，再點右側的 **Download raw file** 下載執行檔。
2. 直接雙擊 `SmtpBannerChecker.exe` 即可開啟程式。

> **提示**：由於本工具為開源免費程式、未購買商業程式碼數位簽章，Windows SmartScreen 初次執行時可能會顯示「Windows 已保護您的電腦」。您可點擊 **「其他資訊」→「仍要執行」**，或下載原始碼後直接執行 `build.bat` 於本機自行編譯。

---

## 介面與操作說明

| 介面項目 | 預設值 | 說明 |
| --- | --- | --- |
| **目標 IP / 主機名稱** | 空白 | 輸入要查詢的 IPv4、IPv6 或網域名稱（例如 `8.8.8.8`、`smtp.example.com`），支援按 `Enter` 直接送出 SMTP Banner 查詢。 |
| **Port** | `25` | SMTP 連線埠號，範圍 `1 ~ 65535`（亦可改為 `587`、`465` 等埠號測試 TCP 連線）。 |
| **逾時（秒）** | `10` | 連線與讀取的逾時上限（`1 ~ 60` 秒），避免防火牆阻擋時程式無限等待。 |
| **查詢 SMTP Banner**（藍） | — | 以 TCP 連線至目標主機與 Port，讀取伺服器回傳的 `220` SMTP Banner（支援多行），讀取完成後主動送出 `QUIT` 正常斷線。 |
| **查詢 Geo-IP 國家**（綠） | — | 透過 HTTPS 查詢目標 IP（或 Domain 解析後的 IP）之所屬國家、國碼、地區／城市與 ISP／組織資訊。 |
| **Ping 測試**（紫） | — | 對目標 IP 或 Domain 連續發送 4 次 ICMP Ping，即時顯示每次回應時間（ms）、TTL 與統計結果。 |
| **取消** | 查詢時啟用 | 立即中斷正在進行的連線、Geo-IP 或 Ping 作業。 |
| **清除顯示** | — | 清空下方終端機風格的查詢紀錄框。 |

> **說明**：「查詢 SMTP Banner」、「查詢 Geo-IP 國家」與「Ping 測試」三項功能彼此完全獨立，點擊「查詢 SMTP Banner」時不會對外發送 Geo-IP 查詢請求。

---

## 功能使用範例

### 1. 查詢 SMTP Banner

1. 在「目標 IP / 主機名稱」輸入郵件伺服器網域或 IP（例如 `mail.example.com`）。
2. 確認 Port 為 `25`（或自行調整）。
3. 點擊 **「查詢 SMTP Banner」**（或直接按 `Enter`）。

**輸出範例：**
```text
[14:26:10] 開始連線：telnet mail.example.com 25 (逾時設定：10 秒)
[14:26:10] 正在建立 TCP 連線...
[14:26:11] TCP 連線成功 (203.0.113.10:25)，等待伺服器回應 SMTP Banner...
[14:26:11] << 220 mail.example.com Microsoft ESMTP MAIL Service ready at Thu, 3 Dec 2026 14:26:11 +0800
[14:26:11] 成功取得 SMTP Banner！正在送出 QUIT 結束連線...
[14:26:11] >> QUIT
[14:26:11] << 221 2.0.0 Service closing transmission channel
[14:26:11] 連線已關閉，查詢完成。
```

### 2. 查詢 Geo-IP 國家

1. 在「目標 IP / 主機名稱」輸入任意公開 IP 或網域名稱（例如 `8.8.8.8`）。
2. 點擊 **「查詢 Geo-IP 國家」**。

**輸出範例：**
```text
[11:18:10] 開始查詢 Geo-IP 國家：8.8.8.8
[11:18:11]   IP 位址   ：8.8.8.8
[11:18:11]   所屬國家  ：United States (US)
[11:18:11]   地區/城市 ：Virginia / Ashburn
[11:18:11]   ISP / 組織：Google LLC
[11:18:11] Geo-IP 查詢完成。
```

> 若目標屬於區網／保留網段（如 `192.168.x.x`、`10.x.x.x`、`127.0.0.1`、`fe80::` 等），程式會直接於本機判斷並提示，不會將內部 IP 傳送至外部 API。

### 3. Ping 測試

1. 在「目標 IP / 主機名稱」輸入 IP 或網域名稱（例如 `8.8.8.8` 或 `google.com`）。
2. 點擊 **「Ping 測試」**。

**輸出範例：**
```text
[11:25:01] 開始 Ping 測試：8.8.8.8（共 4 次，單次逾時：5 秒）
[11:25:01] Ping 8.8.8.8 (使用 32 位元組的資料)：
[11:25:01]   [1/4] 回覆自 8.8.8.8: 位元組=32 時間=12ms TTL=117
[11:25:02]   [2/4] 回覆自 8.8.8.8: 位元組=32 時間=11ms TTL=117
[11:25:03]   [3/4] 回覆自 8.8.8.8: 位元組=32 時間=13ms TTL=117
[11:25:03]   [4/4] 回覆自 8.8.8.8: 位元組=32 時間=12ms TTL=117
[11:25:03] Ping 統計資料 (8.8.8.8)：
[11:25:03]   封包：已傳送 = 4，已收到 = 4，已遺失 = 0 (0% 遺失)
[11:25:03]   來回時間 (毫秒)：最小值 = 11ms，最大值 = 13ms，平均 = 12ms
```

---

## 常見問題 (FAQ)

**Q1：查詢 Port 25 一直顯示「連線逾時」怎麼辦？**
- 許多家用寬頻 ISP 或企業防火牆會基於防垃圾郵件政策，預設封鎖對外連線的 TCP Port 25。建議先使用「Ping 測試」確認主機可達，或確認所在網路環境是否允許連出 Port 25。

**Q2：為什麼防毒軟體或 Windows Defender 曾跳出警告？**
- 因為單一執行檔未經付費數位簽章，且同時包含 TCP、HTTPS、ICMP 網路功能，容易觸發防毒軟體啟發式掃描。本專案原始碼完全公開，您可以直接檢視 `MainForm.cs` 並使用內附的 `build.bat` 在自己電腦重新編譯。

**Q3：Geo-IP 查詢需要申請 API Key 嗎？**
- 不需要。程式預設使用免費的 HTTPS 服務 `https://ipwho.is/`，若遇限流或暫時無法連線會自動切換至備援 `https://ipapi.co/`。

---

## 安全性設計

- **無外部 Shell 呼叫**：全程使用 .NET 原生 `TcpClient`、`Ping`、`HttpWebRequest`，杜絕命令注入風險。
- **全程 HTTPS 查詢與禁止重導向**：Geo-IP 查詢強制僅允許 TLS 1.2 / 1.3（停用舊版 SSL / TLS 1.0 / 1.1），並停用 `AllowAutoRedirect`。
- **防拒絕服務（DoS / OOM / Slowloris）保護**：SMTP Banner 限制最多 32 行／單行 1,024 字元／總計 8 KB；Geo-IP 回應限制上限 64 KB；所有讀取皆採固定總逾時截止時間，防止慢速滴流拖延連線。
- **遠端輸出淨化**：自動過濾控制字元與 Unicode 雙向隱藏字元（防止 Log Forging 與顯示欺騙）。
- **輸入格式白名單驗證**：主機輸入限制最長 253 字元並透過 `Uri.CheckHostName` 驗證合法性。
- **完整內網保護**：自動攔截 IPv4（RFC 1918、CGNAT、Link-Local、Multicast 等）與 IPv6（Loopback、Link-Local、Unique Local 等）內部 IP，不對外傳送。

---

## 自行修改與重新編譯

### 方法一：使用 Windows 內建編譯器（免安裝 Visual Studio）
1. 下載或 `git clone` 本專案。
2. 修改 `MainForm.cs`（或以自訂圖示覆蓋 `app.ico`）。
3. 雙擊執行 **`build.bat`**，即可自動透過 Windows 內建的 `.NET Framework csc.exe` 重新編譯產生 `SmtpBannerChecker.exe`。

### 方法二：使用 Visual Studio
直接以 Visual Studio 開啟 `SmtpBannerChecker.csproj` 即可進行編輯、除錯與建置。

---

## 專案檔案結構

```text
SmtpBannerChecker/
├── Program.cs                 # 應用程式進入點
├── MainForm.cs                # WinForms UI 與 SMTP Banner / Geo-IP / Ping 核心邏輯
├── app.ico                    # 多解析度應用程式圖示 (16/32/48/256 px)
├── SmtpBannerChecker.csproj   # Visual Studio 專案檔
├── build.bat                  # 一鍵重新編譯腳本
├── SmtpBannerChecker.exe      # 已編譯完成的 Windows 執行檔
├── README.md                  # 專案使用說明文件
└── .gitignore                 # Git 忽略規則
```

---

*by ㄚ龍ㄟ唉製作*
