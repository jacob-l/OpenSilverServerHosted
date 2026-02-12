# OpenSilver Server Hosted Example

This project demonstrates how to use **OpenSilver** as a frontend for an existing ASP.NET Core server application, following the **Hosted Blazor WebAssembly** deployment model.

## 📋 Overview

OpenSilver is an open-source reimplementation of WPF/Silverlight that runs in modern browsers via WebAssembly. This example shows how to integrate an OpenSilver XAML-based frontend with an ASP.NET Core backend API, sharing data models between client and server.

### Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        ASP.NET Core Server                      │
│                  (OpenSilverServerHosted.Server)                │
│                                                                 │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐  │
│  │  Static Files   │  │   API           │  │   Razor Pages   │  │
│  │  (wwwroot)      │  │   Controllers   │  │   (Error page)  │  │
│  └────────┬────────┘  └────────┬────────┘  └─────────────────┘  │
│           │                    │                                │
│           │  Serves OpenSilver │  Returns JSON                  │
│           │  WebAssembly App   │  (WeatherForecast)             │
│           ▼                    ▼                                │
└─────────────────────────────────────────────────────────────────┘
                    │                    ▲
                    │                    │
         Downloads  │                    │  HTTP API calls
         WASM app   │                    │  (GET /WeatherForecast)
                    ▼                    │
┌─────────────────────────────────────────────────────────────────┐
│                          Browser                                │
│  ┌───────────────────────────────────────────────────────────┐  │
│  │              OpenSilver XAML Application                  │  │
│  │               (OpenSilverApp.Browser)                     │  │
│  │                                                           │  │
│  │  ┌─────────────────┐  ┌────────────────────────────────┐  │  │
│  │  │  WeatherService │  │      MainPage.xaml             │  │  │
│  │  │  (HttpClient)   │──│  (DataGrid displaying data)    │  │  │
│  │  └─────────────────┘  └────────────────────────────────┘  │  │
│  └───────────────────────────────────────────────────────────┘  │
│                                                                 │
│  ┌───────────────────────────────────────────────────────────┐  │
│  │               Shared Library                              │  │
│  │         (OpenSilverServerHosted.Shared)                   │  │
│  │              WeatherForecast.cs                           │  │
│  └───────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
```

## 🏗️ Solution Structure

```
OpenSilverServerHosted/
├── Server/                                    # ASP.NET Core Host Server
│   ├── Controllers/
│   │   └── WeatherForecastController.cs      # REST API endpoint
│   ├── Pages/
│   │   └── Error.cshtml                      # Error handling page
│   ├── Program.cs                            # Server startup & middleware
│   └── OpenSilverServerHosted.Server.csproj
│
├── Shared/                                    # Shared Library (Client & Server)
│   ├── WeatherForecast.cs                    # Shared data model
│   └── OpenSilverServerHosted.Shared.csproj
│
├── OpenSilverApp/                            # OpenSilver Frontend
│   ├── OpenSilverApp/                        # Core XAML Application
│   │   ├── App.xaml                          # Application definition
│   │   ├── App.xaml.cs                       # Application startup logic
│   │   ├── MainPage.xaml                     # Main UI page (XAML)
│   │   ├── MainPage.xaml.cs                  # Code-behind
│   │   ├── Services/
│   │   │   └── WeatherService.cs             # HTTP client for API calls
│   │   └── OpenSilverApp.csproj
│   │
│   └── OpenSilverApp.Browser/                # Browser/WebAssembly Host
│       ├── Program.cs                        # WebAssembly entry point
│       ├── wwwroot/
│       │   └── index.html                    # HTML host page
│       └── OpenSilverApp.Browser.csproj
│
└── OpenSilverServerHosted.sln                # Solution file
```

## 🔧 Project Dependencies

| Project | References | Purpose |
|---------|------------|---------|
| **Server** | Browser, Shared | Hosts the WebAssembly app and API |
| **OpenSilverApp** | Shared | Core XAML application logic |
| **OpenSilverApp.Browser** | OpenSilverApp | WebAssembly runtime host |
| **Shared** | None | Common data models |

## 🚀 How It Works

### 1. Hosted Blazor WebAssembly Pattern

The **Hosted Blazor WebAssembly** model means the ASP.NET Core server:
- **Hosts** the OpenSilver WebAssembly application as static files
- **Serves** the API endpoints that the client consumes
- **Shares** data models between client and server projects

This is different from a standalone WebAssembly app because everything runs from a single server.

### 2. Server Configuration

The server's `Program.cs` configures the middleware pipeline:

```csharp
// Enable WebAssembly debugging in development
app.UseWebAssemblyDebugging();

// Serve the Blazor/OpenSilver WebAssembly files
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

// Map API controllers
app.MapControllers();

