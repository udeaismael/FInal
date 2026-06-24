# RentalAPI / RentaKey

Author: Ismael Vasco

Version: 1.0
Status: MVP implementation with production-readiness enhancements

## 1. Executive Summary

RentalAPI is a full-stack short-term rental platform designed to connect guests and property owners through a secure, modern, and automated reservation experience. The application is built around the requirements defined in the project brief and extends them with a robust architecture based on ASP.NET Core, Entity Framework Core, PostgreSQL, RabbitMQ, MinIO, and Docker Compose.

The platform supports anonymous browsing, authenticated booking, identity validation through KYC workflows, property management for owners, reservation lifecycle handling, wishlist management, notification delivery, and exportable reporting. The solution is structured as a modular backend API, a web client, and an asynchronous worker layer for background processing.

## 2. Business Problem and Product Vision

The short-term rental market often suffers from fragmented workflows and weak trust mechanisms. Guests expect a frictionless browsing and booking experience, while owners require reliable protection against fraud, clear financial visibility, and operational automation.

This platform addresses those needs by combining:

- strict availability control to prevent double-booking
- fixed check-in and check-out rules to standardize operations
- automated KYC-assisted identity verification
- personalized favorites for guest retention
- owner dashboards and reporting for performance analysis
- event-driven notifications for reservations and identity events
- secure data handling for uploaded identity documents

## 3. Functional Requirements Covered

### 3.1 Guest / Renter / Traveler

The platform allows users to:

- browse available properties without being forced to register immediately
- search by city and date range
- view property details and basic owner information
- save properties to a wishlist for later review
- authenticate when proceeding with critical actions such as reservation creation or wishlist persistence
- upload identity documents for KYC validation
- view reservation history and standard stay policies

### 3.2 Owner / Host

The platform allows owners to:

- create and update property listings
- upload property images
- manage property availability logically through reservation validation
- receive notifications for booking activity
- review reservations associated with their properties
- access business reporting and export reservations to Excel

### 3.3 Core Platform Capabilities

![Architecture](arquitectura-real.png)

The platform implements:

- strict overlap prevention for reservations
- fixed stay timing rules: check-in at 14:00 and check-out at 12:00
- asynchronous notifications through RabbitMQ and worker services
- secure temporary storage and safe deletion of uploaded KYC documents
- role-based authorization for owners and administrators

## 4. Solution Goals

The project aims to achieve the following outcomes:

1. reduce identity fraud and reservation abuse
2. improve guest conversion by delaying authentication until the right moment
3. increase retention by enabling wishlist-based return behavior
4. provide owners with financial transparency through reports and booking metrics
5. automate core operations with rules and background processing

## 5. Architecture Overview

The solution follows a layered, service-oriented architecture:

- Presentation Layer: ASP.NET Core MVC web application for the user-facing experience
- API Layer: ASP.NET Core Web API exposing REST endpoints for authentication, property management, reservations, wishlist, KYC, and reports
- Application Layer: business logic and orchestration responsibilities are currently centralized in the API controllers and service layer abstractions
- Domain Layer: core entities and business concepts such as User, Property, Reservation, WishlistItem, KycValidation, and Notification
- Infrastructure Layer: persistence, messaging, storage, authentication, and external service integrations
- Background Processing Layer: worker services that consume RabbitMQ queues for notifications, KYC processing, and reporting pipelines

This design supports separation of concerns and allows future evolution into a more distributed or domain-driven architecture if the product scales.

## 6. Technology Stack

| Layer | Technology |
|---|---|
| Backend API | ASP.NET Core 10 |
| Web Client | ASP.NET Core MVC |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Messaging | RabbitMQ |
| Object Storage | MinIO |
| Authentication | JWT and cookie-based authentication |
| Documentation | Markdown |
| Containerization | Docker / Docker Compose |
| Reporting | ClosedXML |
| Password Hashing | BCrypt |

## 7. Project Structure

