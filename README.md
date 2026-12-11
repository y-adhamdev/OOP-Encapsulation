# UY VAZIFASI — ENCAPSULATION

[Mavzuga qaytish](README.md)

Har bir topshiriqni alohida bajaring. Class va member nomlarini inglizcha
yozing. Objectning holatini `private` fieldlarda saqlang, tashqi kodga esa
faqat kerakli `public` property va methodlarni oching. Qiymatlar tashqaridan
o‘qiladigan bo‘lsin, lekin topshiriqda ruxsat berilmagan joyda bevosita
o‘zgartirilmasin.

Constructor noto‘g‘ri boshlang‘ich qiymatni `ArgumentException` yoki
`ArgumentOutOfRangeException` orqali rad etsin. `bool` qaytaradigan methodlar
noto‘g‘ri amal uchun `false` qaytarib, object holatini o‘zgartirmasin.
Har bir topshiriqda kutilgan natijalarni o‘z dasturingiz chiqishi bilan
solishtiring.

## 1. WATER TANK — SUV IDISHI

`WaterTank` classini yarating. Constructor sig‘im va boshlang‘ich suv miqdorini
butun sonlarda qabul qilsin. Sig‘im musbat, suv miqdori esa `0` dan sig‘imgacha
bo‘lishi kerak. `Capacity` va `Water` faqat o‘qiladigan propertylar bo‘lsin.

Quyidagi methodlarni yozing:

- `bool Fill(int amount)` — miqdor musbat va sig‘imdan oshmasa, suv qo‘shib
  `true` qaytarsin; aks holda `false` qaytarsin.
- `bool Use(int amount)` — miqdor musbat va mavjud suvdan ko‘p bo‘lmasa,
  suvni kamaytirib `true` qaytarsin; aks holda `false` qaytarsin.
- `int GetFreeCapacity()` — sig‘im va mavjud suv orasidagi farqni qaytarsin.

Sig‘imi `100`, boshlang‘ich suvi `40` bo‘lgan idish yarating. Navbat bilan
`Fill(30)`, `Use(20)`, `Fill(60)` va `Use(0)` ni chaqiring. Keyin sig‘imi
`50`, boshlang‘ich suvi `10` bo‘lgan ikkinchi idishni yarating.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| `Fill(30)` | `True`; suv `70` |
| `Use(20)` | `True`; suv `50` |
| `Fill(60)` | `False`; suv `50` bo‘lib qoladi |
| `Use(0)` | `False`; suv `50` bo‘lib qoladi |
| Birinchi idishning bo‘sh sig‘imi | `50` |
| Ikkinchi idishdagi suv | `10` |

`Fill` tekshiruvida qo‘shish natijasining `int` chegarasidan oshib ketishiga
ham yo‘l qo‘ymang. Masalan, miqdorni qolgan bo‘sh sig‘im bilan taqqoslang.
`new WaterTank(100, 101)` object yaratmasligi kerak.

## 2. STUDY SESSION — O‘QUV MASHG‘ULOTI

`StudySession` classini yarating. Constructor mavzu va rejalashtirilgan
daqiqalarni qabul qilsin. Mavzu bo‘sh yoki faqat bo‘sh joylardan iborat
bo‘lmasin; reja `10` dan `120` gacha, chegaralar ham qo‘shilgan holda,
bo‘lsin. Sarflangan vaqt `0` dan boshlansin.

- `Topic` va `SpentMinutes` tashqaridan faqat o‘qilsin.
- `PlannedMinutes` public `get` va tekshiradigan public `set` ga ega bo‘lsin.
  Yangi reja `10`–`120` oralig‘ida va sarflangan vaqtdan kam bo‘lmasligi
  kerak. Noto‘g‘ri qiymat uchun `ArgumentOutOfRangeException` chiqaring va
  avvalgi rejani saqlang. Constructor ham shu qoidani qo‘llasin.
- `bool RecordMinutes(int minutes)` — musbat daqiqalarni qo‘shsin, ammo
  sarflangan vaqt rejadan oshmasin; muvaffaqiyatni `true` yoki `false` bilan
  bildirsin.
