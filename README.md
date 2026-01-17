# Microservices Event-Driven Architecture with RabbitMQ & MassTransit

Bu proje, **MassTransit** ve **RabbitMQ** kullanarak event-driven microservices mimarisini gösteren bir .NET 9 uygulamasıdır. Pub/Sub ve Request/Response mesajlaşma pattern'lerini içerir.

## 📋 İçindekiler

- [Mimari](#-mimari)
- [Teknolojiler](#-teknolojiler)
- [Servisler](#-servisler)
- [Mesajlaşma Pattern'leri](#-mesajlaşma-patternleri)
- [Kurulum](#-kurulum)
- [Çalıştırma](#-çalıştırma)
- [API Endpoints](#-api-endpoints)
- [Event Flow](#-event-flow)
- [Proje Yapısı](#-proje-yapısı)

## 🏗 Mimari

Proje, **event-driven microservices** mimarisini kullanır:

```
┌─────────────────┐      ┌──────────────────┐      ┌─────────────────────────┐
│  UserService    │─────▶│   RabbitMQ       │─────▶│   AuditService          │
│  (Port: 5051)   │      │   (MassTransit)  │      │   (Port: 5050)          │
└─────────────────┘      └──────────────────┘      └─────────────────────────┘
                                  │
                                  │
                                  ▼
                         ┌─────────────────────────┐
                         │ MailNotificationService │
                         │   (Port: 5052)          │
                         └─────────────────────────┘
```

### Temel Özellikler

- **Loosely Coupled**: Servisler birbirinden bağımsız çalışır
- **Event-Driven**: Asenkron mesajlaşma ile iletişim
- **Scalable**: Her servis bağımsız olarak ölçeklenebilir
- **Resilient**: Bir servis çökse bile diğerleri çalışmaya devam eder

## 🛠 Teknolojiler

### Backend
- **.NET 9.0** - Modern C# framework
- **ASP.NET Core Web API** - RESTful API
- **MassTransit 8.4.0** - Message bus abstraction
- **RabbitMQ 7.2.0** - Message broker
- **MongoDB 3.5.2** - NoSQL database
- **AutoMapper 16.0.0** - Object mapping

### Shared Libraries
- **Shared.Core** - Core utilities, middleware, extensions
- **Shared.Domain** - Domain entities, events, handlers
- **Shared.Queue** - Message queue abstractions (MassTransit)
- **Shared.Database** - MongoDB repository pattern, UoW
- **Shared.Cache** - In-memory caching
- **Shared.Values** - Common value objects

## 🎯 Servisler

### 1. UserService (Port: 5051)
Kullanıcı yönetimi servisi.

**Sorumluluklar:**
- Kullanıcı CRUD operasyonları
- Event publishing (UserCreated, UserViewed, UserHardDeleted)
- Identity ve role yönetimi

**Database:** `IdentityServiceMongo`

**Events Published:**
- `UserCreated` - Yeni kullanıcı oluşturulduğunda (Pub/Sub)
- `UserViewed` - Kullanıcı görüntülendiğinde (Pub/Sub)
- `UserHardDeleted` - Kullanıcı silindiğinde (Request/Response)

### 2. AuditService (Port: 5050)
Audit log servisi - tüm kullanıcı işlemlerini kaydeder.

**Sorumluluklar:**
- Kullanıcı işlemlerini audit log olarak kaydetme
- Create, View, Delete işlemlerini izleme

**Database:** `AuditServiceMongo`

**Events Consumed:**
- `UserCreated` → "Create" audit log
- `UserViewed` → "View" audit log
- `UserHardDeleted` → "Delete" audit log (Request/Response)

### 3. MailNotificationService (Port: 5052)
Mail notification servisi.

**Sorumluluklar:**
- Yeni kullanıcılara hoş geldin maili kaydetme
- Kullanıcı silindiğinde mail notification'ı silme

**Database:** `MailNotificationServiceMongo`

**Events Consumed:**
- `UserCreated` → Welcome mail oluştur
- `UserHardDeleted` → Mail notification sil (Request/Response)

## 📨 Mesajlaşma Pattern'leri

### 1. Pub/Sub Pattern (Fanout)

Bir event birden fazla consumer tarafından işlenir. Her servis kendi unique queue'sunu dinler.

**Örnek: UserCreated Event**
```
UserService.AddAsync()
    ↓
Publish: UserCreated
    ↓
    ├─▶ audit-user-created-handler (AuditService)
    └─▶ mail-user-created-handler (MailNotificationService)
```

**Queue Naming:**
- AuditService: `audit-{event-name}-handler`
- MailNotificationService: `mail-{event-name}-handler`

### 2. Request/Response Pattern

Bir request gönderilir ve response beklenir. Sıralı işlemler için kullanılır.

**Örnek: UserHardDeleted Event**
```
UserService.DeleteAsync()
    ↓
Request: UserHardDeleted
    ↓
    ├─▶ AuditService (Delete audit log)
    │   └─▶ Response: UserHardDeletedResponse
    │
    └─▶ MailNotificationService (Delete mail)
        └─▶ Response: UserHardDeletedSentMailResponse
```

## 🚀 Kurulum

### Gereksinimler

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [MongoDB](https://www.mongodb.com/try/download/community) (Local veya Cloud)
- [RabbitMQ](https://www.rabbitmq.com/download.html) (Local veya CloudAMQP)

### 1. Repository'yi Clone'layın

```bash
git clone <repository-url>
cd RabbitMQ_Masstransit_ConsoleApplication
```

### 2. Environment Variables

`SharedBlocks/Shared.Core/.env` dosyasını düzenleyin:

```env
# MongoDB Connection
DATABASE_CONNECTION=mongodb://localhost:27017

# Service Ports
AUDIT_SERVICE_PORT=5050
USER_SERVICE_PORT=5051
MAILNOTIFICATION_SERVICE_PORT=5052

# Service Databases
AUDIT_SERVICE_DATABASE=AuditServiceMongo
USER_SERVICE_DATABASE=IdentityServiceMongo
MAILNOTIFICATION_SERVICE_DATABASE=MailNotificationServiceMongo

# RabbitMQ Connection (CloudAMQP veya Local)
RABBITMQ_SERVICE_CONNECTION_STRING=amqps://username:password@host/vhost
RABBITMQ_SERVICE_PORT=5672
RABBITMQ_SERVICE_PASSWORD=your-password
RABBITMQ_SERVICE_USERNAME=your-username

# MassTransit License
MT_LICENSE=community
```

### 3. Dependencies'leri Yükleyin

```bash
dotnet restore
```

### 4. Build

```bash
dotnet build
```

## ▶️ Çalıştırma

Her servisi ayrı terminal'de çalıştırın:

### Terminal 1: UserService
```bash
cd src/UserService
dotnet run
```
Swagger: http://localhost:5051/swagger

### Terminal 2: AuditService
```bash
cd src/AuditService
dotnet run
```
Swagger: http://localhost:5050/swagger

### Terminal 3: MailNotificationService
```bash
cd src/MailNotificationService
dotnet run
```
Swagger: http://localhost:5052/swagger

## 📡 API Endpoints

### UserService (http://localhost:5051)

#### Identity Endpoints

```http
GET    /api/identity              # Tüm kullanıcıları listele (paginated)
GET    /api/identity/{id}         # ID ile kullanıcı getir (View audit log)
GET    /api/identity/email/{email} # Email ile kullanıcı getir
POST   /api/identity              # Yeni kullanıcı oluştur (Create audit + Welcome mail)
PUT    /api/identity/{id}         # Kullanıcı güncelle
DELETE /api/identity/{id}         # Kullanıcı sil (Delete audit + Mail sil)
```

**Örnek Request (POST /api/identity):**
```json
{
  "name": "John Doe",
  "email": "john@example.com",
  "roleIds": ["role-id-1", "role-id-2"]
}
```

### AuditService (http://localhost:5050)

```http
GET    /api/auditlog              # Tüm audit logları listele
GET    /api/auditlog/{id}         # ID ile audit log getir
```

### MailNotificationService (http://localhost:5052)

```http
GET    /api/mailnotification      # Tüm mail notification'ları listele
GET    /api/mailnotification/{id} # ID ile mail notification getir
```

## 🔄 Event Flow

### 1. User Oluşturma (Create)

```
POST /api/identity
    ↓
UserService.AddAsync()
    ↓
Publish: UserCreated
    ↓
    ├─▶ AuditService.UserCreatedHandler
    │   └─▶ AuditLog: Action="Create", EntityType="IdentityUser"
    │
    └─▶ MailNotificationService.UserCreatedHandler
        └─▶ MailNotification: "Welcome to our platform!"
```

### 2. User Görüntüleme (View)

```
GET /api/identity/{id}
    ↓
UserService.GetByIdAsync(id, publishEvent: true)
    ↓
Publish: UserViewed
    ↓
    └─▶ AuditService.UserViewedHandler
        └─▶ AuditLog: Action="View", EntityType="IdentityUser"
```

**Not:** Internal kullanımlarda (Update, Delete) `publishEvent: false` kullanılır, event publish edilmez.

### 3. User Silme (Delete)

```
DELETE /api/identity/{id}
    ↓
UserService.GetByIdAsync(id, publishEvent: false)  ← Event yok!
    ↓
UserService.DeleteAsync()
    ↓
Request: UserHardDeleted
    ↓
    ├─▶ AuditService.UserHardDeletedHandler
    │   ├─▶ AuditLog: Action="Delete", EntityType="IdentityUser"
    │   └─▶ Response: UserHardDeletedResponse
    │
    └─▶ MailNotificationService.UserHardDeletedHandler
        ├─▶ Delete MailNotification (by email)
        └─▶ Response: UserHardDeletedSentMailResponse
```

## 📁 Proje Yapısı

```
RabbitMQ_Masstransit_ConsoleApplication/
│
├── SharedBlocks/                          # Shared libraries
│   ├── Shared.Core/                       # Core utilities, middleware
│   │   ├── .env                           # Environment variables
│   │   ├── Extensions/                    # Extension methods
│   │   ├── Middleware/                    # Global exception handler
│   │   └── SharedCoreDependencyInjection.cs
│   │
│   ├── Shared.Domain/                     # Domain layer
│   │   ├── AggregateRoot.cs               # Base aggregate
│   │   ├── BaseEntity.cs                  # Base entity
│   │   ├── IDomainEvent.cs                # Domain event interface
│   │   └── DTOs/                          # Data transfer objects
│   │
│   ├── Shared.Queue/                      # Message queue
│   │   ├── MassTransit/                   # MassTransit implementation
│   │   │   ├── EnterpriseServiceBus.cs    # Service bus abstraction
│   │   │   ├── EventTypes/                # Event definitions
│   │   │   │   ├── UserCreated.cs
│   │   │   │   ├── UserViewed.cs
│   │   │   │   ├── UserHardDeleted.cs
│   │   │   │   └── Meta/                  # Event metadata
│   │   │   │       ├── TEventEnvelope.cs
│   │   │   │       └── TRequest.cs
│   │   │   └── IEnterpriseServiceBus.cs
│   │   └── RabbitMQClient.cs              # Legacy RabbitMQ client
│   │
│   ├── Shared.Database/                   # Database layer
│   │   ├── Repository(T).cs               # Generic repository
│   │   ├── ServiceManager.cs              # Generic service manager
│   │   └── UOW/                           # Unit of Work pattern
│   │
│   ├── Shared.Cache/                      # Caching
│   │   └── InMemoryCache.cs
│   │
│   └── Shared.Values/                     # Value objects
│       └── QueryParameters.cs             # Pagination parameters
│
├── src/                                   # Microservices
│   │
│   ├── UserService/                       # User management service
│   │   ├── Controllers/
│   │   │   └── IdentityController.cs      # User CRUD endpoints
│   │   ├── Services/
│   │   │   ├── IIdentityService.cs
│   │   │   └── IdentityService.cs         # Business logic + Event publishing
│   │   ├── Repositories/
│   │   │   └── IdentityRepository.cs      # MongoDB data access
│   │   ├── Entities/
│   │   │   └── Identity.cs                # User entity
│   │   ├── Worker/
│   │   │   ├── Consumers/                 # MassTransit consumers
│   │   │   │   ├── UserDeletedResponseHandler.cs
│   │   │   │   └── UserHardDeletedFinishedHandler.cs
│   │   │   └── Extension/
│   │   │       └── AddMasstransitIdentityServiceExtension.cs
│   │   └── Program.cs
│   │
│   ├── AuditService/                      # Audit logging service
│   │   ├── Controllers/
│   │   │   └── AuditLogController.cs
│   │   ├── Services/
│   │   │   └── AuditLogService.cs
│   │   ├── Repositories/
│   │   │   └── AuditLogRepository.cs
│   │   ├── Entities/
│   │   │   └── AuditLog.cs                # Audit log entity
│   │   ├── Worker/
│   │   │   ├── Consumers/                 # MassTransit consumers
│   │   │   │   ├── UserCreatedHandler.cs  # Pub/Sub
│   │   │   │   ├── UserViewedHandler.cs   # Pub/Sub
│   │   │   │   └── UserHardDeletedHandler.cs # Request/Response
│   │   │   └── Extension/
│   │   │       └── MassTransitExtensionWorker.cs
│   │   └── Program.cs
│   │
│   └── MailNotificationService/           # Mail notification service
│       ├── Controllers/
│       │   └── MailNotificationController.cs
│       ├── Services/
│       │   └── MailNotificationService.cs
│       ├── Repositories/
│       │   └── MailNotificationRepository.cs
│       ├── Entities/
│       │   └── MailNotification.cs        # Mail entity
│       ├── Worker/
│       │   ├── Consumers/                 # MassTransit consumers
│       │   │   ├── UserCreatedHandler.cs  # Pub/Sub
│       │   │   ├── UserHardDeletedHandler.cs # Request/Response
│       │   │   └── UserHardDeletedSentMailResponseHandler.cs
│       │   └── Extension/
│       │       └── MassTransitMailServiceExtension.cs
│       └── Program.cs
│
└── RabbitMQ_Masstransit_ConsoleApplication.sln
```

## 🔧 MassTransit Configuration

### Queue Naming Convention

MassTransit otomatik olarak kebab-case queue isimleri oluşturur:

```csharp
// AuditService
cfg.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter("audit", false));
// Queues: audit-user-created-handler, audit-user-viewed-handler, audit-user-hard-deleted-handler

// MailNotificationService
cfg.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter("mail", false));
// Queues: mail-user-created-handler, mail-user-hard-deleted-handler
```

### Exchange Binding

MassTransit otomatik olarak fanout exchange'ler oluşturur:

```
Exchange: SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta:TEventEnvelope<UserCreated>
    ↓
    ├─▶ Queue: audit-user-created-handler
    └─▶ Queue: mail-user-created-handler
```

## 🧪 Test Senaryoları

### 1. User Oluşturma Testi

```bash
# POST /api/identity
curl -X POST http://localhost:5051/api/identity \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test User",
    "email": "test@example.com",
    "roleIds": []
  }'
```

**Beklenen Sonuç:**
- UserService: User oluşturuldu
- AuditService: 1 audit log (Action="Create")
- MailNotificationService: 1 mail notification (Welcome)

### 2. User Görüntüleme Testi

```bash
# GET /api/identity/{id}
curl http://localhost:5051/api/identity/{user-id}
```

**Beklenen Sonuç:**
- UserService: User bilgileri döndü
- AuditService: 1 audit log (Action="View")
- MailNotificationService: Etkilenmedi

### 3. User Silme Testi

```bash
# DELETE /api/identity/{id}
curl -X DELETE http://localhost:5051/api/identity/{user-id}
```

**Beklenen Sonuç:**
- UserService: User silindi
- AuditService: 1 audit log (Action="Delete")
- MailNotificationService: Mail notification silindi

## 🐛 Troubleshooting

### RabbitMQ Connection Error

```
Error: Connection refused to rabbitmq://localhost:5672
```

**Çözüm:**
- RabbitMQ'nun çalıştığından emin olun
- `.env` dosyasındaki connection string'i kontrol edin
- CloudAMQP kullanıyorsanız, credentials'ları doğrulayın

### MongoDB Connection Error

```
Error: Unable to connect to MongoDB
```

**Çözüm:**
- MongoDB'nin çalıştığından emin olun
- `.env` dosyasındaki `DATABASE_CONNECTION` kontrol edin
- MongoDB Compass ile bağlantıyı test edin

### Duplicate Audit Logs

**Sorun:** Aynı işlem için birden fazla audit log basılıyor.

**Çözüm:**
- Sadece bir servis instance'ı çalıştırın
- `publishEvent` parametresini kontrol edin (internal call'larda `false` olmalı)

### Port Already in Use

```
Error: Address already in use: http://localhost:5051
```

**Çözüm:**
```bash
# Windows
netstat -ano | findstr :5051
taskkill /PID <process-id> /F

# Linux/Mac
lsof -ti:5051 | xargs kill -9
```

## 📚 Öğrenme Kaynakları

- [MassTransit Documentation](https://masstransit.io/)
- [RabbitMQ Tutorials](https://www.rabbitmq.com/tutorials)
- [MongoDB .NET Driver](https://www.mongodb.com/docs/drivers/csharp/)
- [Event-Driven Architecture](https://martinfowler.com/articles/201701-event-driven.html)

## 🤝 Katkıda Bulunma

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/amazing-feature`)
3. Commit yapın (`git commit -m 'Add amazing feature'`)
4. Push yapın (`git push origin feature/amazing-feature`)
5. Pull Request açın

## 📝 Notlar

- **publishEvent Parametresi:** GetByIdAsync metodunda `publishEvent` parametresi, internal kullanımlarda (Update, Delete) event publish edilmesini engeller. Sadece dışarıdan çağrıldığında (GET endpoint) event publish edilir.

- **Request/Response vs Pub/Sub:** Delete işlemi Request/Response pattern kullanır çünkü sıralı işlemler gerekir (önce audit log, sonra mail sil). Create işlemi Pub/Sub kullanır çünkü işlemler bağımsızdır.

- **Queue Naming:** Her servis kendi prefix'i ile unique queue'lar kullanır. Bu sayede aynı event birden fazla servis tarafından işlenebilir (fanout pattern).

## 📄 License

Bu proje eğitim amaçlıdır ve MIT lisansı altındadır.

---

**Geliştirici:** Berat Kütükçü  
**Tarih:** Ocak 2026  
**Framework:** .NET 9.0  
**Message Broker:** RabbitMQ + MassTransit
