# NestSpace Backend

> Backend of the **NestSpace** collaborative workspace platform.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp)](https://learn.microsoft.com/dotnet/csharp/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql)](https://www.postgresql.org/)
[![MongoDB](https://img.shields.io/badge/MongoDB-7-47A248?logo=mongodb)](https://www.mongodb.com/)
[![RabbitMQ](https://img.shields.io/badge/RabbitMQ-Message_Broker-FF6600?logo=rabbitmq)](https://www.rabbitmq.com/)
[![Docker](https://img.shields.io/badge/Docker-Containerized-2496ED?logo=docker)](https://www.docker.com/)

Backend repository of **NestSpace** — a collaborative workspace platform designed to simplify planning, organization, and communication within academic groups. The system combines scheduling, task management, notes, file sharing, and real-time messaging into a single platform while remaining flexible enough for project teams, organizations, and other collaborative communities.

This project was developed as part of my **Bachelor's Qualification Thesis** in Software Engineering at **Lviv Polytechnic National University**.

---

# 🌍 Languages

- 🇬🇧 English
- 🇺🇦 Українська (нижче)

---

# 🇬🇧 English

## Overview

NestSpace is built around the concept of **Spaces** — isolated collaborative workspaces where members can organize schedules, manage tasks, exchange files, communicate in real time, and coordinate everyday activities.

Unlike traditional Learning Management Systems (LMS), NestSpace focuses on collaboration between group members rather than teacher–student interaction. It integrates several commonly separated tools into one unified environment.

## Key Features

### User Management

- JWT authentication
- Google OAuth authentication
- User profiles
- Secure authorization

### Workspace Management

- Personal workspaces
- Shared workspaces
- Member invitations
- Workspace customization

### Role-Based Access Control

- Custom roles
- Configurable permissions
- Multiple roles per member
- Flexible access management

### Scheduling

- Weekly schedules
- Bi-weekly schedules
- Numerator / Denominator academic cycle
- Custom recurring events
- One-time calendar events

### Task Management

- Shared task lists
- Deadlines
- Status tracking
- Kanban board
- Categories & tags

### Notes & Files

- Markdown notes
- File attachments
- Shared study materials

### Communication

- Workspace chats
- Real-time messaging
- Notifications
- Activity logs

---

# Architecture

NestSpace Backend follows a **microservices architecture**, where every service is responsible for its own business domain.

```text

                            Angular Frontend
                                    │
                                    ▼
                            Ocelot API Gateway
                                    │
            ┌───────────────────────┼───────────────────────┐
            │                       │                       │
            ▼                       ▼                       ▼
        UserSpaceService      EventScheduleService     ChatNotifyService
          │           │          │            │            │         │ 
          │           ▼          │            ▼            │         ▼
          │        PostgreSQL    │         PostgreSQL      │       MongoDB
          │                      │                         │
          └────────────── RabbitMQ (async messaging) ──────┘

```

### API Gateway

Acts as the single entry point for the frontend application and routes requests to the appropriate microservice.

### UserSpaceService

Responsible for:

- Authentication
- User accounts
- Workspaces
- Members
- Roles & permissions
- Notes
- Files
- Activity logs

### EventScheduleService

Responsible for:

- Academic schedules
- Calendar
- Events
- Tasks
- Categories
- Tags

### ChatNotifyService

Responsible for:

- Chats
- Messages
- Notifications
- SignalR hubs
- Real-time communication

---

# Design Principles

The backend was designed according to the following principles:

- Domain-driven microservices
- Separation of concerns
- Event-driven architecture
- Stateless services
- JWT-based authentication
- Role-Based Access Control (RBAC)
- Real-time communication using SignalR
- Containerized deployment with Docker

---

# Technology Stack

## Backend

- ASP.NET Core (.NET 8)
- C#
- Entity Framework Core

## Databases

- PostgreSQL
- MongoDB

## Communication

- REST API
- RabbitMQ
- SignalR
- WebSockets

## Infrastructure

- Docker
- Docker Compose
- Ocelot API Gateway

## Authentication

- JWT
- Google OAuth
- Microsoft OAuth

---

# Project Structure

```text
NestSpace-Backend
│
├── ApiGateway/                 # Ocelot API Gateway
│
├── UserSpaceService/           # Users, Workspaces, Roles, Files
│
├── EventScheduleService/       # Schedules, Calendar, Tasks
│
├── ChatNotifyService/          # Chats, Notifications, SignalR
│
├── Shared/                     # Shared contracts & libraries
│
└── docker-compose.yml
```

---

# Data Storage

NestSpace uses a **polyglot persistence** approach by combining relational and document-oriented databases.

| Database | Purpose |
|-----------|---------|
| PostgreSQL | Users, workspaces, schedules, tasks, roles, permissions, notes |
| MongoDB | Chat messages, notifications and other document-oriented data |

This approach allows each service to use the database technology best suited to its workload.

---

# Service Communication

The backend combines synchronous and asynchronous communication mechanisms.

| Technology | Purpose |
|------------|---------|
| REST API | Client-server communication |
| RabbitMQ | Asynchronous communication between microservices |
| SignalR | Real-time messaging |
| JWT | Authentication & Authorization |

RabbitMQ is used to publish and consume domain events between services, while SignalR enables instant updates for chats and notifications.

---

# Related Repository

Frontend:

https://github.com/O-Razik/NestSpace-Frontend

---

## License

This project is provided for educational and portfolio purposes only.

---

# 🇺🇦 Українська

## Опис

**NestSpace Backend** — серверна частина платформи **NestSpace**, призначеної для організації спільної роботи академічних груп та інших спільнот.

Система побудована навколо концепції **просторів (Spaces)** — ізольованих робочих середовищ, у яких користувачі можуть спільно керувати розкладом, завданнями, нотатками, файлами та спілкуванням у режимі реального часу.

На відміну від традиційних LMS, NestSpace орієнтований не на взаємодію *викладач → студент*, а на горизонтальну співпрацю між учасниками групи.

Проєкт розроблено в рамках **бакалаврської кваліфікаційної роботи** за спеціальністю **Інженерія програмного забезпечення** у **Національному університеті "Львівська політехніка"**.

---

# Основні можливості

### Користувачі

- JWT-автентифікація
- Вхід через Google
- Керування профілем
- Безпечна авторизація

### Простори

- Особисті простори
- Групові простори
- Запрошення учасників
- Налаштування простору

### Ролі та дозволи

- Власні ролі
- Гнучка система дозволів
- Кілька ролей для одного користувача
- RBAC

### Розклад

- Щотижневий розклад
- Двотижневий розклад
- Підтримка циклу **чисельник / знаменник**
- Повторювані події
- Одноразові події календаря

### Завдання

- Групові завдання
- Дедлайни
- Відстеження статусу
- Kanban-дошка
- Категорії та теги

### Нотатки та файли

- Markdown-нотатки
- Вкладення файлів
- Спільні навчальні матеріали

### Комунікація

- Групові чати
- Повідомлення в реальному часі
- Сповіщення
- Журнал активності

---

# Архітектура

NestSpace використовує **мікросервісну архітектуру**, у якій кожен сервіс відповідає за окрему бізнес-область.


```text

                            Angular Frontend
                                    │
                                    ▼
                            Ocelot API Gateway
                                    │
            ┌───────────────────────┼───────────────────────┐
            │                       │                       │
            ▼                       ▼                       ▼
        UserSpaceService      EventScheduleService     ChatNotifyService
          │           │          │            │            │         │ 
          │           ▼          │            ▼            │         ▼
          │        PostgreSQL    │         PostgreSQL      │       MongoDB
          │                      │                         │
          └────────────── RabbitMQ (async messaging) ──────┘

```

### API Gateway

Єдина точка входу для клієнтського застосунку, яка маршрутизує всі запити до відповідних мікросервісів.

### UserSpaceService

Відповідає за:

- автентифікацію;
- користувачів;
- простори;
- учасників;
- ролі та дозволи;
- нотатки;
- файли;
- журнал активності.

### EventScheduleService

Відповідає за:

- розклад;
- календар;
- події;
- завдання;
- категорії;
- теги.

### ChatNotifyService

Відповідає за:

- чати;
- повідомлення;
- сповіщення;
- SignalR;
- взаємодію в режимі реального часу.

---

# Принципи проєктування

При розробці серверної частини використовувалися такі принципи:

- мікросервісна архітектура;
- розділення відповідальності (Separation of Concerns);
- подієво-орієнтована взаємодія;
- Stateless-сервіси;
- JWT-автентифікація;
- Role-Based Access Control (RBAC);
- SignalR для комунікації в реальному часі;
- контейнеризація за допомогою Docker.

---

# Технологічний стек

### Backend

- ASP.NET Core (.NET 8)
- C#
- Entity Framework Core

### Бази даних

- PostgreSQL
- MongoDB

### Комунікація

- REST API
- RabbitMQ
- SignalR
- WebSockets

### Інфраструктура

- Docker
- Docker Compose
- Ocelot API Gateway

### Автентифікація

- JWT
- Google OAuth
- Microsoft OAuth

---

# Структура проєкту

```text
NestSpace-Backend
│
├── ApiGateway/
├── UserSpaceService/
├── EventScheduleService/
├── ChatNotifyService/
├── Shared/
└── docker-compose.yml
```

---

## Репозиторій Frontend

https://github.com/O-Razik/NestSpace-Frontend

## Ліцензія

Проєкт створений для навчальних та демонстраційних цілей.