- `int GetRemainingMinutes()` — reja va sarflangan vaqt farqini qaytarsin.

`"C#"` mavzusi va `40` daqiqalik reja bilan object yarating. `RecordMinutes(25)`
va `RecordMinutes(20)` ni chaqiring, keyin rejani `60` ga o‘zgartiring.
`PlannedMinutes = 20` ni alohida `try`/`catch` ichida sinang, so‘ng
`RecordMinutes(35)` ni chaqiring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| `RecordMinutes(25)` | `True`; sarflangan vaqt `25` |
| `RecordMinutes(20)` | `False`; sarflangan vaqt `25` bo‘lib qoladi |
| Rejani `60` ga o‘zgartirish | Reja `60`; qolgan vaqt `35` |
| Rejani `20` ga o‘zgartirish | Exception; reja `60` bo‘lib qoladi |
| `RecordMinutes(35)` | `True`; qolgan vaqt `0` |

`RecordMinutes` da qo‘shishdan avval qolgan vaqtni tekshiring. `catch` ichida
exception yuz berganini konsolga chiqaring; xatoni yashirmang.

## 3. GRADE BOOK — BAHOLAR HISOBI

`GradeBook` classini yarating. Constructor o‘quvchi nomi va baholar massivini
qabul qilsin. Nom bo‘sh bo‘lmasin; massiv `null` bo‘lmasin va undagi har bir
baho `0` dan `100` gacha bo‘lsin. Bo‘sh massivga ruxsat beriladi.
Constructor kelgan massivning **nusxasini** saqlasin.

- `StudentName` va `Count` tashqaridan faqat o‘qilsin.
- `bool TryUpdateGrade(int index, int grade)` — indeks mavjud va baho
  `0`–`100` oralig‘ida bo‘lsa, bahoni yangilab `true` qaytarsin; aks holda
  `false` qaytarsin. Indekslar `0` dan boshlanadi.
- `int[] GetGrades()` — ichki massivni emas, uning yangi nusxasini qaytarsin.
- `int GetAverage()` — baholarning butun sonli o‘rtachasini qaytarsin; baholar
  bo‘lmasa `0` qaytarsin.

`[70, 80, 90]` massivini yaratib, `"Ali"` uchun `GradeBook` ga bering. Keyin
asl massivning birinchi elementini `0` ga o‘zgartiring. `GetGrades()` qaytargan
massivning ikkinchi elementini ham `0` ga o‘zgartiring. So‘ng
`TryUpdateGrade(1, 100)`, `TryUpdateGrade(3, 50)` va
`TryUpdateGrade(0, 101)` ni navbat bilan chaqiring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| Asl va qaytarilgan massivlarni tashqarida o‘zgartirish | Ichki baholar `[70, 80, 90]` bo‘lib qoladi |
| `TryUpdateGrade(1, 100)` | `True`; baholar `[70, 100, 90]` |
| `TryUpdateGrade(3, 50)` | `False`; baholar o‘zgarmaydi |
| `TryUpdateGrade(0, 101)` | `False`; baholar o‘zgarmaydi |
| `Count` va `GetAverage()` | `3` va `86` |
| Bo‘sh baholar bilan boshqa objectning o‘rtachasi | `0` |

## 4. CINEMA SHOW — KINO SEANSI

`CinemaShow` classini yarating. Constructor film nomi va o‘rindiqlar sonini
qabul qilsin. Nom bo‘sh bo‘lmasin, o‘rindiqlar soni esa musbat bo‘lsin.
O‘rindiqlar holatini private `bool[]` massivda saqlang: `false` — bo‘sh,
`true` — band. Constructor yaratilganda barcha o‘rindiqlar bo‘sh bo‘lsin.

- `Title` va `SeatCount` tashqaridan faqat o‘qilsin.
- `bool Reserve(int seatNumber)` — mavjud va bo‘sh o‘rindiqni band qilib
  `true` qaytarsin; boshqa holatlarda `false` qaytarsin.
