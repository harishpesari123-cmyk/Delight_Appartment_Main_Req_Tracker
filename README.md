# Delight Apartment Tracker

## Overview
The Delight Apartment Tracker is a web application designed to manage apartment requests efficiently. It provides a RESTful API for creating, retrieving, updating, and deleting apartment requests.

## Project Structure
The project is organized into three main layers:
- **API Layer**: Contains the web API that handles HTTP requests.
- **Core Layer**: Contains the business logic and data models.
- **Infrastructure Layer**: Contains data access logic and repository implementations.

## Getting Started

### Prerequisites
- .NET SDK (version 6.0 or later)
- A suitable database (e.g., SQL Server, SQLite)

### Installation
1. Clone the repository:
   ```
   git clone https://github.com/harishpesari123-cmyk/Delight_Appartment_Main_Req_Tracker.git
   ```
2. Navigate to the project directory:
   ```
   cd Delight_Appartment_Tracker
   ```
3. Restore the dependencies:
   ```
   dotnet restore
   ```

### Running the Application
1. Navigate to the API project:
   ```
   cd src/DelightAppartment.Api
   ```
2. Run the application:
   ```
   dotnet run
   ```
3. The API will be available at `http://localhost:5000` (or the port specified in `launchSettings.json`).

## API Endpoints
- **POST /api/apartmentrequests**: Create a new apartment request.
- **GET /api/apartmentrequests/{id}**: Retrieve an apartment request by ID.
- **GET /api/apartmentrequests**: Retrieve all apartment requests.
- **PUT /api/apartmentrequests/{id}**: Update an existing apartment request.
- **DELETE /api/apartmentrequests/{id}**: Delete an apartment request.

## Testing
To run the unit tests, navigate to the tests directory and execute:
```
cd tests/DelightAppartment.Tests
dotnet test
```

## Contributing
Contributions are welcome! Please open an issue or submit a pull request for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for details.