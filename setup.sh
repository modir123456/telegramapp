#!/bin/bash

# تحلیلگر اخبار تلگرام - اسکریپت نصب خودکار
# Telegram News Analyzer - Automatic Setup Script

echo "🚀 شروع نصب تحلیلگر اخبار تلگرام..."
echo "🚀 Starting Telegram News Analyzer setup..."

# بررسی وجود .NET 8
echo "📋 بررسی پیش‌نیازها..."
echo "📋 Checking prerequisites..."

if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET 8 SDK یافت نشد. لطفاً آن را نصب کنید."
    echo "❌ .NET 8 SDK not found. Please install it first."
    echo "🔗 https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
fi

# بررسی ورژن .NET
DOTNET_VERSION=$(dotnet --version)
echo "✅ .NET SDK یافت شد: $DOTNET_VERSION"
echo "✅ .NET SDK found: $DOTNET_VERSION"

# ایجاد پوشه sessions
echo "📁 ایجاد پوشه‌های لازم..."
echo "📁 Creating necessary directories..."
mkdir -p sessions
mkdir -p logs
mkdir -p models

# نصب وابستگی‌ها
echo "📦 نصب وابستگی‌ها..."
echo "📦 Installing dependencies..."
dotnet restore

if [ $? -ne 0 ]; then
    echo "❌ خطا در نصب وابستگی‌ها"
    echo "❌ Error installing dependencies"
    exit 1
fi

# تنظیم فایل پیکربندی
echo "⚙️ تنظیم فایل پیکربندی..."
echo "⚙️ Setting up configuration..."

if [ ! -f "appsettings.json" ]; then
    echo "❌ فایل appsettings.json یافت نشد"
    echo "❌ appsettings.json not found"
    exit 1
fi

# بررسی و پیشنهاد نصب Ollama
echo ""
echo "🤖 تنظیم سرویس‌های هوش مصنوعی..."
echo "🤖 Setting up AI services..."

if ! command -v ollama &> /dev/null; then
    echo "⚠️ Ollama یافت نشد. آیا می‌خواهید آن را نصب کنید؟ (y/n)"
    echo "⚠️ Ollama not found. Would you like to install it? (y/n)"
    read -r install_ollama
    
    if [ "$install_ollama" = "y" ] || [ "$install_ollama" = "Y" ]; then
        echo "📥 دانلود و نصب Ollama..."
        echo "📥 Downloading and installing Ollama..."
        
        if command -v curl &> /dev/null; then
            curl -fsSL https://ollama.ai/install.sh | sh
        else
            echo "❌ curl یافت نشد. لطفاً Ollama را به صورت دستی نصب کنید."
            echo "❌ curl not found. Please install Ollama manually."
        fi
        
        # شروع سرویس Ollama
        echo "🔄 شروع سرویس Ollama..."
        echo "🔄 Starting Ollama service..."
        ollama serve &
        sleep 5
        
        # دانلود مدل پیشنهادی
        echo "📥 دانلود مدل llama3.2..."
        echo "📥 Downloading llama3.2 model..."
        ollama pull llama3.2:latest
        
        if [ $? -eq 0 ]; then
            echo "✅ مدل با موفقیت دانلود شد"
            echo "✅ Model downloaded successfully"
        else
            echo "⚠️ خطا در دانلود مدل - می‌توانید بعداً آن را دانلود کنید"
            echo "⚠️ Error downloading model - you can download it later"
        fi
    fi
else
    echo "✅ Ollama یافت شد"
    echo "✅ Ollama found"
    
    # بررسی وجود مدل
    if ollama list | grep -q "llama3.2"; then
        echo "✅ مدل llama3.2 موجود است"
        echo "✅ llama3.2 model is available"
    else
        echo "📥 دانلود مدل llama3.2..."
        echo "📥 Downloading llama3.2 model..."
        ollama pull llama3.2:latest
    fi
fi

# راهنمای تنظیم API Keys
echo ""
echo "🔑 راهنمای تنظیم کلیدهای API:"
echo "🔑 API Keys setup guide:"
echo ""
echo "1. تلگرام API:"
echo "   - به https://my.telegram.org بروید"
echo "   - API ID و API Hash را دریافت کنید"
echo "   - آنها را در appsettings.json وارد کنید"
echo ""
echo "2. OpenAI API (اختیاری):"
echo "   - به https://platform.openai.com بروید"
echo "   - API Key ایجاد کنید"
echo "   - آن را در appsettings.json وارد کنید"
echo ""

# Build پروژه
echo "🔨 Build پروژه..."
echo "🔨 Building project..."
dotnet build

if [ $? -ne 0 ]; then
    echo "❌ خطا در build پروژه"
    echo "❌ Error building project"
    exit 1
fi

echo ""
echo "✅ نصب با موفقیت تکمیل شد!"
echo "✅ Setup completed successfully!"
echo ""
echo "🚀 برای اجرا:"
echo "🚀 To run:"
echo "   dotnet run"
echo ""
echo "🌐 برای دسترسی:"
echo "🌐 To access:"
echo "   https://localhost:5001"
echo "   http://localhost:5000"
echo ""
echo "📖 برای راهنما:"
echo "📖 For help:"
echo "   cat README.md"
echo ""

# نمایش وضعیت سرویس‌ها
echo "📊 وضعیت سرویس‌ها:"
echo "📊 Services status:"

if command -v ollama &> /dev/null; then
    echo "✅ Ollama: نصب شده (Installed)"
    if pgrep -f "ollama serve" > /dev/null; then
        echo "✅ Ollama Service: در حال اجرا (Running)"
    else
        echo "⚠️ Ollama Service: متوقف (Stopped) - ollama serve را اجرا کنید"
    fi
else
    echo "❌ Ollama: نصب نشده (Not installed)"
fi

echo "✅ .NET: نصب شده (Installed)"
echo ""
echo "🎉 آماده استفاده!"
echo "🎉 Ready to use!"