- `bool Cancel(int seatNumber)` — mavjud va band o‘rindiqni bo‘shatib `true`
  qaytarsin; boshqa holatlarda `false` qaytarsin.
- `int GetAvailableSeats()` — bo‘sh o‘rindiqlar sonini qaytarsin.
- `bool[] GetSeats()` — holat massivining nusxasini qaytarsin.

Foydalanuvchi o‘rindiqlarni `1` dan `SeatCount` gacha raqamlaydi. Massiv
indeksi `seatNumber - 1` bo‘ladi.

`"Adventure"` nomli, `4` o‘rindiqli seans yarating. Navbat bilan
`Reserve(1)`, `Reserve(3)`, `Reserve(3)`, `Reserve(5)`, `Cancel(1)` va
`Cancel(2)` ni chaqiring. Keyin `GetSeats()` qaytargan massivning `0` indeksini
`true` ga o‘zgartirib, ichki holatga ta’sir qilmaganini tekshiring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| `Reserve(1)` va `Reserve(3)` | `True`, `True` |
| Takroriy `Reserve(3)` va `Reserve(5)` | `False`, `False` |
| `Cancel(1)` va `Cancel(2)` | `True`, `False` |
| `GetSeats()` nusxasini o‘zgartirgandan keyin | Faqat `3`-o‘rindiq band |
| Bo‘sh o‘rindiqlar soni | `3` |
| Yangi, `4` o‘rindiqli boshqa seansdagi bo‘sh joylar | `4` |

## 5. SAVINGS GOAL — JAMG‘ARMA MAQSADI

`SavingsGoal` classini yarating. Constructor maqsad nomi, maqsad summasi va
boshlang‘ich jamg‘armani qabul qilsin. Nom bo‘sh bo‘lmasin, maqsad summasi
musbat, boshlang‘ich jamg‘arma esa `0` dan maqsad summasigacha bo‘lsin.
Summalar uchun `decimal` turidan foydalaning.

`Name`, `Target` va `Saved` qiymatlari tashqaridan faqat o‘qilsin. Quyidagi
methodlarni yozing:

- `bool TryAdd(decimal amount)` — miqdor musbat va qo‘shilganda jamg‘arma
  maqsaddan oshmasa, summani qo‘shib `true` qaytarsin; aks holda `false`
  qaytarsin.
- `bool TryWithdraw(decimal amount)` — miqdor musbat va jamg‘armadan ko‘p
  bo‘lmasa, summani ayirib `true` qaytarsin; aks holda `false` qaytarsin.
- `decimal GetRemaining()` — maqsadga yetish uchun qolgan summani qaytarsin.
- `bool IsReached()` — jamg‘arma maqsadga teng bo‘lsa `true` qaytarsin.

`"Laptop"`, `1000m` maqsad va `200m` boshlang‘ich summa bilan object yarating.
Navbat bilan `TryAdd(500m)`, `TryWithdraw(100m)`, `TryAdd(500m)` va
`TryWithdraw(0m)` ni chaqiring. So‘ng `TryAdd(400m)` ni chaqirib,
`GetRemaining()` va `IsReached()` natijalarini chiqaring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| `TryAdd(500m)` | `True`; jamg‘arma `700` |
| `TryWithdraw(100m)` | `True`; jamg‘arma `600` |
| `TryAdd(500m)` | `False`; jamg‘arma `600` bo‘lib qoladi |
| `TryWithdraw(0m)` | `False`; jamg‘arma `600` bo‘lib qoladi |
| `TryAdd(400m)` | `True`; jamg‘arma `1000` |
| Qolgan summa va maqsad holati | `0` va `True` |

`TryAdd` da qo‘shishdan avval miqdorni qolgan summa bilan solishtiring.
Maqsadga yetgandan keyin ham jamg‘arib bo‘lmaydi; pul yechilgach esa
`IsReached()` yana `false` qaytarishi kerak.

Har bir topshiriqda private fieldga class tashqarisidan murojaat qilishga
urinib ko‘ring: kompilyator xato berishi kerak. So‘ng shu qatorni olib tashlab,
ruxsat etilgan property va methodlar orqali dasturni ishga tushiring.
