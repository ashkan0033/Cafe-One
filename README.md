<div align="center" dir="rtl">

# کافه وان | Cafe One

**صندوق فروش و مدیریت کافه برای ویندوز**

ثبت سفارش سالن و بیرون‌بر، چاپ فیش و مدیریت انبار و شیفت در یک محیط فارسی با تقویم شمسی.

<p>
  <a href="https://github.com/ashkan0033/Cafe-One/releases/latest/download/CafeOne-Windows-Setup.zip"><img src="https://img.shields.io/badge/Download-Windows%20x64-D6A35F?style=for-the-badge&logo=github&logoColor=white&labelColor=201811" alt="دانلود مستقیم بستهٔ نصب ویندوز"></a>
  <a href="https://github.com/ashkan0033/Cafe-One/releases/latest"><img src="https://img.shields.io/github/v/release/ashkan0033/Cafe-One?style=for-the-badge&color=4B7971&label=Latest%20release&labelColor=201811" alt="آخرین نسخه و تغییرات"></a>
</p>

[دانلود مستقیم نصب‌کننده](https://github.com/ashkan0033/Cafe-One/releases/latest/download/CafeOne-Windows-Setup.zip) · [راهنمای نصب](#install) · [تصاویر برنامه](#screenshots)

</div>

<div dir="rtl">

<a id="install"></a>

## نصب در سه قدم

1. **دانلود و استخراج.** فایل `CafeOne-Windows-Setup.zip` را دانلود کنید. روی ZIP راست‌کلیک کنید و **Extract All** را بزنید.
2. **نصب.** در پوشهٔ استخراج‌شده، `CafeOne-Installer.exe` را باز کنید و **نصب کافه وان** را بزنید. ساخت میان‌بر دسکتاپ و منوی Start اختیاری است.
3. **اجرا.** بعد از پیام پایان نصب، **باز کردن کافه وان** را بزنید. در اجرای اول، صفحهٔ راه‌اندازی نمایش داده می‌شود.

> **پیش‌نیاز نصب** · ویندوز ۶۴ بیتی x64. Python و Prisma داخل بسته‌اند. نصب WebView2، در صورت نیاز، اتصال اینترنت می‌خواهد. فروش و مدیریت روزمره روی سیستم صندوق انجام می‌شود.

<a id="first-run"></a>

## اولین اجرا و اولین فروش

| در راه‌اندازی چه می‌بینید؟ | چه چیزی وارد کنید؟ |
| :--- | :--- |
| **مشخصات مجموعه** | نامی که بالای فیش چاپ می‌شود. شعبه، آدرس، تماس و متن پایین فیش اختیاری‌اند. |
| **حساب مدیر** | نام مدیر و رمز دلخواه با حداقل ۸ کاراکتر. با همین رمز از بخش **مدیریت** وارد شوید. |
| **خروجی فیش** | برای شروع، **پیش‌نمایش** را انتخاب کنید. چاپ مستقیم را بعداً در تنظیمات فعال کنید. |

بعد از ورود، در **انبار و منو** یک دسته و محصول بسازید. سپس در **صندوق فروش** محصول را انتخاب کنید و اولین فروش آزمایشی را ثبت کنید. برای چاپ فیش آزمایشی یا تغییر لوگو به **تنظیمات سیستم** بروید.

<a id="screenshots"></a>

## نمای برنامه

<p align="center">
  <a href="docs/screenshots/pos-v1.webp"><img src="docs/screenshots/pos-v1.webp" width="880" alt="صندوق فروش فارسی کافه وان با منوی دسته‌بندی‌شده و فیش جاری"></a>
  <br>
  <sub>صندوق فروش و فیش جاری با داده‌های نمایشی</sub>
</p>

<details>
<summary><strong>نمایش تصویر راه‌اندازی اولیه</strong></summary>

<p align="center">
  <a href="docs/screenshots/first-run-v1.webp"><img src="docs/screenshots/first-run-v1.webp" width="880" alt="مرحلهٔ وارد کردن نام و مشخصات مجموعه هنگام اولین اجرا"></a>
</p>

</details>

## هر کار در کدام بخش است؟

| بخش | کاربرد |
| :--- | :--- |
| **صندوق و سالن** | سفارش میز یا بیرون‌بر، افزودن سفارش به میز، پرداخت نقدی یا کارت‌خوان، تسویه و ابطال |
| **انبار و منو** | تعریف محصول و مواد اولیه، کسر خودکار موجودی براساس دستور مصرف، ورود کالا و ثبت ضایعات |
| **گزارش مالی** | فروش ناخالص و خالص، مرجوعی، تفکیک پرداخت‌ها، سابقهٔ فیش‌ها و اقلام پرفروش |
| **پرسنل و شیفت** | تعریف حساب صندوق‌دار و دیگر کارکنان، ثبت تردد، مدیریت شیفت و محاسبهٔ حقوق |
| **تنظیمات سیستم** | اطلاعات فروشگاه و لوگو، پیش‌نمایش و چاپ مستقیم فیش حرارتی ۸۰ میلی‌متری |

## پاسخ به سؤال‌های رایج

<details>
<summary><strong>میان‌بر را پیدا نمی‌کنم. چطور برنامه را باز کنم؟</strong></summary>

`Win + R` را بزنید، مسیر زیر را وارد کنید و Enter بزنید. ساخت میان‌بر از مراحل اختیاری نصب است.

```text
%LOCALAPPDATA%\Programs\CafeOne\CafeOne.exe
```

</details>

<details>
<summary><strong>لوگو و چاپگر فیش را از کجا تنظیم کنم؟</strong></summary>

با حساب **مدیریت** وارد شوید و **تنظیمات سیستم** را باز کنید. اطلاعات فیش و لوگو را ذخیره کنید، چاپگر را انتخاب کنید و **تست چاپ فیش آزمایشی** را بزنید.

</details>

<details>
<summary><strong>داده‌ها کجاست و چطور نسخه را ارتقا بدهم؟</strong></summary>

پوشهٔ نصب پیش‌فرض `%LOCALAPPDATA%\Programs\CafeOne` است. نصب مجدد در همین مسیر، دیتابیس موجود را حفظ می‌کند. اگر نسخهٔ قبلی را از پوشهٔ دیگری اجرا می‌کردید، داده‌ها در همان پوشه‌اند.

برای پشتیبان‌گیری، برنامه را ببندید و `backend\prisma\database.sqlite` به‌همراه پوشه‌های `backend\uploads` و `backend\receipts` را در محل دیگری کپی کنید. برای انتقال از پوشهٔ قدیمی، نسخهٔ جدید را نصب کنید و **پیش از اولین اجرا**، فایل دیتابیس و پوشه‌های پشتیبان را به مسیرهای متناظر در نصب جدید منتقل کنید.

</details>

<details>
<summary><strong>نصب خطا داد. چه چیزی برای گزارش لازم است؟</strong></summary>

متن پیام خطا و، اگر ایجاد شده، فایل `setup.log` داخل `%LOCALAPPDATA%\Programs\CafeOne` را بفرستید. برای فایل نصب، از بخش **Assets** در صفحهٔ نسخه، `CafeOne-Windows-Setup.zip` را دانلود کنید.

</details>

## توسعه و ساخت نسخه

<details>
<summary><strong>اجرای محلی سورس</strong></summary>

بک‌اند FastAPI و SQLite در حالت WAL است. رابط با Next.js و React اجرا می‌شود و PyWebView پنجرهٔ نسخهٔ دسکتاپ را نمایش می‌دهد. برای توسعه به Python و Node.js نیاز است.

در ترمینال اول، از ریشهٔ پروژه اجرا کنید.

```powershell
py -3 -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -r backend\requirements.txt
python -m prisma generate --schema=backend\prisma\schema.prisma
python -m prisma db push --schema=backend\prisma\schema.prisma
python -m uvicorn backend.api:app --host 127.0.0.1 --port 8080
```

در ترمینال دوم اجرا کنید و مرورگر را روی `http://localhost:3000` باز کنید.

```powershell
cd frontend
npm ci
npm run dev
```

</details>

<details>
<summary><strong>تست، بسته‌بندی و انتشار روی GitHub</strong></summary>

تست‌های بک‌اند را از ریشهٔ مخزن اجرا کنید. هر دو روی یک کپی موقت از پایگاه‌داده کار می‌کنند.

```powershell
python -m backend.pos_smoke
python -m backend.perf_smoke
```

برای بررسی و ساخت محلی فرانت‌اند، این فرمان‌ها را از ریشهٔ مخزن اجرا کنید.

```powershell
cd frontend
npm run lint
npx tsc --noEmit
$env:CAFE_ONE_DESKTOP_BUILD = "1"
npm run build -- --webpack
```

روند GitHub Actions ابتدا نصب، ساخت میان‌بر و حفظ دیتابیس در نصب مجدد را روی ویندوز تست می‌کند، سپس ZIP و SHA-256 را در **Artifacts** می‌گذارد. برای انتشار، کامیت `Release vX.Y.Z` را روی `main` ثبت کنید یا روی کامیتی از `main` تگ نسخه بگذارید. فایل‌های تأییدشده به **Assets** نسخهٔ منتشرشده پیوست می‌شوند. [روند ساخت ویندوز](https://github.com/ashkan0033/Cafe-One/actions/workflows/release-windows.yml)

</details>

</div>
