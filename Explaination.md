# Controller-Based Web API Implementation

This document explains how this project implements a controller-based Web API in ASP.NET Core.

## Project Structure

```
PatientWebApiDtoExample/
 Controllers/
    PatientsController.cs    # API endpoints for patient operations
 Models/
    PatientRecord.cs          # Domain model
    PatientListDto.cs         # DTO for list responses
 Program.cs                     # Application entry point & configuration
 PatientWebApiDtoExample.http  # HTTP request tests
```

## Core Concepts

### 1. Controller-Based vs Minimal API

**Controller-Based API** (this project):
- Uses classes with methods for endpoints
- Better for complex applications with many endpoints
- Supports conventions and attributes for routing
- Clear separation of concerns

**Minimal API** (not used here):
- Uses inline lambda functions in Program.cs
- Better for small, simple APIs
- Less boilerplate code

### 2. The Controller Architecture

#### File: `Controllers/PatientsController.cs`

```csharp
[ApiController]                    // Enables API-specific features
[Route("api/[controller]")]        // Base route template
public class PatientsController : ControllerBase
```

**Key Elements:**

1. **`[ApiController]` Attribute**
   - Enables automatic model validation
   - Returns 400 Bad Request for validation errors
   - Infers parameter binding sources ([FromBody], [FromRoute], etc.)
   - Better error response formatting

2. **`[Route("api/[controller]")]` Attribute**
   - `[controller]` token � replaced with "Patients" (class name minus "Controller")
   - Result: base route = `api/patients`
   - Convention-based naming

3. **`ControllerBase` Base Class**
   - Provides helper methods: `Ok()`, `NotFound()`, `CreatedAtAction()`, etc.
   - No view support (use `Controller` if you need views)

### 3. Action Methods & HTTP Verbs

Each method handles a specific HTTP operation:

#### GET All: `api/patients`
```csharp
[HttpGet]
public ActionResult<PatientListDto> GetAll()
```
- Returns collection wrapped in DTO
- Status: `200 OK`

#### GET By ID: `api/patients/{id}`
```csharp
[HttpGet("{id}")]
public ActionResult<PatientRecord> GetById(int id)
```
- `{id}` = route parameter (automatically bound)
- Returns: `200 OK` if found, `404 Not Found` if missing

#### POST: `api/patients`
```csharp
[HttpPost]
public ActionResult<PatientRecord> Create(CreatePatientDto dto)
```
- DTO automatically deserialized from request body
- Validation runs before method execution
- Returns: `201 Created` with Location header

### 4. Data Transfer Objects (DTOs)

#### Why Use DTOs?

**Separation of Concerns:**
- API contracts != internal data models
- Control what data is exposed
- Different shapes for input/output

**Example:**
```csharp
// Input DTO (creating patient - no ID)
public record CreatePatientDto(string Name, DateTime BirthDate, string Gender);

// Domain Model (includes ID)
public record PatientRecord(int Id, string Name, DateTime BirthDate, string Gender);

// Output DTO (list response with metadata)
public class PatientListDto {
    public List<PatientRecord> Patients { get; set; }
    public int TotalCount { get; set; }
}
```

### 5. Validation

Uses Data Annotations on DTOs:

```csharp
[Required(ErrorMessage = "Name is required")]
[StringLength(100, MinimumLength = 1)]
string Name
```

**Flow:**
1. Client sends JSON request
2. ASP.NET Core deserializes to DTO
3. `[ApiController]` runs validation
4. If invalid � automatic 400 response
5. If valid � method executes

### 6. Program.cs Configuration

Two main phases:

#### Phase 1: Service Registration
```csharp
builder.Services.AddControllers();  // Register controller services
```
- Scans assemblies for `[ApiController]` classes
- Registers routing, model binding, validation services

#### Phase 2: Request Pipeline
```csharp
app.MapControllers();  // Map all controller routes
```
- Discovers routes from `[Route]` and `[Http*]` attributes
- Builds routing table

**Middleware Order Matters:**
```
Request � UseHttpsRedirection() � MapControllers() � Controller � Response
```

## Request Flow Example

**Request:** `POST /api/patients` with JSON body

```
1. Client sends POST request
   �
2. HTTPS redirection middleware
   �
3. Routing matches � PatientsController.Create()
   �
4. Model binding: JSON � CreatePatientDto
   �
5. Validation: Check [Required], [StringLength], [RegularExpression]
   �
    Invalid � 400 Bad Request (automatic)
    Valid � Continue
   �
6. Method executes
   �
7. CreatedAtAction() � 201 Created + Location header
   �
8. Response sent to client
```

## Key Design Patterns

### 1. Repository Pattern (Simplified)
- `_patients` static list simulates a repository
- In production: replace with actual database/repository service

### 2. DTO Pattern
- Separate input/output models from domain models
- Clean API contracts

### 3. RESTful Resource Design
- Resource: `Patient`
- Collection endpoint: `GET /api/patients`
- Individual endpoint: `GET /api/patients/{id}`
- Creation: `POST /api/patients`

### 4. Convention over Configuration
- `[controller]` token
- Automatic route discovery
- Standard HTTP status codes

## Testing the API

Use the `PatientWebApiDtoExample.http` file:

```http
### Get all patients
GET {{PatientWebApiDtoExample_HostAddress}}/api/patients

### Create patient
POST {{PatientWebApiDtoExample_HostAddress}}/api/patients
Content-Type: application/json

{
  "name": "Alice Williams",
  "birthDate": "1985-03-10",
  "gender": "F"
}
```

## Common Pitfalls & Solutions

### Problem 1: Empty List Exception
```csharp
// L Bad: Crashes when list is empty
var newId = _patients.Max(p => p.Id) + 1;

//  Good: Handles empty list
var newId = _patients.Any() ? _patients.Max(p => p.Id) + 1 : 1;
```

### Problem 2: Thread Safety
```csharp
// �  Static list not thread-safe
private static readonly List<PatientRecord> _patients = new();

//  Production: Use database or proper state management
```

### Problem 3: Missing Validation
```csharp
// L Bad: No validation
public record CreatePatientDto(string Name, ...);

//  Good: Explicit validation
public record CreatePatientDto(
    [Required][StringLength(100)] string Name, ...);
```

## Next Steps for Learning

1. **Add More Endpoints:**
   - `PUT /api/patients/{id}` - Update patient
   - `DELETE /api/patients/{id}` - Delete patient

2. **Add Database:**
   - Use Entity Framework Core
   - Implement proper repository pattern

3. **Add Authentication:**
   - Use JWT tokens
   - Add `[Authorize]` attributes

4. **Add Async Operations:**
   - Use `async`/`await`
   - Return `Task<ActionResult<T>>`

5. **Add API Versioning:**
   - Handle breaking changes
   - Support multiple API versions

6. **Add Logging & Error Handling:**
   - Use middleware for global error handling
   - Add structured logging

## References

- [ASP.NET Core Web API](https://docs.microsoft.com/aspnet/core/web-api/)
- [Controller Action Return Types](https://docs.microsoft.com/aspnet/core/web-api/action-return-types)
- [Model Validation](https://docs.microsoft.com/aspnet/core/mvc/models/validation)
- [Routing](https://docs.microsoft.com/aspnet/core/mvc/controllers/routing)
