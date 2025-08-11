@echo off
chcp 65001 >nul
echo === تنظیم تحلیلگر اخبار تلگرام ===
echo.

REM Check if .NET is installed
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ .NET 8.0 SDK نصب نیست!
    echo لطفاً از https://dotnet.microsoft.com/download/dotnet/8.0 دانلود و نصب کنید
    pause
    exit /b 1
)

echo ✅ .NET SDK یافت شد:
dotnet --version

REM Restore packages
echo.
echo 📦 در حال نصب وابستگی‌ها...
dotnet restore

if %errorlevel% neq 0 (
    echo ❌ خطا در نصب وابستگی‌ها
    pause
    exit /b 1
)

echo ✅ وابستگی‌ها با موفقیت نصب شدند

REM Create necessary directories
echo.
echo 📁 ایجاد پوشه‌های مورد نیاز...
if not exist "sessions" mkdir sessions
if not exist "models" mkdir models

REM Check if appsettings.json needs configuration
findstr "YOUR_API_ID" appsettings.json >nul
if %errorlevel% equ 0 (
    echo.
    echo ⚠️  لطفاً فایل appsettings.json را ویرایش کنید:
    echo    - ApiId و ApiHash را از my.telegram.org دریافت کنید
    echo    - شماره تلفن خود را وارد کنید
    echo.
    echo 📝 مثال:
    echo    "ApiId": "12345678"
    echo    "ApiHash": "abcdef1234567890abcdef1234567890"
    echo    "PhoneNumber": "+989123456789"
    echo.
)

REM Build the project
echo.
echo 🔨 در حال ساخت پروژه...
dotnet build

if %errorlevel% neq 0 (
    echo ❌ خطا در ساخت پروژه
    pause
    exit /b 1
)

echo ✅ پروژه با موفقیت ساخته شد

echo.
echo 🎉 تنظیمات کامل شد!
echo.
echo برای اجرای برنامه:
echo    dotnet run
echo.
echo برای مشاهده مستندات:
echo    type README.md
echo.
echo ⚠️  یادآوری: قبل از اجرا، فایل appsettings.json را ویرایش کنید
echo.
pause