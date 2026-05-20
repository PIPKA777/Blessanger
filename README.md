[README.md](https://github.com/user-attachments/files/28063173/README.md)
# ✦ Blessanger

> A blessed real-time messenger — Blazor Server + SignalR + EF Core

---

## 🚀 Quick Start (без Docker)

### Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git

### Запуск

```bash
# 1. Перейти в папку проекта
cd Blessanger/Blessanger.Web

# 2. Восстановить зависимости
dotnet restore

# 3. Применить миграции и запустить
dotnet run
```

Приложение запустится на **https://localhost:5001** и **http://localhost:5000**.

### Демо-аккаунты (создаются автоматически)

| Username | Password    |
|----------|-------------|
| alice    | password123 |
| bob      | password123 |

---

## 🐳 Запуск через Docker

```bash
# Из корня репозитория (где лежит docker-compose.yml)
docker-compose up --build
```

Приложение будет доступно на **http://localhost:8080**.

---

## 🏗️ Архитектура

```
Blessanger/
├── Blessanger.Web/                  # Основной Blazor Server проект
│   ├── Components/
│   │   ├── App.razor                # HTML shell
│   │   ├── Routes.razor             # Роутинг с авторизацией
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor     # Основной layout (sidebar)
│   │   │   └── AuthLayout.razor     # Layout для login/register
│   │   ├── Pages/
│   │   │   ├── Home.razor           # Список чатов + окно чата
│   │   │   ├── Login.razor          # Страница входа
│   │   │   ├── Register.razor       # Регистрация
│   │   │   ├── Contacts.razor       # Поиск пользователей
│   │   │   └── Settings.razor       # Настройки профиля
│   │   └── Shared/
│   │       ├── ChatWindow.razor     # Компонент чата с SignalR
│   │       └── RedirectToLogin.razor
│   ├── Data/
│   │   ├── ApplicationDbContext.cs  # EF Core DbContext (Fluent API)
│   │   ├── Entities/
│   │   │   ├── AppUser.cs           # Пользователь (extends Identity)
│   │   │   ├── Chat.cs              # Чат (прямой / группа)
│   │   │   ├── ChatParticipant.cs   # N:N связь User-Chat
│   │   │   ├── Message.cs           # Сообщение (с реплаями)
│   │   │   └── Contact.cs           # Контакты + реакции
│   │   └── Migrations/              # EF Core миграции
│   ├── Services/
│   │   ├── ChatService.cs           # Бизнес-логика чатов
│   │   ├── UserService.cs           # Бизнес-логика пользователей
│   │   └── ValidationModels.cs      # FluentValidation
│   ├── Hubs/
│   │   └── ChatHub.cs               # SignalR Hub
│   └── wwwroot/
│       ├── css/app.css              # Все стили (dark theme)
│       └── js/chat.js               # JS helpers
├── Blessanger.Tests/                # xUnit тесты
├── Dockerfile                       # Multi-stage build
├── docker-compose.yml
└── README.md
```

---

## ⚙️ Технологии

| Технология | Версия | Назначение |
|---|---|---|
| .NET / ASP.NET Core | 8.0 | Runtime + Web |
| Blazor Server | 8.0 | UI (Razor Components) |
| SignalR | 8.0 | Real-time messaging |
| Entity Framework Core | 8.0 | ORM (Code First) |
| SQLite | — | База данных |
| ASP.NET Core Identity | 8.0 | Аутентификация |
| FluentValidation | 11.x | Валидация форм |
| xUnit + Moq | — | Тестирование |

---

## 🗄️ Модель данных

### Отношения

- **AppUser ↔ Chat** — N:N через `ChatParticipant`
- **Chat → Message** — 1:N
- **AppUser → Message** (Sender) — 1:N
- **Message → Message** (ReplyTo) — self-reference 1:N
- **Message → MessageReaction** — 1:N
- **AppUser ↔ AppUser** — N:N через `Contact`

---

## ✨ Функции

- 🔐 Регистрация и вход (Identity)
- 💬 Прямые и групповые чаты
- ⚡ Real-time сообщения (SignalR)
- 💡 Индикатор печати
- ↩️ Reply на сообщения
- ✏️ Редактирование сообщений
- 🗑️ Удаление (soft delete)
- 👥 Поиск пользователей
- ⚙️ Настройки профиля
- 🟢 Online-статус
- 🔢 Счётчик непрочитанных
- 📱 Dark theme дизайн (Telegram-style)

---

## 🧪 Тесты

```bash
cd Blessanger.Tests
dotnet test
```

---

## 📋 Миграции вручную

```bash
cd Blessanger.Web
dotnet ef migrations add <MigrationName>
dotnet ef database update
```
