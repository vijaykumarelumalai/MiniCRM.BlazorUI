# MiniCRM Project Guide

Welcome to the **MiniCRM** project guide. MiniCRM is built using **Clean Architecture** principles and separated into independent API and UI solutions for scalability and modularity.

---

## 1. Architectural Structure

The project is structured under the Clean Architecture model, where dependencies flow inward toward the core domain.

```mermaid
graph TD
    BlazorUI[MiniCRM.BlazorUI] --> Shared[MiniCRM.Shared]
    API[MiniCRM.API] --> Application[MiniCRM.Application]
    API --> Domain[MiniCRM.Domain]
    API --> Infrastructure[MiniCRM.Infrastructure]
    API --> Shared
    Infrastructure --> Application
    Application --> Domain
```

### Project Breakdowns
1. **[MiniCRM.Domain](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.Domain)**: The core layer containing database entities (e.g., `Lead`, `Customer`, `Settings`) and core domain logic. No dependencies on external frameworks or databases.
2. **[MiniCRM.Application](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.Application)**: Houses application business logic, service interfaces (e.g., `ILeadService`), and repository definitions (e.g., `ILeadRepository`).
3. **[MiniCRM.Infrastructure](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.Infrastructure)**: Implements database connections via Entity Framework Core (`MiniCrmDbContext`), handles SQL Server migrations, and contains concrete repository implementations.
4. **[MiniCRM.Shared](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.Shared)**: Holds Data Transfer Objects (DTOs), request/response models, and shared enums used by both the Web API and the Blazor UI.
5. **[MiniCRM.API](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.API)**: ASP.NET Core Web API controllers exposing endpoints for Leads, Customers, and Settings. It communicates with the Application layer and returns Shared DTOs.
6. **[MiniCRM.BlazorUI](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.BlazorUI)**: A Blazor Interactive Server application built with Radzen Components that consumes the Web API.

---

## 2. Solution Files

The single combined solution has been separated into two dedicated `.slnx` (Visual Studio XML solution format) files:

*   **[MiniCRM.API.slnx](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.API.slnx)**: Contains `MiniCRM.API`, `MiniCRM.Application`, `MiniCRM.Domain`, `MiniCRM.Infrastructure`, and `MiniCRM.Shared`.
*   **[MiniCRM.BlazorUI.slnx](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.BlazorUI.slnx)**: Contains `MiniCRM.BlazorUI` and `MiniCRM.Shared`.

---

## 3. Ports & Communication Configurations

To allow the Blazor UI to interact with the API, they must use corresponding URLs:

| Project | Protocol | URL / Port | Configured Location |
| :--- | :--- | :--- | :--- |
| **MiniCRM.API** | HTTP | `http://localhost:5000` | `launchSettings.json` in API project |
| **MiniCRM.BlazorUI** | HTTP | `http://localhost:5059` | `launchSettings.json` in BlazorUI project |
| **MiniCRM.BlazorUI** | HTTPS | `https://localhost:7214` | `launchSettings.json` in BlazorUI project |
| **API Client Address** | HTTP | `http://localhost:5000/` | `appsettings.json` (ApiSettings:BaseUrl) in BlazorUI |

---

## 4. Run Guide (Concurrent Launch)

Since the API and UI solutions are separated, you must start **both** services for the application to function fully.

### Option A: Running from Visual Studio (Recommended)
1. Open **`MiniCRM.API.slnx`** in Visual Studio. Select the `MiniCRM.API` project as the startup project, and click **Start Without Debugging (Ctrl+F5)** or **Start Debugging (F5)**.
2. Open a separate instance of Visual Studio and open **`MiniCRM.BlazorUI.slnx`**. Select the `MiniCRM.BlazorUI` project as the startup project, and click **Start (F5)**.
3. The UI will open in your browser, successfully communicating with the Web API.

### Option B: Running from .NET CLI
Run the following commands in separate terminal sessions:

**Terminal 1 (Web API):**
```powershell
cd C:\Users\vijay\OneDrive\Desktop\Component\MiniCRM
dotnet run --project MiniCRM.API/MiniCRM.API.csproj
```

**Terminal 2 (Blazor UI):**
```powershell
cd C:\Users\vijay\OneDrive\Desktop\Component\MiniCRM
dotnet run --project MiniCRM.BlazorUI/MiniCRM.BlazorUI.csproj
```

