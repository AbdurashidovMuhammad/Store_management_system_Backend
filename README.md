# Store Management System (Backend)

**Do'kon boshqaruv tizimi** - bu mahsulotlar, sotuvlar, xaridlar, qarzlar va hisobotlarni boshqarish uchun to'liq REST API backend tizimi.

---

## Loyihaning Tuzilishi

Loyiha **Clean Architecture** tamoyillariga asoslangan va quyidagi qatlamlardan iborat:

```
Store management system/
├── src/
│   ├── API/                    # Web API qatlami (Controllers, Program.cs)
│   ├── Application/            # Business logic qatlami (Services, Models, Helpers)
│   ├── Core/                   # Domain qatlami (Entities, Enums)
│   └── DataAccess/             # Ma'lumotlar bazasi qatlami (DbContext, Migrations)
└── StoreManagement.Desktop/    # Desktop client dasturi (ixtiyoriy)
```

### Qatlamlar

#### 1. **API (Presentation Layer)**
- REST API endpointlarini ta'minlaydi
- Swagger/OpenAPI dokumentatsiyasi bilan jihozlangan
- JWT Authentication va Authorization qo'llab-quvvatlanadi
- CORS sozlamalari mavjud

#### 2. **Application (Business Logic Layer)**
- Business logikasi va servislarni o'z ichiga oladi
- Data validation va mapping
- JWT token generatsiyasi
- Parol hashing (BCrypt)

#### 3. **Core (Domain Layer)**
- Asosiy domain entities (User, Product, Sale, Purchase, va boshqalar)
- Business enums (Role, PaymentStatus, Unit)
- Domain mantiqni o'z ichiga oladi

#### 4. **DataAccess (Data Layer)**
- Entity Framework Core orqali ma'lumotlar bazasi bilan ishlaydi
- PostgreSQL database
- Migration va Seed Data
- Repository pattern

---

## Texnologiyalar

- **.NET 8.0** - Backend framework
- **ASP.NET Core Web API** - RESTful API
- **Entity Framework Core** - ORM
- **PostgreSQL** - Ma'lumotlar bazasi
- **JWT (JSON Web Tokens)** - Authentication
- **BCrypt.Net** - Parol hashing
- **Swagger/OpenAPI** - API dokumentatsiyasi

---

## Xavfsizlik

### 1. JWT Authentication
Loyiha JWT (JSON Web Token) orqali autentifikatsiya qilib ishlaydi:
- Har bir login so'rovi uchun access token generatsiya qilinadi
- Token `appsettings.json` da belgilangan secret key bilan shifrlangan
- Token amal qilish muddati: **3600 soniya (1 soat)**
- Barcha protected endpointlar `[Authorize]` atributi bilan himoyalangan

### 2. Parol Xavfsizligi
- Parollar **BCrypt** algoritmi bilan hash qilinadi
- Work factor: **12** (hashing qiyinlik darajasi)
- Parollar bazada ochiq ko'rinishda saqlanmaydi, faqat hash qiymatlari saqlanadi
- Parol tekshiruvi BCrypt.Verify() metodi orqali amalga oshiriladi

### 3. Role-Based Authorization
Uchta rol mavjud:
- **Admin** - To'liq huquqlar
- **Manager** - Xaridlar va mahsulotlarni boshqarish
- **Cashier** - Faqat sotuvlarni amalga oshirish

---

## Database

### PostgreSQL Sozlamalari
Ma'lumotlar bazasi sozlamalari `appsettings.json` da:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StoreDB;User Id=postgres;Password=1221;"
  }
}
```

### Migrations
Loyihada **avtomatik migration** tizimi mavjud:
- Ilova ishga tushganda `AutomatedMigration.MigrateAsync()` chaqiriladi
- Bu barcha yangi migratsiyalarni avtomatik qo'llaydi
- Database yaratilmagan bo'lsa, avtomatik yaratiladi

### Seed Data (Dastlabki Ma'lumotlar)
Loyiha ilk marta ishga tushganda quyidagi seed data avtomatik qo'shiladi:

#### Default Admin
- **Email:** `admin@store.com`
- **Parol:** `Admin@123`
- **Rol:** Admin

#### Default Kategoriyalar
1. Elektronika
2. Kiyim-kechak
3. Oziq-ovqat
4. Maishiy texnika
5. Sport va faoliyat

#### Default Supplier
- **Nomi:** Default Supplier
- **Kontakt:** +998901234567

---

## Loyihani Ishga Tushirish

### 1. Talablar
- .NET 8.0 SDK
- PostgreSQL server (localhost:5432)
- Visual Studio 2022 yoki VS Code

### 2. PostgreSQL Sozlash
```bash
# PostgreSQL serverini ishga tushiring
# Database yaratish shart emas, avtomatik yaratiladi
```

### 3. Connectionstring Sozlash
`src/API/appsettings.json` faylini ochib, o'z PostgreSQL ma'lumotlaringizni kiriting:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=StoreDB;User Id=postgres;Password=sizning_parolingiz;"
}
```

