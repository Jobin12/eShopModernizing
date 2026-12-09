# eShop Microservices Architecture

This directory contains the microservices architecture for the eShop application, transitioning from the existing monolithic solution.

## Architecture Overview

The microservices architecture follows these key principles:

- **Service Orientation**: Each service is independently deployable and loosely coupled
- **Domain-Driven Design**: Services are organized around business domains
- **Event-Driven Communication**: Services communicate via messages/events
- **Unified API Gateway**: Single entry point for all client requests
- **Service Discovery**: Automatic discovery of service instances
- **Observability**: Built-in monitoring, logging, and tracing

## Directory Structure

```
microservices/
├── src/
│   ├── Catalog/                      # Catalog microservice
│   │   ├── eShop.Catalog.Domain/    # Domain models and interfaces
│   │   ├── eShop.Catalog.Application/ # Application services and DTOs
│   │   ├── eShop.Catalog.Infrastructure/ # Data access and external services
│   │   └── eShop.Catalog.API/       # API endpoints
│   ├── Ordering/                     # Ordering microservice
│   │   ├── eShop.Ordering.Domain/
│   │   ├── eShop.Ordering.Application/
│   │   ├── eShop.Ordering.Infrastructure/
│   │   └── eShop.Ordering.API/
│   ├── Identity/                     # Identity microservice
│   │   ├── eShop.Identity.Domain/
│   │   ├── eShop.Identity.Application/
│   │   ├── eShop.Identity.Infrastructure/
│   │   └── eShop.Identity.API/
│   ├── Cart/                         # Shopping Cart microservice
│   │   ├── eShop.Cart.Domain/
│   │   ├── eShop.Cart.Application/
│   │   ├── eShop.Cart.Infrastructure/
│   │   └── eShop.Cart.API/
│   ├── Payment/                      # Payment microservice
│   │   ├── eShop.Payment.Domain/
│   │   ├── eShop.Payment.Application/
│   │   ├── eShop.Payment.Infrastructure/
│   │   └── eShop.Payment.API/
│   ├── Notifications/                # Notifications microservice
│   │   ├── eShop.Notifications.Domain/
│   │   ├── eShop.Notifications.Application/
│   │   ├── eShop.Notifications.Infrastructure/
│   │   └── eShop.Notifications.API/
│   ├── SharedKernel/                 # Shared kernel for common functionality
│   ├── Common/                       # Common libraries across services
│   │   ├── eShop.Common.Contracts/  # Communication contracts
│   │   ├── eShop.Common.Entities/   # Shared entities
│   │   ├── eShop.Common.Events/     # Domain events
│   │   ├── eShop.Common.Exceptions/ # Custom exceptions
│   │   └── eShop.Common.Utils/      # Utility classes
│   ├── Shared/                       # Shared infrastructure
│   │   ├── eShop.Shared.Interfaces/ # Shared interfaces
│   │   └── eShop.Shared.Configs/    # Shared configurations
│   ├── Infrastructure/               # Cross-cutting infrastructure
│   │   ├── eShop.Infrastructure.Messaging/     # Message queue infrastructure
│   │   ├── eShop.Infrastructure.ServiceDiscovery/ # Service discovery
│   │   ├── eShop.Infrastructure.LoadBalancing/    # Load balancing
│   │   └── eShop.Infrastructure.Monitoring/       # Observability
│   ├── ApiGateway/                   # API Gateway
│   └── ServiceDiscovery/             # Service Discovery Server (Eureka)
├── docker-compose.yml                # Docker Compose orchestration
├── docker-compose.override.yml       # Development overrides
└── microservices.sln                 # Solution file
```

## Services

### Catalog Service
manages product catalog, brands, and types.
- Ports: 5001
- Database: CatalogDB

### Ordering Service
handles order processing and management.
- Ports: 5002
- Database: OrderingDB
- Message Broker: RabbitMQ for async communication

### Identity Service
manages user authentication and authorization.
- Ports: 5003
- Database: IdentityDB
- Uses JWT Bearer authentication

### Shopping Cart Service
manages user shopping carts.
- Ports: 5004
- Database: CartDB
- Redis for session storage

### Payment Service
handles payment processing.
- Ports: 5005
- Database: PaymentDB
- Message Broker: RabbitMQ for async communication

### Notifications Service
sends email and push notifications.
- Ports: 5006
- Message Broker: RabbitMQ for async communication
- External service: SendGrid for email

### Shared Components

#### Common Contracts
Defines interfaces for commands, events, queries, and responses used for inter-service communication.

#### Shared Kernel
Contains shared business logic and value objects used across multiple services.

#### Shared Interfaces
Defines common interfaces for services to implement.

#### Shared Configurations
Contains shared configuration models and settings.

#### Infrastructure
Cross-cutting concerns including:
- **Messaging**: MassTransit with RabbitMQ for async communication
- **Service Discovery**: Steeltoe with Eureka for dynamic service registration
- **Load Balancing**: Client-side load balancing with retry patterns
- **Monitoring**: OpenTelemetry for distributed tracing and metrics

#### API Gateway
Routes requests to appropriate microservices with:
- Authentication/Authorization
- Rate limiting
- Request aggregation
- Circuit breaker

#### Service Discovery
Eureka-based service registry for dynamic service registration and discovery.

## Communication Protocols

### Synchronous Communication
- HTTP/HTTPS with RESTful APIs
- Through API Gateway
- Request-Response pattern

### Asynchronous Communication
- RabbitMQ message queue
- MassTransit as the messaging framework
- Event-driven architecture
- Publish-subscribe patterns

## Infrastructure Components

### Service Discovery (Eureka)
- Automatic service registration
- Health check and heartbeats
- Client-side load balancing

### API Gateway (Ocelot)
- request routing
- Authentication validation
- Rate limiting
- Request aggregation

### Monitoring Stack
- OpenTelemetry for distributed tracing
- Jaeger for trace collection
- Prometheus for metrics
- Grafana for dashboards

### Deployment
- Docker containers
- Docker Compose for local development
- Kubernetes-ready orchestration

## Getting Started

1. **Build the solution**:
```bash
cd microservices
dotnet build
```

2. **Run with Docker Compose**:
```bash
docker-compose up -d
```

3. **Access Services**:
- API Gateway: http://localhost:5000
- Service Discovery: http://localhost:8761
- RabbitMQ Management: http://localhost:15672

## Development

### Local Development
Use `docker-compose.override.yml` for local development configuration with:
- Volume mounts for logs
- Local database connections
- Hot reload enabled

### Adding New Services
1. Create service directory under `src/`
2. Create Domain, Application, Infrastructure, and API projects
3. Add to `microservices.sln`
4. Add to `docker-compose.yml`
5. Configure service discovery
6. Add to API Gateway routing

## Monitoring and Observability

All services are instrumented with OpenTelemetry for:
- Distributed tracing
- Metrics collection
- Jaeger integration for trace visualization
- Prometheus for metrics scraping

## Security

- JWT Bearer authentication for identity services
- API Gateway handles authentication validation
- Service-to-service communication secured via message queues
- HTTPS enforced in production

## Scaling

- Horizontal scaling via Docker replicas
- Load balancing via API Gateway
- Kubernetes deployment ready
- Database sharding prepared
