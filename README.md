# NotesMCP

A Model Context Protocol (MCP) server built with C# and .NET that allows AI assistants (such as Claude Desktop) to create, read, update, complete, and delete personal notes stored in a local SQLite database.

## Tech Stack
* **Language & Framework:** C#, .NET, ASP.NET Core
* **Protocol:** Model Context Protocol (MCP) with HTTP transport
* **Database & ORM:** SQLite, Entity Framework Core (Code-First Migrations)
* **Architecture:** Dependency Injection (`IDbContextFactory`), asynchronous I/O

## Features & MCP Tools
* **Add Note:** Create new notes with optional due dates.
* **List Notes:** Retrieve active/uncompleted notes with date-range filtering (`from` / `to`).
* **Complete Note:** Mark tasks as completed by ID.
* **Delete Note:** Remove notes from the database by ID.

## Getting Started

### Prerequisites
* [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.
* An MCP-compatible client (e.g., Claude Desktop).

### Installation & Running
1. Clone the repository:
   ```bash
   git clone https://github.com/PulatYakupov/NotesMCP.git
   cd NotesMCP
   ```
2. Run the server:
   ```bash
   dotnet run
   ```
   *Note: The SQLite database (`notes.db`) and all Entity Framework migrations are applied automatically on startup.*

## Client Configuration (Claude Desktop)
Add the following server configuration to your `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "notes": {
      "url": "http://localhost:5293/sse"
    }
  }
}
```
*(Adjust the port according to your `launchSettings.json` if needed).*