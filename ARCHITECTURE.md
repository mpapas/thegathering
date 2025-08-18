# The Gathering Architecture

## Overview
The Gathering is an ASP.NET MVC web application built on .NET 8. It enables friends within a social circle to create, manage, and attend in-person events.

## High-Level Architecture
- **UI Layer:** Razor views served by ASP.NET MVC controllers.
- **Application Layer:** Controllers coordinate user requests, invoke services, and return views or JSON.
- **Domain Layer:** Core models representing users, events, and attendance.
- **Data Layer:** Entity Framework Core with SQL Server database for persistence.
- **Authentication:** ASP.NET Identity for account management and login sessions.

## Key Features
### Public
- View anonymized statistics about events.
- Create an account or log into an existing account.

### Authenticated Users
- Create, modify, or cancel events they own.
- Sign out of their account.
- View the attendee list for their events.
- Sign up to attend events created by other users.

## Core Models
- **User:** Represents a registered individual. Managed through ASP.NET Identity.
- **Event:** Contains details such as title, description, location, scheduled time, and owner.
- **Attendance:** Links users to events they plan to attend.

## Future Considerations
- Email notifications for event updates.
- Calendar integration.
- Social sharing capabilities.

