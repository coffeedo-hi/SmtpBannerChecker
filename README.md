# SmtpBannerChecker

適用於 Windows 10 的 C# WinForms 桌面工具，用來查詢指定 IP 或主機名稱的 SMTP Banner（預設 Port 25，類似 `telnet <host> 25`）。

無需開啟 Windows 內建的 Telnet 用戶端功能，也無需額外安裝 .NET Runtime，直接執行即可使用。

## 功能特色

- **自由輸入目標主機與 Port**：支援輸入 IP 或網域名稱（Port 預設 `25`，亦可自行修改）
- **Geo-IP 國家查詢**：全程採用 HTTPS（`ipwho.is` / `ipapi.co` 備援）查詢所屬國家、地區／城市與 ISP，支援完整 IPv4／IPv6 區網與保留網段判斷，並可自由選擇是否在查 Banner 時自動附帶查詢
- **Ping 測試**：支援對 IP 或 Domain 執行 ICMP Ping 測試（預設 4 次），即時顯示每次回覆時間（ms）、TTL 與封包遺失率／平均延遲統計
- **安全防護**：內建主機輸入白名單驗證、SMTP／HTTP 回應長度上限防護（防 DoS）與遠端控制字元過濾（防 Log Forging）
- **自訂連線逾時**：可調整逾時秒數（預設 10 秒），避免防火牆阻擋時程式無回應
- **非同步查詢與取消**：查詢過程視窗不卡頓，可隨時點擊取消
- **終端機風格狀態顯示**：即時記錄 TCP 連線狀態、單行或多行 `220` SMTP Banner 回應，並主動送出 `QUIT` 正常斷線
- **獨立單檔執行**：圖示已內嵌於執行檔中，直接複製 `SmtpBannerChecker.exe` 即可使用

## 使用方式

### 直接執行
下載並雙擊 `SmtpBannerChecker.exe` 即可啟動。

### 自行重新編譯
本專案使用 Windows 10 內建的 .NET Framework 編譯器（`csc.exe`），無需安裝 Visual Studio：
1. 修改 `MainForm.cs` 或替換 `app.ico`
2. 雙擊執行 `build.bat` 即可重新產生 `SmtpBannerChecker.exe`

亦可使用 Visual Studio 開啟 `SmtpBannerChecker.csproj` 進行開發與編譯。

## 專案檔案說明

- `Program.cs`：程式進入點
- `MainForm.cs`：WinForms UI 與非同步 SMTP Banner 查詢邏輯
- `app.ico`：多解析度應用程式圖示
- `SmtpBannerChecker.csproj`：Visual Studio 專案檔
- `build.bat`：一鍵編譯腳本
- `SmtpBannerChecker.exe`：已編譯完成的可執行檔

---
*by ㄚ龍ㄟ唉製作*
