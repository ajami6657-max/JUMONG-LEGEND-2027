# همراهان جومونگ در صحنه بازی

## فایل‌ها
- `Assets/Scripts/Characters/CompanionFollowAI.cs`: حرکت ساده دنبال‌کردن رهبر و حفظ فاصله.
- `Assets/Scripts/Characters/CompanionSquadSpawner.cs`: خواندن اعضای گروه از کاتالوگ و ساخت همراهان placeholder.

## راه‌اندازی در Unity
1. فایل `Assets/Data/characters.json` را به‌عنوان TextAsset در پروژه وارد کنید.
2. یک GameObject بسازید و `CharacterRosterDatabase` را به آن اضافه کنید؛ TextAsset را در فیلد Character Catalog Json قرار دهید.
3. یک GameObject دیگر بسازید و `CompanionSquadSpawner` را اضافه کنید.
4. مرجع CharacterRosterDatabase و Transform بازیکن را در Inspector متصل کنید.
5. برای گروه سه یار قسم‌خورده، شناسه `jumong_sworn_companions` را نگه دارید.
6. برای گروه یاران بنیان‌گذاری، شناسه `jumong_foundation_companions` را انتخاب کنید. اعضای آن گروه باید gameplay=companion داشته باشند تا ظاهر شوند.

## محدودیت نمونه
این مرحله فقط همراهان کپسولی با رنگ‌های متمایز و حرکت ساده را ایجاد می‌کند. مسیر‌یابی NavMesh، جلوگیری از گیرکردن در موانع، انیمیشن، چهره، تجهیزات و مبارزه هنوز پیاده‌سازی نشده‌اند. مدل‌های نهایی و شباهت بازیگران فقط با مجوز مناسب قابل استفاده‌اند.
