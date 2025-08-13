#!/bin/bash

echo "🚀 راه‌اندازی محیط توسعه تحلیلگر اخبار تلگرام..."
echo "🚀 Setting up Telegram News Analyzer development environment..."

# Update package lists
sudo apt-get update

# Install additional tools
sudo apt-get install -y curl wget git

# Install Ollama for local AI
echo "📥 نصب Ollama..."
curl -fsSL https://ollama.ai/install.sh | sh

# Start Ollama service in background
echo "🔄 شروع سرویس Ollama..."
ollama serve &
sleep 5

# Pull a lightweight model for testing
echo "📦 دانلود مدل کوچک برای تست..."
ollama pull llama3.2:1b

# Restore .NET packages
echo "📦 بازیابی پکیج‌های .NET..."
dotnet restore

# Create necessary directories
echo "📁 ایجاد پوشه‌های مورد نیاز..."
mkdir -p sessions logs

# Build the project
echo "🔨 ساخت پروژه..."
dotnet build

echo "✅ راه‌اندازی کامل شد!"
echo "✅ Setup completed!"
echo ""
echo "🚀 برای اجرا: dotnet run"
echo "🚀 To run: dotnet run"
echo ""
echo "📝 یادآوری: فایل appsettings.json را ویرایش کنید"
echo "📝 Remember: Edit appsettings.json file"