```text
RentalAPI/
├── docker/
│   └── docker-compose.yml
├── src/
│   ├── RentalAPI.Api/
│   │   ├── Controllers/
│   │   ├── Program.cs
│   │   └── Dockerfile
│   ├── RentalAPI.Application/
│   ├── RentalAPI.Domain/
│   │   └── Entities/
│   ├── RentalAPI.Infrastructure/
│   │   ├── Data/
│   │   ├── Messaging/
│   │   └── Services/
│   ├── RentalAPI.Web/
│   │   ├── Controllers/
│   │   ├── Views/
│   │   └── Services/
│   └── RentalAPI.Worker/
│       └── Consumers/
├── RentalAPI.sln
└── README.md
```

## 8. Core Domain Model

The system is centered around the following entities:

- User: stores identity, authentication details, role, and account status
- Property: represents a rental listing with pricing, location, capacity, and media metadata
- Reservation: captures booking dates, pricing, status, and ownership relations
- WishlistItem: stores user-curated property interests
- KycValidation: records identity verification status and extracted data
- Notification: persists outbound notification activity

## 9. Business Rules and Validation Logic

### 9.1 Reservation Availability

Reservations are blocked when an overlapping reservation already exists for the same property and time period. The implementation checks for active reservations that overlap with the requested stay window and rejects conflicting requests.

### 9.2 Standardized Stay Timing

Confirmed reservations are normalized to:

- check-in at 14:00 on the selected day
- check-out at 12:00 on the selected day

This standardization reduces ambiguity and simplifies operational workflows.

### 9.3 KYC Validation Flow

The KYC workflow requires a user to upload an identity image. The system stores the Temporary file, creates or updates a KYC record, publishes the image to RabbitMQ for processing, and then updates the validation status. Secure deletion is applied after processing.

### 9.4 Role-Based Access

The backend enforces authorization by role:

- regular users can browse, save favorites, and create their own reservations
- owners can manage their own properties and view related bookings
- administrators can access reporting and other privileged operations

## 10. API Overview

The API exposes the following major endpoints:

### Authentication

- POST /api/auth/register
- POST /api/auth/login
- POST /api/auth/refresh

### Properties

- GET /api/properties
- GET /api/properties/{id}
- GET /api/properties/mine/{id}
- GET /api/properties/owner/{ownerId}
- POST /api/properties
- PUT /api/properties/{id}
- DELETE /api/properties/{id}

### Reservations

- POST /api/reservations
- DELETE /api/reservations/{id}
- GET /api/reservations/{id}
- GET /api/reservations
- GET /api/reservations/owner

### Wishlist

- GET /api/wishlist
- POST /api/wishlist/{propertyId}
- DELETE /api/wishlist/{propertyId}

### KYC

- POST /api/kyc/upload
- GET /api/kyc/status

### Reports

- GET /api/reports/reservations/export

## 11. Web Application Overview

The web application is an ASP.NET Core MVC client that interacts with the API using HttpClient. It uses cookie-based authentication for session management and forwards JWT tokens through a custom authorization handler.

The web experience currently supports:

- home and catalog browsing
- property details and listing flows
- owner-facing property management pages
- reservation and wishlist interactions
- KYC upload experience
- reporting and dashboards for owners

## 12. Background Processing and Messaging

The worker services are designed to process asynchronous jobs through RabbitMQ:

- NotificationConsumer: persists and sends notification messages
- KycConsumer: receives KYC processing tasks and updates validation status
- ReportConsumer: prepares the foundation for asynchronous report generation workflows

This pattern decouples time-sensitive user-facing flows from heavy or asynchronous processing.

## 13. Storage and Media Handling

Property images are uploaded to MinIO object storage. The storage service creates a bucket if needed and returns a public URL for the uploaded asset. Temporary KYC images are stored locally during processing and securely deleted afterward.

## 14. Security and Privacy Considerations

The implementation includes the following safeguards:

- JWT-based authentication for API access
- role-based authorization for privileged actions
- password hashing with BCrypt
- secure file handling and overwrite-based deletion for KYC documents
- data isolation between users and owners through repository queries and ownership checks

## 15. Prerequisites

Before running the project, ensure that you have the following installed:

- .NET 10 SDK
- Docker and Docker Compose
- Git
- Optional: PostgreSQL client tools for troubleshooting

