# Microservices Application

## Proje Açıklaması

Bu proje, .NET 9 ile geliştirilmiş, modern mikroservis mimarisi kullanan bir backend uygulamasıdır. Proje, SOLID prensipleri ve 12 Faktör Uygulama metodolojisine uygun olarak tasarlanmıştır.

### Mikroservisler

1. **Auth Microservice** (Port: 5001)
   - JWT token üretimi ve refresh token mekanizması
   - Microsoft Identity + JWT desteği
   - Role-Based ve Policy-Based Authorization

2. **Product Microservice** (Port: 5002)
   - Onion Architecture
   - CQRS Pattern (MediatR)
   - Redis Cache ile sorgu optimizasyonu
   - Event-Driven Architecture (RabbitMQ)

3. **Log Microservice** (Port: 5003)
   - Merkezi log yönetimi
   - Structured Logging (Serilog + Seq)
   - Log seviyeleri: INFO, WARNING, ERROR, CRITICAL

4. **API Gateway** (Port: 5000)
   - YARP Reverse Proxy
   - Rate Limiting
   - Merkezi kimlik doğrulama

##  Mimari

```
├── src/
│   ├── ApiGateway/           # YARP Gateway
│   ├── BuildingBlocks/       # Ortak bileşenler
│   │   ├── Common/           # Shared models, interfaces
│   │   └── EventBus/         # RabbitMQ Event Bus
│   └── Services/
│       ├── Auth/             # Auth Microservice
│       │   ├── Auth.API
│       │   ├── Auth.Application
│       │   ├── Auth.Domain
│       │   └── Auth.Infrastructure
│       ├── Product/          # Product Microservice
│       │   ├── Product.API
│       │   ├── Product.Application
│       │   ├── Product.Domain
│       │   └── Product.Infrastructure
│       └── Log/              # Log Microservice
│           ├── Log.API
│           ├── Log.Application
│           ├── Log.Domain
│           └── Log.Infrastructure
├── docker-compose.yml
└── MicroservicesApp.sln
```

## Teknolojiler

- **.NET 9** - Framework
- **Entity Framework Core** - ORM
- **MediatR** - CQRS Pattern
- **FluentValidation** - Validation
- **AutoMapper** - Object Mapping
- **Redis** - Distributed Caching
- **RabbitMQ** - Message Broker
- **YARP** - Reverse Proxy
- **Serilog + Seq** - Structured Logging
- **Docker** - Containerization
- **SQL Server** - Database

## Design Patterns

- **Onion Architecture** - Katmanlı mimari
- **CQRS Pattern** - Command Query Responsibility Segregation
- **Repository Pattern** - Veri erişim soyutlaması
- **Unit of Work** - Transaction yönetimi
- **Event-Driven Architecture** - Asenkron iletişim
- **Cache-Aside Pattern** - Önbellek stratejisi

## Kurulum

### Gereksinimler

- .NET 9 SDK
- Docker & Docker Compose
- SQL Server (veya Docker ile)
- Redis (veya Docker ile)
- RabbitMQ (veya Docker ile)

### Docker ile Çalıştırma

```bash
# Tüm servisleri başlat
docker-compose up -d

# Servislerin durumunu kontrol et
docker-compose ps

# Logları görüntüle
docker-compose logs -f
```

### Yerel Geliştirme

```bash
# Solution'ı derle
dotnet build MicroservicesApp.sln

# Database migration'larını oluştur
cd src/Services/Auth/Auth.API/Auth.API
dotnet ef migrations add InitialCreate -s Auth.API.csproj -p ../../Auth.Infrastructure/Auth.Infrastructure/Auth.Infrastructure.csproj

cd ../../../Product/Product.API/Product.API
dotnet ef migrations add InitialCreate -s Product.API.csproj -p ../../Product.Infrastructure/Product.Infrastructure/Product.Infrastructure.csproj

cd ../../../Log/Log.API/Log.API
dotnet ef migrations add InitialCreate -s Log.API.csproj -p ../../Log.Infrastructure/Log.Infrastructure/Log.Infrastructure.csproj

# Servisleri ayrı ayrı çalıştır
dotnet run --project src/Services/Auth/Auth.API/Auth.API/Auth.API.csproj
dotnet run --project src/Services/Product/Product.API/Product.API/Product.API.csproj
dotnet run --project src/Services/Log/Log.API/Log.API/Log.API.csproj
dotnet run --project src/ApiGateway/ApiGateway/ApiGateway.csproj
```

## API Endpoints

### API Gateway (http://localhost:5000)
- `GET /` - Gateway bilgisi
- `GET /health` - Health check

### Auth Service (http://localhost:5001)
- `POST /api/auth/register` - Kullanıcı kaydı
- `POST /api/auth/login` - Giriş
- `POST /api/auth/refresh-token` - Token yenileme
- `POST /api/auth/revoke-token` - Token iptal (Logout)
- `GET /api/auth/profile` - Kullanıcı profili
- `POST /api/auth/assign-role` - Rol atama (Admin)

### Product Service (http://localhost:5002)
- `GET /api/products` - Ürün listesi
- `GET /api/products/{id}` - Ürün detayı
- `POST /api/products` - Ürün ekleme (Auth gerekli)
- `PUT /api/products/{id}` - Ürün güncelleme (Auth gerekli)
- `DELETE /api/products/{id}` - Ürün silme (Admin)

### Log Service (http://localhost:5003)
- `POST /api/logs` - Log oluşturma
- `GET /api/logs` - Log listesi
- `GET /api/logs/{id}` - Log detayı
- `GET /api/logs/correlation/{correlationId}` - Correlation ID ile loglar
- `GET /api/logs/statistics` - Log istatistikleri

## Güvenlik

- JWT Bearer Authentication
- Role-Based Authorization (Admin, Manager, User)
- Policy-Based Authorization
- Rate Limiting (API Gateway)
- Refresh Token mekanizması

## Monitoring

- **Seq** (http://localhost:5341) - Log görüntüleme
- **RabbitMQ Management** (http://localhost:15672) - Message queue yönetimi
  - Username: guest
  - Password: guest

## Test Kullanıcısı

```
Email: admin@microservices.com
Password: Admin@123
Role: Admin
```

## 12 Faktör Uygulaması

1. **Codebase** - Tek kod deposu
2. **Dependencies** - NuGet ile bağımlılık yönetimi
3. **Config** - Environment variables
4. **Backing Services** - SQL Server, Redis, RabbitMQ
5. **Build, Release, Run** - Docker multi-stage builds
6. **Processes** - Stateless servisler
7. **Port Binding** - Her servis kendi portunda
8. **Concurrency** - Horizontal scaling desteği
9. **Disposability** - Graceful shutdown
10. **Dev/Prod Parity** - Docker ile tutarlılık
11. **Logs** - Serilog + Seq
12. **Admin Processes** - EF Migrations

## Versiyonlama

- **Test Branch:** `test/v1.0.0`
- **Prod Branch:** `prod/v1.0.0`

## Geliştirici

Backend Developer Case Study - Aşama 3

## Lisans

MIT License
