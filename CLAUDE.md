## About

This is an educational project for learning to build .NET controller-based web API. Use synchronous operation for simplicity.

## Project Status

### Implemented Features

1. **Controller-Based API Architecture**
   - PatientsController with RESTful endpoints
   - Proper use of `[ApiController]` and routing attributes
   - Synchronous operations for educational simplicity

2. **Endpoints**
   - `GET /api/patients` - Retrieve all patients (returns PatientListDto)
   - `GET /api/patients/{id}` - Retrieve patient by ID
   - `POST /api/patients` - Create new patient

3. **Models & DTOs**
   - `PatientRecord` - Domain model (immutable record)
   - `PatientListDto` - List response with metadata
   - `CreatePatientDto` - Input DTO with validation attributes

4. **Data Validation**
   - `[Required]` for mandatory fields
   - `[StringLength]` for Name (1-100 chars)
   - `[RegularExpression]` for Gender ("M" or "F")
   - Automatic validation by `[ApiController]`

5. **Code Quality**
   - Fixed empty list exception risk in ID generation
   - Educational comments throughout codebase
   - HTTP test file for API testing

### Documentation

- `Explaination.md` - Comprehensive guide on controller-based Web API implementation
- Inline comments explaining key concepts in controllers and Program.cs

### Known Limitations (By Design)

- In-memory static list (not thread-safe, for learning only)
- No persistence (data lost on restart)
- No authentication/authorization
- No async operations (kept synchronous for simplicity)
- Limited endpoints (no PUT/DELETE yet)

## Next Learning Steps

1. Add UPDATE (PUT) and DELETE endpoints
2. Implement Entity Framework Core for database persistence
3. Add async/await operations
4. Implement authentication with JWT
5. Add global error handling middleware
6. Implement proper repository pattern 