## 16. Getting Started with Docker

From the repository root:

```bash
# 1. up infrastructure
cd docker
docker compose up -d

# 2. Genrate initial migrations (first time)
cd ../src/RentalAPI.Api
dotnet ef migrations add InitialCreate --project ../RentalAPI.Infrastructure -- --environment Development
dotnet ef database update -- --environment Development

------------------------------------------------------------------

# 3. Run in local
dotnet run --project src/RentalAPI.Api

# 4. Run Worker
dotnet run --project src/RentalAPI.Worker
```

```bash
cd docker
docker compose up --build -d
```

This will start the following services:

- PostgreSQL on port 5432
- RabbitMQ on port 5672 and 15672
- MinIO on ports 9000 and 9001
- API on port 8080
- Worker service
- Web application on port 8081

## 17. Local Development Commands

### Start the API locally

```bash
dotnet run --project src/RentalAPI.Api
```

### Start the worker locally

```bash
dotnet run --project src/RentalAPI.Worker
```

### Start the MVC web client locally

```bash
dotnet run --project src/RentalAPI.Web
```

### Run Entity Framework migrations

```bash
dotnet ef migrations add <MigrationName> \
  --project src/RentalAPI.Infrastructure \
  --startup-project src/RentalAPI.Api \
  --output-dir Data/Migrations
```

### Apply migrations

```bash
dotnet ef database update \
  --project src/RentalAPI.Infrastructure \
  --startup-project src/RentalAPI.Api
```

## 18. Required Environment Variables

The Docker Compose file defines the following environment settings:

| Variable | Purpose |
|---|---|
| ConnectionStrings__Default | PostgreSQL connection string |
| Jwt__Key | Secret key for JWT signing |
| Jwt__Issuer | JWT issuer |
| Jwt__Audience | JWT audience |
| Jwt__ExpiresInMinutes | Access token lifetime |
| RabbitMQ__Host | RabbitMQ host |
| RabbitMQ__Username | RabbitMQ username |
| RabbitMQ__Password | RabbitMQ password |
| Smtp__Host | SMTP server |
| Smtp__Port | SMTP port |
| Smtp__User | SMTP user |
| Smtp__Password | SMTP password |
| Smtp__FromName | Sender display name |
| Minio__Endpoint | MinIO endpoint |
| Minio__AccessKey | MinIO access key |
| Minio__SecretKey | MinIO secret key |
| Minio__Bucket | Storage bucket |
| Minio__PublicUrl | Public object URL |

## 19. Database Strategy

The application uses PostgreSQL with Entity Framework Core migrations. The database is automatically migrated on startup in the API project.

This approach provides a simple path for local development and containerized deployment while keeping schema evolution manageable.

## 20. Testing and Quality Assurance

The current repository does not yet include a dedicated automated test project. The implementation is therefore suitable for further hardening through:

- unit tests for controllers and services
- integration tests for API flows
- end-to-end tests for booking, KYC, and reporting scenarios
- performance and load testing for concurrent reservation handling

## 21. Deployment Notes

The solution is prepared for container-based deployment using Docker Compose. For production environments, the following should be considered:

- externalize secrets and environment variables
- configure a managed PostgreSQL instance
- use a managed RabbitMQ service or a production-grade deployment
- replace SMTP placeholders with valid credentials
- configure TLS and reverse proxy settings for the web and API layers
- enable centralized logging and monitoring

## 22. Known Limitations and Recommended Improvements

The current implementation is a strong MVP foundation, but several areas can be improved:

- KYC OCR is currently a placeholder and should be replaced with a real AI/OCR provider when production-grade validation is required
- report generation is exported through the API endpoint, while the worker queue remains a scaffold for future asynchronous processing
- payment integration is not yet implemented in the current scope
- full multi-tenancy and advanced analytics are not included in the MVP
- additional observability, tracing, and automated tests should be added for enterprise readiness

## 23. Author and Project Ownership

This project documentation was prepared for the RentalAPI project by Ismael Vasco.

The implementation reflects a pragmatic MVP architecture designed to satisfy the requested business requirements while remaining extensible for future product growth.

