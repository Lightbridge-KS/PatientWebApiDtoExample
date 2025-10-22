## About

This is an educational project for learning to build .NET controller-based web API. Use synchronous operation for simplicity.

## Project Status

### Implemented Features

1. **Controller-Based API Architecture**
   - PatientsController with RESTful endpoints
   - AppointmentsController demonstrating control flow patterns
   - Proper use of `[ApiController]` and routing attributes
   - Synchronous operations for educational simplicity

2. **Endpoints**

   **Patients API:**
   - `GET /api/patients` - Retrieve all patients (returns PatientListDto)
   - `GET /api/patients/{id}` - Retrieve patient by ID
   - `POST /api/patients` - Create new patient

   **Appointments API:**
   - `GET /api/appointments` - Retrieve appointments with optional filters (patientId, date, status)
   - `GET /api/appointments/{id}` - Retrieve appointment by ID
   - `POST /api/appointments` - Create new appointment with validation

3. **Models & DTOs**
   - `PatientRecord` - Domain model (immutable record)
   - `AppointmentRecord` - Appointment model with patient reference
   - `PatientListDto` - List response with metadata
   - `CreatePatientDto` - Input DTO with validation attributes

4. **Control Flow Patterns** *(Educational Focus)*

   Demonstrated in `AppointmentsController`:
   - **Query Filtering Chains** - Progressive filtering with multiple optional parameters
   - **Guard Clauses & Early Returns** - Fail-fast validation pattern
   - **Switch Expressions** - Modern C# pattern matching for validation & categorization
   - **Loop-Based Validation** - Iteration for conflict detection and stateful checks

5. **Business Logic & Validation**

   **Patient Validation:**
   - `[Required]` for mandatory fields
   - `[StringLength]` for Name (1-100 chars)
   - `[RegularExpression]` for Gender ("M" or "F")
   - Automatic validation by `[ApiController]`

   **Appointment Validation:**
   - Patient existence check (cross-entity validation)
   - Business hours enforcement (8 AM - 5 PM)
   - Future date requirement
   - Status validation ("Scheduled", "Completed", "Cancelled")
   - Time conflict detection (30-minute buffer)

6. **Code Quality**
   - Fixed empty list exception risk in ID generation
   - Educational comments throughout codebase
   - Section headers marking control flow patterns
   - Helper methods for reusable validation logic
   - HTTP test files for API testing

### Documentation

- `Explaination.md` - Comprehensive guide on controller-based Web API implementation
- `AppointmentWebApi.http` - HTTP test file with 27 test cases for control flow patterns
- Inline comments explaining key concepts in controllers and Program.cs
- Educational section headers in `AppointmentsController` marking each control flow pattern

### Known Limitations (By Design)

- In-memory static list (not thread-safe, for learning only)
- No persistence (data lost on restart)
- No authentication/authorization
- No async operations (kept synchronous for simplicity)
- Cross-controller data access via static methods (use services in production)
- Limited endpoints (no PUT/DELETE yet)

### What You Learned in This Session

**Control Flow in Controllers:**
- Query filtering chains with nullable parameters and `[FromQuery]`
- Guard clauses for fail-fast validation
- Switch expressions for modern C# pattern matching
- Loop-based validation for stateful checks
- Cross-entity validation (appointments referencing patients)
- Business rules implementation (hours, conflicts)
- HTTP status code mapping (400, 404, 409, 201)
- Helper method extraction for reusable logic

## Next Learning Steps

1. Add UPDATE (PUT) and DELETE endpoints for both controllers
2. Implement Entity Framework Core for database persistence
3. Add async/await operations
4. Implement authentication with JWT
5. Add global error handling middleware
6. Implement proper repository pattern
7. Add pagination for list endpoints
8. Implement proper dependency injection for cross-controller data access 