### 4. Loyihani Ishga Tushirish
```bash
# Loyiha papkasiga o'ting
cd "c:\Users\99891\OneDrive\Ishchi stol\Store management system(Backend)\Store management system\src\API"

# Loyihani build qiling
dotnet build

# Loyihani ishga tushiring
dotnet run
```

### 5. Swagger UI ga Kirish
Brauzeringizda quyidagi manzilni oching:
```
https://localhost:7047/swagger
```
yoki
```
http://localhost:5063/swagger
```

Port raqamlari konsolda ko'rsatiladi.

---

## API Endpoints

### Authentication Endpoints

#### 1. Login (Token olish)
```http
POST /api/user/login
```
**Request Body:**
```json
{
  "email": "admin@store.com",
  "password": "Admin@123"
}
```
**Response:**
```json
{
  "succeeded": true,
  "message": "Login successful",
  "result": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "userId": 1,
    "email": "admin@store.com",
    "role": "Admin"
  }
}
```

#### 2. Register Admin
```http
POST /api/user/register/admin
```

#### 3. Register Manager
```http
POST /api/user/register/manager
```

#### 4. Register Cashier
```http
POST /api/user/register/cashier
```

---

### Product Endpoints (Mahsulotlar)

#### Barcha mahsulotlarni olish
```http
GET /api/products
Authorization: Bearer {token}
```

#### Yangi mahsulot qo'shish
```http
POST /api/products
Authorization: Bearer {token}
Roles: Admin, Manager
```
**Request Body:**
```json
{
  "name": "Laptop",
  "barcode": "123456789",
  "categoryId": 1,
  "unit": 1,
  "quantity": 10,
  "price": 5000000
}
```

#### Mahsulotni yangilash
```http
PUT /api/products/{id}
Authorization: Bearer {token}
Roles: Admin, Manager
```

#### Mahsulotni o'chirish
```http
DELETE /api/products/{id}
Authorization: Bearer {token}
Roles: Admin
```

---

### Category Endpoints (Kategoriyalar)

#### Barcha kategoriyalarni olish
```http
GET /api/categories
Authorization: Bearer {token}
```

#### Bitta kategoriyani olish
```http
GET /api/categories/{id}
Authorization: Bearer {token}
```

---

### Sale Endpoints (Sotuvlar)

#### Yangi sotuv yaratish
```http
POST /api/sale
Authorization: Bearer {token}
```
**Request Body:**
```json
{
  "customerId": 1,
  "sale_Items": [
    {
      "productId": 1,
      "quantity": 2,
      "unitPrice": 50000
    }
  ],
  "totalAmount": 100000,
  "paidAmount": 80000
}
```

#### Barcha sotuvlarni olish (filter bilan)
```http
GET /api/sale?startDate=2025-01-01&endDate=2025-12-31&customerId=1
Authorization: Bearer {token}
```

#### Bitta sotuvni olish
```http
GET /api/sale/{id}
Authorization: Bearer {token}
```

---

### Purchase Endpoints (Xaridlar)

#### Yangi xarid yaratish
```http
POST /api/purchase
Authorization: Bearer {token}
Roles: Admin, Manager
```

#### Barcha xaridlarni olish
```http
GET /api/purchase
Authorization: Bearer {token}
Roles: Admin, Manager
```

---

### Debt Endpoints (Qarzlar)

#### Barcha qarzdor mijozlarni olish
```http
GET /api/customers/debtors
Authorization: Bearer {token}
```

#### Mijoz qarzlarini olish
```http
GET /api/customers/{id}/debts
Authorization: Bearer {token}
```

#### Qarzga to'lov kiritish
```http
POST /api/customers/{id}/payments
Authorization: Bearer {token}
```
**Request Body:**
```json
{
  "amount": 50000
}
```

---

### Report Endpoints (Hisobotlar)

#### Oylik hisobot
```http
GET /api/report/monthly?year=2025&month=1
Authorization: Bearer {token}
```

