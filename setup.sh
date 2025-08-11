#!/bin/bash

echo "=== تنظیم تحلیلگر اخبار تلگرام ==="
echo ""

# Check if .NET is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET 8.0 SDK نصب نیست!"
    echo "لطفاً از https://dotnet.microsoft.com/download/dotnet/8.0 دانلود و نصب کنید"
    exit 1
fi

echo "✅ .NET SDK یافت شد: $(dotnet --version)"

# Restore packages
echo ""
echo "📦 در حال نصب وابستگی‌ها..."
dotnet restore

if [ $? -eq 0 ]; then
    echo "✅ وابستگی‌ها با موفقیت نصب شدند"
else
    echo "❌ خطا در نصب وابستگی‌ها"
    exit 1
fi

# Create necessary directories
echo ""
echo "📁 ایجاد پوشه‌های مورد نیاز..."
mkdir -p sessions
mkdir -p models

# Check if appsettings.json needs configuration
if grep -q "YOUR_API_ID" appsettings.json; then
    echo ""
    echo "⚠️  لطفاً فایل appsettings.json را ویرایش کنید:"
    echo "   - ApiId و ApiHash را از my.telegram.org دریافت کنید"
    echo "   - شماره تلفن خود را وارد کنید"
    echo ""
    echo "📝 مثال:"
    echo "   \"ApiId\": \"12345678\""
    echo "   \"ApiHash\": \"abcdef1234567890abcdef1234567890\""
    echo "   \"PhoneNumber\": \"+989123456789\""
    echo ""
fi

# Build the project
echo ""
echo "🔨 در حال ساخت پروژه..."
dotnet build

if [ $? -eq 0 ]; then
    echo "✅ پروژه با موفقیت ساخته شد"
else
    echo "❌ خطا در ساخت پروژه"
    exit 1
fi

echo ""
echo "🎉 تنظیمات کامل شد!"
echo ""
echo "برای اجرای برنامه:"
echo "   dotnet run"
echo ""
echo "برای مشاهده مستندات:"
echo "   cat README.md"
echo ""
echo "⚠️  یادآوری: قبل از اجرا، فایل appsettings.json را ویرایش کنید"