# Event Booking System

A console-based event booking application developed in **C# and .NET 8**, with **Entity Framework Core** and **SQLite** for persistence.

The project models a fan convention booking system and was inspired by the [**Welcome to the Multiverse**](https://www.dreamit-conventions.com/en/event-details/welcome-to-the-multiverse) convention by Dream It Conventions. Its concept of convention passes, invited guests and separately bookable guest experiences was adapted into an object-oriented application, with modifications and adaptations I thought fit the project better and made it universal enough to support other conventions too.

The focus of the project is on **OOP design, separation of responsibilities and extensibility**, rather than implementing a complete commercial booking platform.

## Features

The application provides separate workflows for **Admin** and **Attendee** users.

### Admin
- Create and view conventions
- Add guests to conventions
- Configure access passes
- Configure guest add-ons
- View all orders
- View convention statistic / reports:
  - revenue
  - available capacity
  - most popular guest

### Attendee
- Register and log in
- Browse conventions and guests
- Purchase access passes
- Select guest add-ons
- View personal orders
- Cancel orders

## Booking Model

Each convention can contain multiple guests and access passes.

Three access pass types are implemented:

- **General Pass** – basic single-day admission
- **Standard Pass** – supports single or multi-day admission and bundle pricing (this is the con's business model - not exactly my idea)
- **VIP Pass** – supports single or multi-day admission and bundle pricing, with priority-related benefits

Guests can have separately bookable add-ons such as:

- Photograph
- Autograph
- Meetup
- Send-In

The booking service validates availability and booking rules before confirming an order. For example, a dated add-on cannot be booked if its date is not covered by the selected pass.

Send-In is handled as a special case because it does not require physical convention attendance and can therefore be ordered without an access pass.

## OOP Design

The solution is divided into two projects:

```text
EventBookingSystem
├── EventBookingSystem.Core
│   ├── Models
│   ├── Repositories
│   ├── Services
│   ├── Strategies
│   ├── Data
│   └── Migrations
│
└── EventBookingSystem.Console
    ├── Menus
    ├── Data
    └── Program.cs
```

The **Core** project contains the domain and business logic, while the **Console** project acts as the presentation layer.

The project demonstrates several OOP concepts:

- **Inheritance** – `Admin` and `Attendee` derive from `User`, while General, Standard and VIP passes derive from `AccessPass`.
- **Polymorphism** – different pass types can be handled through their common abstraction while retaining type-specific behavior.
- **Encapsulation** – booking rules and domain behavior are kept outside the console interface.
- **Abstraction** – repositories, services and pricing behavior are represented through interfaces.
- **Composition** – conventions contain guests and passes, guests have add-ons, and orders combine the selected booking components.
- **Strategy Pattern** - pass pricing uses IPricingStrategy to allow implementing different pricing rules, independent from the access pass classes

## Data and Persistence

The application uses **Entity Framework Core with SQLite**.

A generic repository, that entity-specific repositories delegate basic persistance operations to, provides common CRUD operations, while services contain specific querying, as well as application and business logic.

EF Core migrations are automatically applied when the application starts, so the required database structure is automatically created on first run:

```csharp
context.Database.Migrate();
```

## Example Workflow

The included demo scenario is based primarily on **Welcome to the Multiverse**, with guests and convention activities used to demonstrate the booking model. A second convention, **Aniventure Comic Con 2026**, is included to demonstrate that the system is not tied to a single event.

Typical attendee flow:

```text
Browse Convention
      ↓
Select Access Pass
      ↓
Select Guest Add-Ons
      ↓
Booking Validation
      ↓
Order Confirmed
      ↓
View / Cancel Order
```

Capacity is updated when bookings are made and restored when an order is canceled.

## Screenshots

### Attendee Menu
![Attendee Menu](docs/images/attendee-menu.png)

### Browse Conventions
![Conventions](docs/images/conventions.png)

### Access Pass Selection
![Pass Selection](docs/images/pass-selection.png)

### Booking and Add-Ons
![Add-On Booking](docs/images/addon-booking.png)

### Booking Validation
![Booking Validation](docs/images/booking-validation.png)

### Admin Menu
![Admin Menu](docs/images/admin-menu.png)

### Convention Statistics
![Convention Statistics](docs/images/statistics.png)

### Order Overview
![Orders](docs/images/all-orders.png)

## Technologies

- C#
- .NET 8
- Entity Framework Core
- SQLite
- LINQ
- Microsoft Dependency Injection

## Running the Application

Requirements:

- .NET 8 SDK

Clone the repository and run:

```bash
dotnet restore
dotnet run --project EventBookingSystem.Console
```

The SQLite database structure is created automatically using the included EF Core migrations.

The application contains a predefined administrator and demo attendee for testing:

```text
Admin username: admin
Demo attendee username: demo
```

New attendees can also register directly through the application.

> Authentication is intentionally simplified, as the primary focus of the project is object-oriented application design and booking logic.
