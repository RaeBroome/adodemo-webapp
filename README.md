# adodemo WebApp

A modern .NET 8 web application demonstrating authentication patterns.

## Features

- User registration and login
- Password reset functionality
- JWT-based authentication
- RESTful API design
- Swagger/OpenAPI documentation

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code

### Running Locally

`ash
cd src/adodemo.WebApp.Api
dotnet run
`

Navigate to https://localhost:5001/swagger to view the API documentation.

### Running Tests

`ash
dotnet test
`

## Project Structure

`
├── src/
│   └── adodemo.WebApp.Api/     # Main API project
│       ├── Controllers/         # API controllers
│       ├── Models/             # Data models
│       └── Services/           # Business logic
├── tests/
│   └── adodemo.WebApp.Api.Tests/  # Unit tests
└── .azure-pipelines/           # CI/CD pipelines
`

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /api/auth/login | User login |
| POST | /api/auth/register | User registration |
| POST | /api/auth/password-reset | Request password reset |
| GET | /api/users | List all users |
| GET | /api/users/{id} | Get user by ID |
| GET | /api/health | Health check |

## Contributing

1. Create a feature branch from develop
2. Make your changes
3. Submit a pull request

## License

Copyright © adodemo Ltd. All rights reserved.