// Fallback to index.html for SPA routing
app.MapFallbackToFile("index.html");
```

Key middleware:
- `UseBlazorFrameworkFiles()` - Serves the WebAssembly framework files
- `UseStaticFiles()` - Serves the OpenSilver client files from wwwroot
- `MapFallbackToFile("index.html")` - SPA fallback routing

### 3. Shared Data Models

The `Shared` project contains models used by both client and server:

```csharp
public class WeatherForecast
{
    public DateTime Date { get; set; }
    public int TemperatureC { get; set; }
    public string? Summary { get; set; }
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    public string DateFormatted => Date.ToString("ddd, MMM dd yyyy");
}
```

This ensures type safety when serializing/deserializing JSON between client and server.

### 4. OpenSilver Client Architecture

The OpenSilver application consists of two projects:

**OpenSilverApp** (Core Library)
- Contains XAML pages, styles, and application logic
- References the Shared project for data models
- Uses `HttpClient` to call the server API

**OpenSilverApp.Browser** (WebAssembly Host)
- Entry point for the WebAssembly application
- Configures the Blazor WebAssembly host
- References the core OpenSilverApp project

### 5. API Communication

The `WeatherService` class demonstrates how to call the server API:

```csharp
public class WeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(GetBaseAddress())
        };
    }

    private static string GetBaseAddress()
    {
        // Automatically detect the server URL from browser
        var uri = new Uri(System.Windows.Application.Current.Host.Source.AbsoluteUri);
        return $"{uri.Scheme}://{uri.Host}:{uri.Port}/";
    }

    public async Task<List<WeatherForecast>> GetWeatherForecastsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<WeatherForecast>>("WeatherForecast");
    }
}
```

## 📦 Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 (17.0+) with ASP.NET workload, or
- JetBrains Rider 2024.1+, or
- VS Code with C# Dev Kit extension

## ▶️ Running the Application

### Using Visual Studio

1. Open `OpenSilverServerHosted.sln`
2. Set **OpenSilverServerHosted.Server** as the startup project
3. Press **F5** or click **Start Debugging**
4. The browser will open to `https://localhost:7000`

### Using .NET CLI

```bash
# Navigate to the Server project
cd Server

# Run the application
dotnet run

# Or with hot reload
dotnet watch run
```

The application will be available at:
- **HTTPS**: https://localhost:7000
- **HTTP**: http://localhost:5289

## 🧪 Testing the API

You can test the API endpoint directly:

```bash
# Get weather forecasts
curl https://localhost:7000/WeatherForecast
```

Expected response:
```json
[
  {
    "date": "2026-02-13T00:00:00",
    "temperatureC": 25,
    "summary": "Warm",
    "temperatureF": 77,
    "dateFormatted": "Fri, Feb 13 2026"
  },
  ...
]
```

## 📁 Key Files Explained

### Server/Program.cs
Configures the ASP.NET Core host with WebAssembly support and API routing.

### Server/Controllers/WeatherForecastController.cs
REST API controller that returns weather forecast data.

### OpenSilverApp/MainPage.xaml
The main UI page using XAML with a DataGrid to display weather data.

### OpenSilverApp/Services/WeatherService.cs
HTTP client service that fetches data from the server API.

### OpenSilverApp.Browser/wwwroot/index.html
HTML host page that bootstraps the WebAssembly application.

## 🔄 Adding Your Own API Endpoints

### 1. Create a Shared Model

```csharp
// Shared/MyModel.cs
namespace OpenSilverServerHosted.Shared;

public class MyModel
{
    public int Id { get; set; }
    public string Name { get; set; }
}
```

### 2. Add a Controller

```csharp
// Server/Controllers/MyController.cs
[ApiController]
[Route("[controller]")]
public class MyController : ControllerBase
{
    [HttpGet]
    public IEnumerable<MyModel> Get()
    {
        return new[] { new MyModel { Id = 1, Name = "Example" } };
    }
}
```

### 3. Create a Service in OpenSilver

```csharp
// OpenSilverApp/Services/MyService.cs
public class MyService
{
    private readonly HttpClient _httpClient;
    
    public async Task<List<MyModel>> GetDataAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<MyModel>>("My");
    }
}
```

### 4. Use in Your XAML Page

```csharp
// In your page code-behind
var service = new MyService();
var data = await service.GetDataAsync();
MyDataGrid.ItemsSource = data;
```

## 🌐 Deployment

### Publishing for Production

```bash
# Publish the Server project (includes the client)
cd Server
dotnet publish -c Release -o ./publish
```

The published output includes:
- The ASP.NET Core server
- The OpenSilver WebAssembly application
- All static files

### Deployment Options

- **Azure App Service** - Deploy the published folder
- **IIS** - Use Web Deploy or copy files
- **Docker** - Create a container with the published files
- **Linux** - Deploy with Kestrel or behind Nginx/Apache

## ⚙️ Configuration

### Enable AOT Compilation (Faster Startup)

Uncomment in `OpenSilverApp.Browser.csproj`:

```xml
<RunAOTCompilation>true</RunAOTCompilation>
```

### Enable Trimming (Smaller Download)

Already enabled by default:

```xml
<PublishTrimmed>true</PublishTrimmed>
```

## 🎨 OpenSilver Modern Theme

This example uses the Modern Light theme. Change the palette in `App.xaml`:

```xml
<Application.Theme>
    <mt:ModernTheme CurrentPalette="Dark" xmlns:mt="http://opensilver.net/themes/modern"/>
</Application.Theme>
```

Available palettes: `Light`, `Dark`

## 🤝 Why Use This Pattern?

| Benefit | Description |
|---------|-------------|
| **Single Deployment** | One server hosts both API and client |
| **Shared Types** | No duplication of data models |
| **Easier Auth** | Authentication cookies work seamlessly |
| **WebAssembly Debugging** | Full debugging support in development |

## 📝 License

This example is provided as-is for educational purposes.

---

**Built with OpenSilver 3.3.3 | .NET 9.0 | ASP.NET Core**
