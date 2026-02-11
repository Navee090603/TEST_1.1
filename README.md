# I-Kart (ASP.NET Core 8, Clean Architecture)

## 1) Folder Structure

```text
IKart.sln
src/
  IKart.Domain/
    Common/ BaseEntity.cs
    Entities/ CommerceEntities.cs, CreditEntities.cs
    Enums/ SystemEnums.cs
    ValueObjects/ Money.cs
  IKart.Application/
    DTOs/ CheckoutDtos.cs
    Interfaces/ CoreInterfaces.cs
    Services/ OrderService.cs, CreditBillingService.cs
    Validators/ CreateOrderRequestValidator.cs
  IKart.Infrastructure/
    Persistence/ IKartDbContext.cs
    Repositories/ Repository.cs
    Security/ AesEncryptionService.cs
    Payments/ RazorpayService.cs
    Services/ FraudService.cs
    Background/ BillingCycleHostedService.cs
    Configurations/ DependencyInjection.cs
  IKart.Presentation/
    Program.cs
    Controllers/ OrdersController.cs, AdminController.cs, PaymentsController.cs
    Middleware/ GlobalExceptionMiddleware.cs
tests/
  IKart.UnitTests/
  IKart.IntegrationTests/
docs/
  er-diagram.md
  database-schema.sql
  setup-guide.md
  amazon-like-patterns.md
Dockerfile
docker-compose.yml
```

## 2) ER Diagram Explanation
See [docs/er-diagram.md](docs/er-diagram.md).

## 3) Complete Database Schema
See [docs/database-schema.sql](docs/database-schema.sql).

## 4) Step-by-Step Setup Guide
See [docs/setup-guide.md](docs/setup-guide.md).

## 5) Full Modular Code
Implemented in `src/` with strict separation of concerns:
- controllers are orchestration only,
- business rules live in services,
- persistence concerns isolated in infrastructure.

## 6) Razorpay Integration Example
- Payment order create endpoint in `PaymentsController`.
- Signature verification contract in `RazorpayService`.

## 7) Credit Billing Service Logic
- Monthly statement generation and repayment application in `CreditBillingService`.

## 8) Background Billing Job
- `BillingCycleHostedService` runs first day of month.

## 9) Fraud Detection Logic
- Rule-driven flags in `FraudService` (rapid tx, geolocation mismatch, IP anomalies).

## 10) Testing Examples
- Unit and integration test projects created with xUnit.

## 11) Security Explanation
- HTTPS redirection, exception masking, correlation IDs, rate limiting, Identity lockout, AES encryption.

## 12) How Amazon-like Systems Handle Similar Logic
See [docs/amazon-like-patterns.md](docs/amazon-like-patterns.md).
