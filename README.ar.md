<div dir="rtl">

<p align="center">
  <img src="src/Halqa.App/Assets/Icons/halqa.png" width="112" alt="Halqa">
</p>
<h1 align="center">Halqa</h1>
<p align="center">
  حوّل أي ملف بالسحب. اضغط <kbd>Ctrl</kbd> واسحب الملف، ثم أفلته على الصيغة التي تريدها في العجلة الزجاجية عند المؤشر.<br>
  <a href="README.md">English</a> · <b>العربية</b>
</p>

<p align="center"><img src="docs/media/wheel.png" alt="عجلة Halqa فوق سطح المكتب" width="560"></p>

## ماذا يفعل

- **عجلة عند المؤشر.** اضغط <kbd>Ctrl</kbd> واسحب الملفات من مستكشف Windows، فتظهر الصيغ المناسبة لها فقط.
- **وجهان.** زر <kbd>Tab</kbd> أو عجلة الفأرة يقلبها إلى الأدوات: قص، وتدوير، وإزالة الخلفية، ودمج، وضغط، وتصغير، وZIP.
- **حوالي 270 صيغة**: صور، وPDF، وWord، وExcel، وPowerPoint، وكتب إلكترونية، وأرشيفات، وصوت، وفيديو، وغيرها.
- **بدون إنترنت.** التحويل يتم على جهازك والنتيجة تُحفظ بجانب الملف الأصلي. لا يُرفع أي شيء.
- **زجاج حقيقي (Liquid Glass).** العجلة تكسر الخلفية وتموّهها. صورة سطح المكتب تبقى في الذاكرة وتُحذف عند إغلاق العجلة.
- وضع فاتح وداكن، ولون تمييز من اختيارك، و24 لغة منها العربية من اليمين إلى اليسار.

<p align="center"><img src="docs/media/settings.png" alt="نافذة الإعدادات" width="720"></p>

## البناء

تحتاج إلى Windows 10 أو 11 و[‎.NET 10 SDK](https://dotnet.microsoft.com/download).

</div>

```powershell
git clone https://github.com/Mohamedemad27/Halqa.git
cd Halqa
powershell -ExecutionPolicy Bypass -File build/fetch-fonts.ps1
dotnet run --project src/Halqa.App -c Release
```

<div dir="rtl">

ملفات RAR و7Z وISO تحتاج إلى 7-Zip، وملفات HWP تحتاج إلى rhwp. طريقة إضافتهما في [README الإنجليزي](README.md#build-it).

## الحقوق والرخصة

‏Halqa مبني على **[Filee](https://github.com/KnifeLemon/Filee)** من Myeonggu Kim (KnifeLemon) والمساهمين فيه: العجلة ومحركات التحويل ومعظم الكود من عملهم. يضيف Halqa واجهة Liquid Glass وتعديلاته الخاصة. وهو مشروع منفصل، فأبلغ عن مشاكله هنا وليس في Filee.

المشروعان تحت [رخصة MIT](LICENSE). المكوّنات المرفقة لها رخصها الخاصة في [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

</div>
