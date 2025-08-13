# تحلیلگر اخبار تلگرام 🚀

[![Deploy to Railway](https://railway.app/button.svg)](https://railway.app/template/YOUR_TEMPLATE_ID)
[![Deploy to Render](https://render.com/images/deploy-to-render-button.svg)](https://render.com/deploy?repo=YOUR_GITHUB_REPO)
[![Open in Gitpod](https://gitpod.io/button/open-in-gitpod.svg)](https://gitpod.io/#YOUR_GITHUB_REPO_URL)
[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/YOUR_USERNAME/YOUR_REPO_NAME)

![GitHub](https://img.shields.io/github/license/YOUR_USERNAME/YOUR_REPO_NAME)
![GitHub last commit](https://img.shields.io/github/last-commit/YOUR_USERNAME/YOUR_REPO_NAME)
![GitHub issues](https://img.shields.io/github/issues/YOUR_USERNAME/YOUR_REPO_NAME)
![GitHub stars](https://img.shields.io/github/stars/YOUR_USERNAME/YOUR_REPO_NAME)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED)

یک نرم‌افزار پیشرفته برای تحلیل اخبار تلگرام با استفاده از هوش مصنوعی قدرتمند

## 🌟 تست سریع بدون نصب محلی

### 🚀 GitHub Codespaces (پیشنهاد اول - رایگان)

**راحت‌ترین روش:** مستقیماً در مرورگر اجرا کنید!

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/YOUR_USERNAME/YOUR_REPO_NAME)

1. روی دکمه بالا کلیک کنید
2. صبر کنید تا محیط آماده شود (۲-۳ دقیقه)
3. فایل `appsettings.json` را ویرایش کنید:
   ```bash
   code appsettings.json
   ```
4. API کلیدهای تلگرام را وارد کنید
5. در ترمینال اجرا کنید:
   ```bash
   dotnet run
   ```

**✅ مزایا:**
- رایگان (۶۰ ساعت در ماه)
- VS Code کامل در مرورگر
- .NET و Ollama از قبل نصب
- اشتراک‌گذاری آسان

### 🌍 Gitpod (گزینه دوم - رایگان)

[![Open in Gitpod](https://gitpod.io/button/open-in-gitpod.svg)](https://gitpod.io/#YOUR_GITHUB_REPO_URL)

1. روی دکمه بالا کلیک کنید
2. با GitHub وارد شوید
3. صبر کنید تا workspace آماده شود
4. فایل `appsettings.json` را ویرایش کنید
5. اجرا کنید: `dotnet run`

**✅ مزایا:**
- رایگان (۵۰ ساعت در ماه)
- راه‌اندازی خودکار
- محیط کامل Linux

### ☁️ Deploy دائمی در Cloud

#### Railway (یک کلیک Deploy)

[![Deploy on Railway](https://railway.app/button.svg)](https://railway.app/template/YOUR_TEMPLATE_ID)

#### Render (رایگان)

[![Deploy to Render](https://render.com/images/deploy-to-render-button.svg)](https://render.com/deploy?repo=YOUR_GITHUB_REPO)

#### Heroku

[![Deploy to Heroku](https://www.herokucdn.com/deploy/button.svg)](https://heroku.com/deploy?template=YOUR_GITHUB_REPO)

### 🔧 Deploy دستی در Render

1. به [Render.com](https://render.com) بروید
2. **New** → **Web Service**
3. GitHub repo را connect کنید
4. تنظیمات:
   - **Build Command:** `dotnet publish -c Release -o out`
   - **Start Command:** `dotnet out/TelegramNewsAnalyzer.dll`
   - **Environment:** Production
5. Environment Variables اضافه کنید:
   ```
   TELEGRAM__APIID=YOUR_API_ID
   TELEGRAM__APIHASH=YOUR_API_HASH
   ASPNETCORE_ENVIRONMENT=Production
   ```

### 📱 Deploy در Heroku

```bash
# نصب Heroku CLI
npm install -g heroku

# Clone repo
git clone YOUR_REPO_URL
cd telegram-news-analyzer

# ورود به Heroku
heroku login

# ایجاد اپ
heroku create your-app-name

# تنظیم buildpack
heroku buildpacks:set https://github.com/jincod/dotnetcore-buildpack

# تنظیم متغیرها
heroku config:set TELEGRAM__APIID=your_api_id
heroku config:set TELEGRAM__APIHASH=your_api_hash
heroku config:set ASPNETCORE_ENVIRONMENT=Production

# Deploy
git push heroku main
```

## ✨ ویژگی‌های جدید

### 🎨 طراحی مدرن و زیبا
- **رابط کاربری Glassmorphism:** طراحی مدرن با افکت‌های شیشه‌ای و پس‌زمینه‌های زیبا
- **انیمیشن‌های روان:** انیمیشن‌های AOS برای تجربه کاربری بهتر
- **طراحی واکنش‌گرا:** سازگار با تمام اندازه‌های صفحه
- **فونت‌های فارسی:** استفاده از فونت‌های بهینه شده برای زبان فارسی

### 🤖 هوش مصنوعی پیشرفته
- **پشتیبانی از OpenAI:** امکان استفاده از مدل‌های GPT-4o-mini
- **پشتیبانی از Ollama:** استفاده از مدل‌های محلی قدرتمند
- **تحلیل هوشمند:** خلاصه‌سازی، طبقه‌بندی موضوعی و تحلیل احساسات
- **چت تعاملی:** پاسخگویی دقیق به سوالات بر اساس پیام‌های تحلیل شده

### 📊 ویژگی‌های تحلیلی
- **تحلیل موضوعی:** طبقه‌بندی خودکار پیام‌ها در ۱۰ دسته مختلف
- **تحلیل احساسات:** تشخیص احساسات مثبت، منفی و خنثی
- **خلاصه‌سازی:** خلاصه‌سازی هوشمند متن‌های طولانی
- **آمار پیشرفته:** نمایش آمار و نمودارهای تحلیلی

## 🛠️ پیش‌نیازها

- .NET 8.0 SDK (فقط برای نصب محلی)
- حساب کاربری در [my.telegram.org](https://my.telegram.org)
- (اختیاری) OpenAI API Key برای استفاده از مدل‌های GPT
- (اختیاری) Ollama برای مدل‌های محلی

## 🚀 نصب محلی

### 1. دریافت API Credentials

1. به [my.telegram.org](https://my.telegram.org) بروید
2. وارد حساب کاربری خود شوید
3. یک اپلیکیشن جدید ایجاد کنید
4. `api_id` و `api_hash` را کپی کنید

### 2. تنظیم فایل پیکربندی

فایل `appsettings.json` را ویرایش کنید:

```json
{
  "Telegram": {
    "ApiId": "YOUR_API_ID",
    "ApiHash": "YOUR_API_HASH",
    "PhoneNumber": "",
    "SessionPath": "sessions"
  },
  "OpenAI": {
    "ApiKey": "YOUR_OPENAI_API_KEY",
    "Model": "gpt-4o-mini",
    "MaxTokens": 1000,
    "Temperature": 0.7
  },
  "Ollama": {
    "Url": "http://localhost:11434",
    "Model": "llama3.2:latest",
    "MaxTokens": 1000,
    "Temperature": 0.7
  }
}
```

### 3. نصب وابستگی‌ها

```bash
dotnet restore
```

### 4. (اختیاری) نصب Ollama

برای استفاده از مدل‌های محلی:

```bash
# نصب Ollama
curl -fsSL https://ollama.ai/install.sh | sh

# دانلود مدل فارسی
ollama pull llama3.2:latest
```

### 5. اجرای برنامه

```bash
dotnet run
```

## 📖 نحوه استفاده

### 🔐 ورود به سیستم

1. شماره تلفن خود را با کد کشور وارد کنید (مثال: `+989123456789`)
2. کد تایید ارسال شده را وارد کنید
3. صبر کنید تا لیست کانال‌ها بارگذاری شود

### 📺 انتخاب کانال‌ها

1. از لیست کانال‌های موجود، کانال‌های مورد نظر را انتخاب کنید
2. تعداد پیام‌های مورد نظر (۱ تا ۱۰۰) را تعیین کنید
3. زمینه مورد نظر را وارد کنید (مثال: "اخبار اقتصادی")
4. روی "دریافت و تحلیل پیام‌ها" کلیک کنید

### 💬 چت با هوش مصنوعی

1. پس از تحلیل پیام‌ها، بخش چت فعال می‌شود
2. سوالات خود را درباره پیام‌های تحلیل شده بپرسید
3. هوش مصنوعی بر اساس داده‌های تحلیل شده پاسخ می‌دهد

## 🏗️ ساختار پروژه

```
TelegramNewsAnalyzer/
├── Controllers/          # کنترلرهای MVC
│   ├── HomeController.cs
│   └── ChatController.cs
├── Models/              # مدل‌های داده
│   ├── Channel.cs
│   ├── Message.cs
│   ├── User.cs
│   ├── LoginViewModel.cs
│   └── ChatViewModel.cs
├── Services/            # سرویس‌های کسب و کار
│   ├── TelegramService.cs
│   ├── AIAnalysisService.cs
│   └── Interfaces/
├── Views/               # ویوهای Razor
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Chat.cshtml
│   └── Shared/
├── Hubs/                # SignalR Hubs
├── wwwroot/             # فایل‌های استاتیک
│   ├── css/
│   ├── js/
│   └── lib/
├── .devcontainer/       # GitHub Codespaces config
├── .gitpod.yml          # Gitpod config
├── railway.json         # Railway deployment
├── Dockerfile           # Docker config
└── Program.cs           # نقطه شروع برنامه
```

## 🔧 تکنولوژی‌های استفاده شده

### Backend
- **ASP.NET Core 8.0** - فریم‌ورک اصلی
- **WTelegramClient** - کتابخانه تلگرام
- **OpenAI SDK** - اتصال به مدل‌های GPT
- **SignalR** - ارتباطات real-time
- **Entity Framework** - ORM

### Frontend
- **Bootstrap 5** - فریم‌ورک CSS
- **Font Awesome** - آیکون‌ها
- **AOS** - انیمیشن‌ها
- **jQuery** - JavaScript framework

### AI & ML
- **OpenAI GPT-4o-mini** - مدل زبانی پیشرفته
- **Ollama** - پلتفرم مدل‌های محلی
- **ML.NET** - یادگیری ماشین محلی

### Cloud & DevOps
- **GitHub Codespaces** - محیط توسعه ابری
- **Gitpod** - محیط توسعه آنلاین
- **Railway** - پلتفرم deployment
- **Docker** - کانتینرسازی

## ⚙️ تنظیمات پیشرفته

### تنظیم OpenAI

```json
{
  "OpenAI": {
    "ApiKey": "sk-...",
    "Model": "gpt-4o-mini",
    "MaxTokens": 1500,
    "Temperature": 0.7
  }
}
```

### تنظیم Ollama

```json
{
  "Ollama": {
    "Url": "http://localhost:11434",
    "Model": "llama3.2:latest",
    "MaxTokens": 1000,
    "Temperature": 0.7
  }
}
```

### مدل‌های پیشنهادی Ollama

- `llama3.2:latest` - مدل عمومی قدرتمند
- `qwen2.5:latest` - مدل بهینه شده برای زبان‌های آسیایی
- `gemma2:latest` - مدل کوچک و سریع

## 🔍 عیب‌یابی

### خطای "Invalid API credentials"
- مطمئن شوید که `api_id` و `api_hash` صحیح هستند
- حساب کاربری شما در my.telegram.org فعال باشد

### خطای "Phone number not registered"
- شماره تلفن باید در تلگرام ثبت شده باشد
- کد کشور (+98 برای ایران) را فراموش نکنید

### کانال‌ها نمایش داده نمی‌شوند
- اطمینان حاصل کنید که عضو کانال‌هایی هستید
- روی دکمه بروزرسانی کلیک کنید
- لاگ‌های برنامه را بررسی کنید

### هوش مصنوعی پاسخ نمی‌دهد
- API Key های OpenAI را بررسی کنید
- وضعیت Ollama را چک کنید (`ollama serve`)
- اتصال اینترنت را بررسی کنید

## 🚀 بهبودهای عملکرد

- **Cache کردن:** نتایج تحلیل cache می‌شوند
- **پردازش Batch:** پیام‌ها به صورت دسته‌ای پردازش می‌شوند
- **Async Operations:** تمام عملیات به صورت ناهمزمان انجام می‌شوند
- **Connection Pooling:** مدیریت بهینه اتصالات

## 🔐 امنیت

- **Session Management:** مدیریت امن جلسات کاربری
- **Data Encryption:** رمزنگاری داده‌های حساس
- **Rate Limiting:** محدودیت درخواست‌ها
- **Input Validation:** اعتبارسنجی ورودی‌ها

## 🌟 ویژگی‌های آتی

- [ ] پشتیبانی از تصاویر و فایل‌ها
- [ ] صادر کردن گزارش‌های PDF
- [ ] هشدارهای خودکار
- [ ] پنل مدیریت پیشرفته
- [ ] API های RESTful
- [ ] پشتیبانی از چند زبان

## 🤝 مشارکت

برای مشارکت در پروژه:

1. پروژه را fork کنید
2. یک branch جدید ایجاد کنید (`git checkout -b feature/AmazingFeature`)
3. تغییرات خود را commit کنید (`git commit -m 'Add some AmazingFeature'`)
4. برانچ را push کنید (`git push origin feature/AmazingFeature`)
5. Pull Request ایجاد کنید

## 📝 مجوز

این پروژه تحت مجوز MIT منتشر شده است. فایل [LICENSE](LICENSE) را برای جزئیات بیشتر مطالعه کنید.

## 📞 پشتیبانی

برای گزارش مشکلات یا درخواست ویژگی‌های جدید:

- GitHub Issues را استفاده کنید
- ایمیل: support@example.com
- تلگرام: @YourChannel

## 🙏 تشکر

از تمام کسانی که در توسعه این پروژه مشارکت داشته‌اند تشکر می‌کنیم.

## 📊 آمار پروژه

- **خطوط کد:** 5000+
- **فایل‌ها:** 35+
- **زبان اصلی:** C# / .NET 8
- **پشتیبانی از زبان:** فارسی، انگلیسی

---

**ساخته شده با ❤️ برای جامعه ایرانی**