# Digital Wallet

## Features

- Send and receive money.
- Receive transactions through bank webhooks (simulation with api request).
- Support multiple bank transaction formats.
- Process multiple transactions within a single webhook request.
- Prevent duplicate transaction processing.
- Support background transaction processing.

## Technologies

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Hangfire
- Sparche(for transaction format parsing)

## Architecture

- **Domain:** Contains core entities and business rules.
- **Application:** Contains business logic, interfaces, and use cases.
- **Presistance:** Handles database access and repositories.
- **API:** Handles incoming HTTP requests.

## Incoming Transaction Flow (Reciving)

1. The bank sends a webhook request.
2. The application stores the incoming webhook transactions.
3. A background job retrieves pending webhook requests.
4. The appropriate bank parser processes the transactions.
5. Duplicate transactions are detected.
6. Valid transactions are associated with the corresponding user and stored.

## Transfer Transaction Flow (Sending Money)

1. The user submits a money transfer request.
2. The application validates the request data.
3. The application verifies that the sender account belongs to the authenticated user.(not implemented)
4. The application checks whether the sender has sufficient balance.
5. A unique transaction reference is generated.
6. The transfer request is converted into the XML format.

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server

### Installation

1. Clone the repository.
2. Configure the database connection string.
3. Restore NuGet packages.
4. Apply database migrations.
5. Run the application.

## Configuration

Configure the following settings before running the application:

- Database connection string.
- Background job settings.

## Assumptions
Digital Wallet is just way to access bank to receiving and sending money (for now)

## Future Improvements
- Implement Authentication and Authorization using jwt.
- Improve bank integration extensibility by implementing a separate transaction parser for each bank
  and introducing a resolver to dynamically select the appropriate parser based on the bank code.
