# Writing Sessions Data API

This is an API project written in ASP.NET for recording and storing writing session-related data (such as session date, words written, words per minute, etc.)
This is a companion project to my writing-logs-cli project, which records sessions locally and then posts them to this API.

## Features

Major endpoints:
* Sessions: the main feature of the API, stores data related to a writing session
* Projects and Scenes: scenes provides a way to track which scene was worked on in a session, as well as some related functionality, such as showing a "plotter" that shows progress through a novel based on a target word count 
* Goals: the API also allows one to set and track word count goals for a specified time-frame.

## Prerequisites

As the API is not yet hosted, the only way to run it is to clone it and run it locally:

* dotnet sdk
* ef core installed via 'dotnet tools'
* Postgresql server

## Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/alkandrana/WritingSessionsAspApi.git
   cd WritingSessionsAspApi/WritingSessionsAspApi/
   ```

2. Database setup:
   The API is currently configured to use the postgresql DBMS. The current configuration of the Program.cs file expects a connection string in an appsettings.Development.json file following this format:
   ```
   Host=localhost;Port=5432;Database=<database_name>;Username=<your_username>;Password=<your_password>
   ```
   - Initialize the database:
   ```bash
     dotnet ef database update
   ```
## Usage

Start the server:

```bash
  dotnet run
```

## Configuration (Optional)

  Data stored in the database is separated into user accounts. The [accompanying cli project](https://github.com/alkandrana/writing-logs-cli) is configured to handle access tokens automatically, but if you want to test the API using curl requests or similar, you will first need to create a user account.
  Start the server and go to the swagger documentation for full details on all endpoints: http://localhost:5088/swagger/index.html
  
## Contributing

As this is a personal project, contributions are not currently being accepted. If you have a suggestion for improving the project, however, feel free to start a discussion by opening an issue.

## License

Distributed under the MIT License. See `LICENSE` for more information.