---

## 5. Troubleshooting Common Logs & Warnings

### A. "Connection refused (localhost:5000)"
*   **Warning in Log:**
    ```text
    System.Net.Http.HttpRequestException: No connection could be made because the target machine actively refused it. (localhost:5000)
    ```
*   **Cause:** The Blazor UI started but could not contact the Web API. The API project (`MiniCRM.API`) is not running or is not listening on port `5000`.
*   **Solution:** Make sure you start the API project before or alongside the Blazor UI project, and verify it is listening on `http://localhost:5000`.

### B. Security Vulnerability Warning (NU1903)
*   **Warning in Log:**
    ```text
    warning NU1903: Package 'Microsoft.OpenApi' 2.0.0 has a known high severity vulnerability
    ```
*   **Cause:** The transitive dependency `Microsoft.OpenApi` was resolved to version `2.0.0` (which has a recursion-based denial of service vulnerability).
*   **Solution:** A direct package reference has been added in `MiniCRM.API.csproj`:
    ```xml
    <PackageReference Include="Microsoft.OpenApi" Version="2.7.5" />
    ```
    This overrides the transitive version and upgrades it to the secure `2.7.5` version.

---

## 6. Component Architecture & Data Flow

Below is an overview of how components in `MiniCRM.BlazorUI` are structured and interact to process user requests:

### Reusable Layout Components
*   **[MainLayout.razor](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.BlazorUI/Components/Layout/MainLayout.razor)**: Configures the overall application viewport, utilizing Radzen's layout components (`RadzenLayout`, `RadzenHeader`, `RadzenSidebar`, `RadzenBody`).
*   **[NavMenu.razor](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.BlazorUI/Components/Layout/NavMenu.razor)**: Loaded into the sidebar to provide navigation links using `RadzenPanelMenu` and `RadzenPanelMenuItem`.

### Reusable Common Components
Located in **[Components/Common](file:///C:/Users/vijay/OneDrive/Desktop/Component/MiniCRM/MiniCRM.BlazorUI/Components/Common)**:
1.  **`CardComponent`**: Used on the Dashboard (`Home.razor`) to show quick statistics (e.g. Total Leads, Customers).
2.  **`SearchBar`**: Renders a search input field and emits an event callback (`OnSearch`) to trigger search filtering.
3.  **`FilterPanel`**: A slide-down panel containing custom dropdown and date selection criteria.
4.  **`Toolbar`**: Wraps and positions the search bar, filter panel controls, and action buttons cleanly at the top of pages.
5.  **`LoadingSpinner`**: Displays a progress indicator overlay while background async operations (such as HTTP requests) are running.
6.  **`ConfirmDialog`**: A modal opened dynamically to prompt the user for confirmation before performing operations (e.g., delete).

### Data Flow Example (Leads Page)

Here is a sequence illustrating how components work together when listing and managing Leads:

```mermaid
sequenceDiagram
    participant User
    participant Page as Leads.razor
    participant Grid as RadzenDataGrid
    participant API as Web API (Port 5000)
    participant Dialog as LeadDialog.razor

    User->>Page: Navigates to /leads
    Page->>Page: OnInitializedAsync()
    Page->>API: GET /api/leads (HttpClient call)
    API-->>Page: Returns List of LeadDto
    Page->>Grid: Renders leads inside data grid

    User->>Page: Clicks "Add Lead" button
    Page->>Dialog: DialogService.OpenAsync<LeadDialog>()
    Dialog-->>User: Displays form modal
    User->>Dialog: Fills form & clicks "Save"
    Dialog->>API: POST /api/leads
    API-->>Dialog: Returns HTTP 201 (Created)
    Dialog-->>Page: DialogService.Close(true)
    Page->>API: Re-fetches GET /api/leads
    API-->>Page: Returns updated list of leads
    Page->>Grid: Renders updated grid with new lead
```

*   **Edit Operations:** Work similarly using `DialogService.OpenAsync<LeadDialog>` while passing the selected `LeadId` as a parameter. The form loads the details from the Web API via `GET /api/leads/{id}`, lets the user modify them, and submits a `PUT /api/leads/{id}` request on save.