#### Eng ko'p sotilgan mahsulotlar
```http
GET /api/report/top-products?year=2025&month=1&limit=10
Authorization: Bearer {token}
```

#### Mijoz bo'yicha oylik xulosa
```http
GET /api/report/customer-summary?customer_id=1&year=2025&month=1
Authorization: Bearer {token}
```

#### Mahsulotlar stok va sotuvlar hisoboti
```http
GET /api/report/product-stock-sales?year=2025&month=1
Authorization: Bearer {token}
```

---

## Swagger da Ishlash

### 1. Login qilish va Token olish
1. Swagger UI ni oching
2. `/api/user/login` endpointini toping
3. "Try it out" tugmasini bosing
4. Seed data bilan login qiling:
   ```json
   {
     "email": "admin@store.com",
     "password": "Admin@123"
   }
   ```
5. "Execute" tugmasini bosing
6. Response dan `token` qiymatini nusxalang

### 2. Token bilan Authorize qilish
1. Swagger UI ning yuqori qismidagi **"Authorize"** tugmasini bosing
2. Value ga `Bearer {token}` formatida kiriting, masalan:
   ```
   Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
   ```
3. "Authorize" tugmasini bosing
4. Endi barcha protected endpointlardan foydalanishingiz mumkin

### 3. Yoki Register orqali
Agar yangi user yaratmoqchi bo'lsangiz:
1. `/api/user/register/admin` (yoki manager/cashier) endpointini ishlating
2. Yangi email va parol bilan register qiling
3. Yangi user bilan login qilib token oling

---

## API Vazifalar

### UserController
- **Login va Register** - Foydalanuvchilarni autentifikatsiya qilish
- **Rol bo'yicha userlarni olish** - Admin foydalanuvchilar uchun
- **Customer ma'lumotlarini olish** - Mijozlar bilan ishlash

### ProductController
- **CRUD operatsiyalari** - Mahsulotlarni yaratish, o'qish, yangilash, o'chirish
- **Stok boshqaruvi** - Mahsulot miqdorini kuzatish
- **Kategoriya bo'yicha filtrlash**

### CategoryController
- **Kategoriyalar ro'yxati** - Barcha kategoriyalarni olish
- **Kategoriya ma'lumotlari** - ID bo'yicha kategoriya

### SaleController
- **Sotuv yaratish** - Yangi savdo operatsiyalarini ro'yxatga olish
- **Qarz hisoblash** - To'liq to'lanmagan sotuvlar uchun
- **Filtrlash** - Sana va mijoz bo'yicha sotuvlarni topish

### PurchaseController
- **Xarid yaratish** - Ta'minotchilardan mahsulot xarid qilish
- **Stok yangilash** - Xarid natijasida mahsulot miqdorini oshirish
- **Xaridlar tarixi** - Barcha xaridlarni ko'rish

### DebtController
- **Qarzdorlarni kuzatish** - Qarzli mijozlar ro'yxati
- **To'lov qabul qilish** - Mijoz qarzini to'lash
- **Qarz tarixi** - Mijoz to'lovlari va qarzlar tarixi

### ReportController
- **Moliyaviy hisobotlar** - Oylik daromad va xarajatlar
- **Top mahsulotlar** - Eng ko'p sotilgan mahsulotlar
- **Mijoz tahlili** - Mijoz xarajatlari va qarzlari
- **Stok hisoboti** - Mahsulotlar qoldig'i va sotuvlar

---

## Muammolarni Yechish

### 1. Database connection xatosi
```
Ma'lumot: PostgreSQL server ishga tushganini tekshiring
Yechim: appsettings.json da connectionstring to'g'riligini tekshiring
```

### 2. Migration xatosi
```
Ma'lumot: "pending migrations" xatosi
Yechim: Loyihani qaytadan ishga tushiring, avtomatik migration ishlaydi
```

### 3. Token authentication xatosi
```
Ma'lumot: 401 Unauthorized
Yechim: Token ni to'g'ri formatda kiriting: "Bearer {token}"
```

### 4. Port band xatosi
```
Ma'lumot: Port allaqachon ishlatilmoqda
Yechim: launchSettings.json da portni o'zgartiring yoki boshqa dasturni to'xtating
```

---

## Muallif

Ushbu loyiha do'kon boshqaruv tizimini avtomatlashtirish uchun yaratilgan.

## Litsenziya

Bu ochiq kodli loyiha, o'zingiz xohlagancha foydalanishingiz mumkin.
