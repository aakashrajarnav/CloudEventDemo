# CloudEvent Publisher

A .NET console application that publishes CloudEvents to RabbitMQ using Dapr's pub/sub component.

## Overview

This application demonstrates how to send CloudEvents with custom data (JSON or XML) to a RabbitMQ message broker via Dapr. The data is preserved exactly as-is, without any Unicode escaping or modification.

## Features

- Sends CloudEvents in structured JSON format
- Supports custom data payloads (JSON, XML, etc.)
- Preserves special characters and Unicode in data
- Integrates with Dapr for pub/sub messaging
- Uses RabbitMQ as the message broker

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Dapr CLI](https://docs.dapr.io/getting-started/install-dapr-cli/)
- [RabbitMQ](https://www.rabbitmq.com/download.html) (running on localhost:5672)
- VS Code (for debugging)

## Setup

1. **Install Dapr**:
   ```bash
   dapr init
   ```

2. **Start RabbitMQ**:
   Ensure RabbitMQ is running on `localhost:5672`. You can use Docker:
   ```bash
   docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:management
   ```

3. **Configure Dapr Component**:
   The `pubsub.yml` file defines the RabbitMQ pub/sub component. Place it in your Dapr components directory (e.g., `~/.dapr/components/demo/pubsub.yml`).

4. **Build the Project**:
   ```bash
   dotnet build
   ```

## Usage

### Running the Application

The project includes two versions:

1. **SendCloudEvent.cs** (Default): Uses raw payload with metadata in query parameters (no serialization).
2. **SendCloudEventSerialized.cs**: Uses structured CloudEvent JSON serialization.

To switch between them, edit `CloudEvent.csproj` and change `<StartupObject>` to `CloudEvent.SendCloudEventSerialized`.

Run with Dapr:
```bash
dapr run --app-port 8080 --app-protocol http --dapr-http-port 3500 --resources-path ~/.dapr/components/demo -- dotnet run --project CloudEvent.csproj
```

### Viewing Messages in RabbitMQ

- For **SendCloudEvent.cs**: The message is the raw data (e.g., JSON string).
- For **SendCloudEventSerialized.cs**: The message is the full CloudEvent JSON with metadata.

Open RabbitMQ Management UI at http://localhost:15672 (default login: guest/guest) and check the `orders` queue.

### Modifying Data

Edit `SendCloudEvent.cs` to change the `orderData` variable:
- For JSON: `var orderData = "{\"key\": \"value\"}";`
- For XML: `var orderData = "<xml>...</xml>";`

## Debugging

Use the provided VS Code configuration:

1. Open in VS Code
2. Go to Run and Debug (Ctrl+Shift+D)
3. Select "Debug with Dapr"
4. Set breakpoints in `SendCloudEvent.cs`
5. Press F5 to start debugging

The `.vscode/tasks.json` runs Dapr in the background, and `launch.json` attaches the debugger to your app.

## Project Structure

- `SendCloudEvent.cs`: Main application (raw payload, no serialization)
- `SendCloudEventSerialized.cs`: Alternative with CloudEvent JSON serialization
- `CloudEvent.csproj`: Project file (set StartupObject to choose which Main to run)
- `pubsub.yml`: Dapr pub/sub component configuration
- `.vscode/`: VS Code debug configurations
- `README.md`: This file

## Configuration

### Dapr Component (pubsub.yml)

```yaml
apiVersion: dapr.io/v1alpha1
kind: Component
metadata:
  name: rabbitmq-pubsub
spec:
  type: pubsub.rabbitmq
  version: v1
  metadata:
  - name: host
    value: amqp://localhost:5672
  - name: durable
    value: false
  - name: deletedWhenUnused
    value: false
  - name: autoAck
    value: false
  - name: reconnectWait
    value: 0
  - name: concurrencyMode
    value: parallel
```

### CloudEvent Structure

The application sends CloudEvents with the following attributes:
- `specversion`: "1.0"
- `source`: "/myapp/orders"
- `id`: Generated GUID
- `time`: Current UTC time
- `datacontenttype`: "application/json" or "application/xml"
- `data`: Your custom payload
- `corelationid`: Generated GUID

## Troubleshooting

- **App fails to start**: Ensure Dapr is installed and RabbitMQ is running.
- **No messages in RabbitMQ**: Check if the queue exists and is bound to the exchange.
- **Serialization issues**: The code uses `UnsafeRelaxedJsonEscaping` to preserve data without escaping.
- **Debugging not working**: Ensure the `.vscode` files are in the workspace root.

## License

This project is for demonstration purposes.