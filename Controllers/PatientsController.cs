using Microsoft.AspNetCore.Mvc;
using PatientWebApiDtoExample.Models;
using System.ComponentModel.DataAnnotations;

namespace PatientWebApiDtoExample.Controllers;

// [ApiController] enables automatic model validation and better error responses
// [Route] defines base URL: [controller] token is replaced by "Patients" (class name without "Controller")
[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    // Static list simulates database (not thread-safe, for learning only)
    // Use proper database in production
    private static readonly List<PatientRecord> _patients = new()
    {
        new PatientRecord(1, "John Doe", new DateTime(1980, 5, 15), "M"),
        new PatientRecord(2, "Jane Smith", new DateTime(1992, 8, 22), "F"),
        new PatientRecord(3, "Bob Johnson", new DateTime(1975, 12, 3), "M")
    };

    // GET: api/patients
    // [HttpGet] maps this method to HTTP GET requests
    // ActionResult<T> allows returning both the data type and HTTP status codes
    [HttpGet]
    public ActionResult<PatientListDto> GetAll()
    {
        var dto = new PatientListDto
        {
            Patients = _patients,
            TotalCount = _patients.Count
        };

        // Ok() returns 200 status with the DTO
        return Ok(dto);
    }

    // GET: api/patients/1
    // {id} is a route parameter - automatically bound from URL to method parameter
    [HttpGet("{id}")]
    public ActionResult<PatientRecord> GetById(int id)
    {
        var patient = _patients.FirstOrDefault(p => p.Id == id);

        if (patient == null)
        {
            // NotFound() returns 404 status with custom error message
            return NotFound(new { message = $"Patient with ID {id} not found" });
        }

        return Ok(patient);
    }

    // POST: api/patients
    // [HttpPost] maps to HTTP POST requests
    // DTO is automatically deserialized from request body and validated
    [HttpPost]
    public ActionResult<PatientRecord> Create(CreatePatientDto dto)
    {
        // Generate new ID (handles empty list case)
        var newId = _patients.Any() ? _patients.Max(p => p.Id) + 1 : 1;
        var newPatient = new PatientRecord(
            newId,
            dto.Name,
            dto.BirthDate,
            dto.Gender
        );

        _patients.Add(newPatient);

        // CreatedAtAction returns 201 status with Location header pointing to GetById
        return CreatedAtAction(
            nameof(GetById),
            new { id = newId },
            newPatient
        );
    }

    // Helper method to expose patient list for cross-controller validation
    // In production, use shared services or repositories instead
    internal static List<PatientRecord> GetPatientsStatic() => _patients;
}

// DTO (Data Transfer Object) for creating new patient (without ID)
// Validation attributes ensure data integrity - [ApiController] automatically validates before method execution
public record CreatePatientDto(
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters")]
    string Name,

    [Required(ErrorMessage = "Birth date is required")]
    DateTime BirthDate,

    [Required(ErrorMessage = "Gender is required")]
    [RegularExpression("^[MF]$", ErrorMessage = "Gender must be 'M' or 'F'")]
    string Gender
);