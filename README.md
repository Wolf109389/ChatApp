# ChatApp

A cross-platform chat application built with .NET MAUI using the MVVM architecture. The project demonstrates local data persistence with SQLite, dependency injection, asynchronous programming, and a clean separation between UI and business logic.

## Features

- Create chat conversations
- Send and store messages locally
- Automatically display the latest message for each chat
- Human-readable timestamps
- Persistent local storage using SQLite
- MVVM architecture with CommunityToolkit.Mvvm
- Dependency Injection
- Shell navigation

## Technologies

- .NET MAUI
- C#
- CommunityToolkit.Mvvm
- SQLite-net-pcl
- MVVM
- Dependency Injection

## Project Structure

```
ChatApp
│
├── Data
│   └── AppDatabase.cs
├── Models
├── Services
├── ViewModels
├── Views
├── Resources
├── App.xaml
├── AppShell.xaml
└── MauiProgram.cs
```

## Architecture

The project follows the MVVM pattern.

- **Models** represent application data.
- **Views** contain the user interface.
- **ViewModels** manage presentation logic and data binding.
- **Services** handle business logic and database operations.
- **AppDatabase** manages the SQLite connection and database initialization.

## Data Storage

The application stores all chats and messages locally using SQLite.

Database tables:

- Chat
- Message

The database is created automatically on the first application launch.

## Getting Started

### Requirements

- Visual Studio 2022 or later
- .NET 9 SDK
- .NET MAUI workload

### Run the project

```bash
git clone https://github.com/yourusername/ChatApp.git
```

Open the solution in Visual Studio and run the application.

## Current Functionality

- Local chat management
- Local message history
- Automatic loading of conversations
- Automatic loading of messages
- Automatic update of the latest message preview
- Automatic database creation

## Future Improvements

- Delete chats
- Rename chats
- Search chats
- Real-time messaging (SignalR / WebSockets)
- Message status indicators
- User profiles
- Cloud synchronization

## License

This project is licensed under the MIT License.
