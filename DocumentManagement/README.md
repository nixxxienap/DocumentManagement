# Document Management System

A modern Blazor-based document management application built with .NET 10, MySQL, and MudBlazor.

## Features

- **Document Management**: Upload, view, download, and manage documents
- **Categories**: Organize documents into hierarchical categories
- **Document Types**: Define and manage different document types (PDF, Word, Excel, etc.)
- **User Management**: Create and manage user accounts with password hashing
- **Dashboard**: Overview of system statistics and recent documents
- **Search & Filter**: Powerful search and filtering capabilities
- **Modern UI**: Beautiful, responsive interface using MudBlazor components

## Tech Stack

- **.NET 10** - Latest .NET framework
- **Blazor Server** - Interactive web UI
- **MySQL 8.0** - Database backend
- **Entity Framework Core 9** - ORM
- **MudBlazor 9.4** - UI Component Library
- **BCrypt.Net** - Password hashing

## Prerequisites

Before running this application, ensure you have the following installed:

1. **.NET 10 SDK** - Download from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)
2. **MySQL Server 8.0+** - Download from [https://dev.mysql.com/downloads/mysql/](https://dev.mysql.com/downloads/mysql/)
3. **MySQL Workbench** (optional) - For database management

## Database Setup

### Option 1: Using MySQL Workbench (Recommended)

1. Open MySQL Workbench and connect to your MySQL server
2. Create a new database named `DocumentManagement`:
   ```sql
   CREATE DATABASE DocumentManagement;
   ```
3. Create a MySQL user (or use existing root user):
   ```sql
   CREATE USER 'docuser'@'localhost' IDENTIFIED BY 'your_password';
   GRANT ALL PRIVILEGES ON DocumentManagement.* TO 'docuser'@'localhost';
   FLUSH PRIVILEGES;
   ```

### Option 2: Using MySQL Command Line

```bash
mysql -u root -p
```

Then run:
```sql
CREATE DATABASE DocumentManagement;
CREATE USER 'docuser'@'localhost' IDENTIFIED BY 'your_password';
GRANT ALL PRIVILEGES ON DocumentManagement.* TO 'docuser'@'localhost';
FLUSH PRIVILEGES;
EXIT;
```

## Configuration

1. Open `appsettings.json` in the project root
2. Update the connection string to match your MySQL credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DocumentManagement;User=docuser;Password=your_password;Port=3306;"
  }
}
```

**Note**: Replace `docuser` and `your_password` with your actual MySQL username and password.

## Installation & Setup

1. **Restore NuGet packages**:
   ```bash
   dotnet restore
   ```

2. **Build the project**:
   ```bash
   dotnet build
   ```

3. **Run database migrations** (optional - auto-seeded on first run):
   ```bash
   dotnet ef database update
   ```

   If you don't have EF Core tools installed:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

## Running the Application

### Development Mode

Run the application using the .NET CLI:

```bash
dotnet run
```

Or using Visual Studio / Visual Studio Code:
- Press **F5** or click the **Run** button

The application will start at: `https://localhost:5001` or `http://localhost:5000`

### Production Mode

1. Publish the application:
   ```bash
   dotnet publish -c Release
   ```

2. Navigate to the published directory and run:
   ```bash
   cd bin/Release/net10.0/publish
   dotnet DocumentManagement.dll
   ```

## Default Seed Data

On first run, the application automatically seeds the database with:

### Document Types
- PDF
- Word
- Excel
- PowerPoint
- Text
- Image

### Categories
- Contracts
- Reports
- Invoices
- Policies
- Marketing

### Users
| Username | Email | Password |
|----------|-------|----------|
| admin | admin@example.com | admin123 |
| john.doe | john@example.com | password123 |
| jane.smith | jane@example.com | password123 |

**Important**: Change default passwords in production!

## Project Structure

```
DocumentManagement/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   └── NavMenu.razor
│   ├── Pages/
│   │   ├── Categories/
│   │   ├── Documents/
│   │   ├── DocumentTypes/
│   │   ├── Users/
│   │   ├── Dashboard.razor
│   │   └── Counter.razor
│   ├── App.razor
│   └── Routes.razor
├── Features/
│   ├── Data/
│   │   ├── Models/
│   │   └── AppDbContext.cs
│   ├── Helpers/
│   │   └── DbInitializer.cs
│   ├── Repositories/
│   │   ├── Interfaces/
│   │   └── Implementations/
│   └── Services/
│       ├── Interfaces/
│       └── Implementations/
├── Migrations/
├── wwwroot/
├── Program.cs
├── appsettings.json
└── DocumentManagement.csproj
```

## Usage

### Managing Documents

1. Navigate to **Documents** from the sidebar
2. Click **Upload Document** to add new documents
3. Use the search bar to filter documents
4. Click the download icon to download files
5. Click the delete icon to remove documents

### Managing Categories

1. Navigate to **Categories** from the sidebar
2. Click **Create Category** to add new categories
3. Categories can be hierarchical (parent/child relationships)
4. Edit or delete categories using the action buttons

### Managing Document Types

1. Navigate to **Document Types** from the sidebar
2. Click **Create Document Type** to add new types
3. Define icons and colors for visual identification
4. Edit or delete document types as needed

### Managing Users

1. Navigate to **Users** from the sidebar
2. Click **Create User** to add new users
3. Set username, email, and password
4. Activate/deactivate users using the toggle
5. Edit user details or delete users

## Troubleshooting

### Database Connection Issues

If you encounter database connection errors:

1. Verify MySQL server is running:
   ```bash
   # Windows
   net start MySQL80
   
   # Linux/Mac
   sudo systemctl start mysql
   ```

2. Check connection string in `appsettings.json`

3. Test connection using MySQL Workbench

### Port Already in Use

If port 5000/5001 is already in use:

1. Modify `Properties/launchSettings.json` to use different ports
2. Or stop the process using the port:
   ```bash
   # Windows
   netstat -ano | findstr :5000
   taskkill /PID <PID> /F
   
   # Linux/Mac
   lsof -ti:5000 | xargs kill -9
   ```

### Migration Issues

If migrations fail:

1. Delete the `Migrations` folder
2. Create a new migration:
   ```bash
   dotnet ef migrations add InitialCreate
   ```
3. Apply the migration:
   ```bash
   dotnet ef database update
   ```

## Development Tips

- **Hot Reload**: Changes to .razor files are automatically reflected in the browser
- **Database Changes**: Use EF Core migrations for schema changes
- **Logging**: Check the console for detailed error messages
- **Debugging**: Use Visual Studio's debugger or attach to process

## Security Considerations

For production deployment:

1. **Change default passwords** immediately
2. **Use strong MySQL passwords**
3. **Enable HTTPS** in production
4. **Implement authentication/authorization** (currently not implemented)
5. **Validate file uploads** (size, type, content)
6. **Use environment variables** for sensitive data
7. **Enable CORS** if needed for API access
8. **Regular database backups**

## License

This project is provided as-is for educational and development purposes.

## Support

For issues or questions, please refer to the official documentation:
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Blazor Documentation](https://docs.microsoft.com/aspnet/core/blazor/)
- [MudBlazor Documentation](https://mudblazor.com/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
