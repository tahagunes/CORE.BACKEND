# Backend Core API

Bu proje ASP.NET Core Identity, JWT Authentication ve PostgreSQL kullanarak geliştirilmiş bir backend API'sidir.

## 🔒 Güvenlik Konfigürasyonu

### Environment Variables

Projede hassas veriler environment variable'lar ile yönetilmektedir. Aşağıdaki adımları takip ediniz:

1. `.env.example` dosyasını `.env` olarak kopyalayın
2. `.env` dosyasındaki placeholder değerleri gerçek değerlerle değiştirin

```bash
cp .env.example .env
```

### Gerekli Environment Variables

```env
# Database Configuration
DB_HOST=localhost
DB_NAME=database_core
DB_USER=postgres
DB_PASSWORD=your_secure_password_here

# JWT Configuration
JWT_ISSUER=https://localhost:5282
JWT_AUDIENCE=https://localhost:5282
JWT_SIGNING_KEY=your_very_long_and_secure_jwt_signing_key_at_least_256_bits
JWT_LOGIN_PROVIDER=https://localhost:5282

# External API Keys
FMP_API_KEY=your_fmp_api_key_here

# Serilog Database Configuration
SERILOG_CONNECTION_STRING=Host=localhost;Username=postgres;Password=your_serilog_db_password;Database=your_serilog_database
```

### JWT Signing Key Oluşturma

Güvenli bir JWT signing key oluşturmak için:

```bash
# PowerShell/Terminal'de 256-bit random key oluşturma
openssl rand -base64 64
```

### User Secrets (Development)

Development ortamında User Secrets kullanabilirsiniz:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=database_core;User Id=postgres;Password=your_password;"
dotnet user-secrets set "Jwt:SigningKey" "your_jwt_signing_key"
```

## 🚀 Çalıştırma

```bash
# Dependencies yükleme
dotnet restore

# Database migration
dotnet ef database update

# Uygulamayı çalıştırma
dotnet run
```

## 📋 Default Users

Development ortamında aşağıdaki kullanıcılar seed edilir:

- **Admin**: admin@example.com / TempPassword123!
- **User**: user@example.com / TempPassword123!

⚠️ **Uyarı**: Production'da bu şifreleri değiştirmeyi unutmayın!

## 🔧 Production Deployment

Production ortamında:

1. Environment variables'ları production sunucuda set edin
2. HTTPS kullandığınızdan emin olun
3. Database connection string'ini güvenli bir şekilde saklayın
4. CORS ayarlarını production domain'lerinize göre yapılandırın
5. Seed user'ların şifrelerini değiştirin

## 📚 API Endpoints

- `/api/account` - User management
- `/api/role` - Role management
- `/api/roleclaim` - Role claims
- `/api/userclaim` - User claims
- `/api/userrole` - User role assignments

## 🛡️ Güvenlik Özellikleri

- JWT Bearer Authentication
- Identity Framework
- Password policy enforcement
- CORS protection
- Input validation with FluentValidation
- Structured logging with Serilog

## ⚠️ Güvenlik Notları

- **Asla** production connection string'lerini kod'a commit etmeyin
- **Asla** JWT signing key'lerini kod'a yazmayın
- **Asla** API key'leri hardcode etmeyin
- Database şifrelerini düzenli olarak değiştirin
- Production'da HTTPS kullanın
- Log dosyalarında hassas veri bulunmadığından emin olun
