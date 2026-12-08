@echo off
chcp 65001 >nul
set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist %CSC% (
    echo 找不到 .NET Framework 編譯器：%CSC%
    pause
    exit /b 1
)

echo 正在編譯 SmtpBannerChecker.exe ...
%CSC% /nologo /target:winexe /codepage:65001 /utf8output /win32icon:app.ico /out:SmtpBannerChecker.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll Program.cs MainForm.cs

if %errorlevel% equ 0 (
    echo 編譯成功！已產生 SmtpBannerChecker.exe
) else (
    echo 編譯失敗，請檢查錯誤訊息。
)
pause
