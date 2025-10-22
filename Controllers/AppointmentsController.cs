using Microsoft.AspNetCore.Mvc;
using PatientWebApiDtoExample.Models;

namespace PatientWebApiDtoExample.Controllers;

/// <summary>
/// Controller demonstrating various CONTROL FLOW PATTERNS in ASP.NET Core Web API.
/// This educational example shows: guard clauses, switch expressions, loop-based validation, and query filtering.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    // In-memory storage for educational purposes (NOT for production!)
    // In a real application, use a database with Entity Framework Core
    private static readonly List<AppointmentRecord> _appointments = new()
    {
        new AppointmentRecord(1, 1, new DateTime(2025, 10, 25, 10, 0, 0), "Scheduled"),
        new AppointmentRecord(2, 2, new DateTime(2025, 10, 25, 14, 30, 0), "Scheduled"),
        new AppointmentRecord(3, 1, new DateTime(2025, 10, 20, 9, 0, 0), "Completed"),
    };

    // Reference to patient data for validation
    // In real applications, this would be handled by a database with foreign keys
    private static readonly List<PatientRecord> _patients = PatientsController.GetPatientsStatic();

    /// <summary>
    /// GET /api/appointments
    /// Demonstrates: QUERY FILTERING CHAINS - Building complex queries with multiple optional filters
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<AppointmentRecord>> GetAppointments(
        [FromQuery] int? patientId,
        [FromQuery] DateTime? date,
        [FromQuery] string? status)
    {
        // CONTROL FLOW PATTERN #1: QUERY FILTERING CHAINS
        // Start with all appointments and progressively apply filters based on provided query parameters
        // This demonstrates how to build flexible queries with optional criteria

        IEnumerable<AppointmentRecord> filtered = _appointments;

        // Pattern: Conditional filtering - only apply filter if parameter was provided
        if (patientId.HasValue)
        {
            filtered = filtered.Where(a => a.PatientId == patientId.Value);
        }

        if (date.HasValue)
        {
            // Filter by date only (ignore time component)
            filtered = filtered.Where(a => a.AppointmentDateTime.Date == date.Value.Date);
        }

        if (!string.IsNullOrEmpty(status))
        {
            // Case-insensitive status comparison
            filtered = filtered.Where(a =>
                a.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        // CONTROL FLOW: Return different responses based on results
        var results = filtered.ToList();

        if (!results.Any())
        {
            // Return 404 if no appointments match the filters
            return NotFound("No appointments found matching the specified criteria.");
        }

        return Ok(results);
    }

    /// <summary>
    /// GET /api/appointments/{id}
    /// Demonstrates: GUARD CLAUSES & EARLY RETURNS - Fail fast pattern
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<AppointmentRecord> GetAppointment(int id)
    {
        // CONTROL FLOW PATTERN #2: GUARD CLAUSES & EARLY RETURNS
        // This is a "fail fast" approach - validate conditions and return immediately if invalid
        // Benefits: Reduces nesting, improves readability, makes error cases explicit

        var appointment = _appointments.FirstOrDefault(a => a.Id == id);

        // Guard clause: Check if appointment exists
        // If not, return early with 404 - no need to continue
        if (appointment == null)
        {
            return NotFound($"Appointment with ID {id} not found.");
        }

        // ADDITIONAL CONTROL FLOW: Switch expression for time categorization
        // This demonstrates pattern matching to categorize data
        var timeCategory = appointment.AppointmentDateTime switch
        {
            var dt when dt < DateTime.Now => "Past",
            var dt when dt < DateTime.Now.AddDays(1) => "Upcoming (within 24 hours)",
            _ => "Future"
        };

        // In a real API, you might want to include this metadata in the response
        // For simplicity, we just return the appointment record
        return Ok(appointment);
    }

    /// <summary>
    /// POST /api/appointments
    /// Demonstrates: ALL CONTROL FLOW PATTERNS - Guard clauses, switch expressions, and loop-based validation
    /// </summary>
    [HttpPost]
    public ActionResult<AppointmentRecord> CreateAppointment(AppointmentRecord appointment)
    {
        // ============================================================================
        // CONTROL FLOW PATTERN #2: GUARD CLAUSES (Multiple validation checks)
        // ============================================================================

        // Guard Clause #1: Validate patient exists
        // This demonstrates cross-entity validation
        if (!PatientExists(appointment.PatientId))
        {
            return NotFound($"Patient with ID {appointment.PatientId} not found. " +
                          "Cannot create appointment for non-existent patient.");
        }

        // Guard Clause #2: Validate appointment is in the future
        if (appointment.AppointmentDateTime <= DateTime.Now)
        {
            return BadRequest("Appointment must be scheduled for a future date and time.");
        }

        // Guard Clause #3: Validate business hours (8 AM - 5 PM)
        // This demonstrates time-based business logic
        var appointmentHour = appointment.AppointmentDateTime.Hour;
        if (appointmentHour < 8 || appointmentHour >= 17)
        {
            return BadRequest("Appointments must be scheduled between 8:00 AM and 5:00 PM.");
        }

        // ============================================================================
        // CONTROL FLOW PATTERN #3: SWITCH EXPRESSIONS
        // ============================================================================

        // Validate status using modern C# switch expression
        // This demonstrates exhaustive pattern matching for validation
        var isValidStatus = appointment.Status switch
        {
            "Scheduled" => true,
            "Completed" => true,
            "Cancelled" => true,
            _ => false  // Default case: any other value is invalid
        };

        if (!isValidStatus)
        {
            return BadRequest($"Invalid status '{appointment.Status}'. " +
                            "Valid values are: Scheduled, Completed, Cancelled");
        }

        // Additional switch expression: Auto-correct status based on appointment time
        // This demonstrates business logic automation
        var correctedStatus = appointment.AppointmentDateTime switch
        {
            var dt when dt < DateTime.Now => "Completed", // Past appointments should be completed
            _ => appointment.Status // Keep original status for future appointments
        };

        // ============================================================================
        // CONTROL FLOW PATTERN #4: LOOP-BASED VALIDATION
        // ============================================================================

        // Check for time conflicts with existing appointments
        // This demonstrates iteration for validation logic
        foreach (var existing in _appointments)
        {
            // Only check conflicts for the same patient
            if (existing.PatientId == appointment.PatientId)
            {
                // Check if appointments overlap (within 30 minutes of each other)
                // This is a simplified conflict detection algorithm
                if (IsTimeConflicting(existing.AppointmentDateTime, appointment.AppointmentDateTime))
                {
                    return Conflict($"Time slot conflicts with existing appointment at " +
                                  $"{existing.AppointmentDateTime:yyyy-MM-dd HH:mm}. " +
                                  "Please choose a different time.");
                }
            }
        }

        // ============================================================================
        // CREATE THE APPOINTMENT
        // ============================================================================

        // Generate new ID (simple approach for educational purposes)
        // In production, the database would auto-generate this
        var newId = _appointments.Any() ? _appointments.Max(a => a.Id) + 1 : 1;

        // Create new appointment with corrected status
        var newAppointment = appointment with
        {
            Id = newId,
            Status = correctedStatus  // Use the validated/corrected status
        };

        _appointments.Add(newAppointment);

        // Return 201 Created with the location of the new resource
        // This is REST best practice for POST endpoints
        return CreatedAtAction(
            nameof(GetAppointment),
            new { id = newAppointment.Id },
            newAppointment);
    }

    // ============================================================================
    // HELPER METHODS (Private utility methods for validation logic)
    // ============================================================================

    /// <summary>
    /// Helper method to check if a patient exists.
    /// Demonstrates: Extracting reusable validation logic
    /// </summary>
    private static bool PatientExists(int patientId)
    {
        return _patients.Any(p => p.Id == patientId);
    }

    /// <summary>
    /// Helper method to detect time conflicts between appointments.
    /// Two appointments conflict if they are within 30 minutes of each other.
    /// Demonstrates: Extracting complex business logic into focused methods
    /// </summary>
    private static bool IsTimeConflicting(DateTime existingTime, DateTime newTime)
    {
        // Calculate the absolute time difference in minutes
        var timeDifference = Math.Abs((existingTime - newTime).TotalMinutes);

        // Consider it a conflict if appointments are within 30 minutes
        // In a real system, you might use appointment duration instead
        return timeDifference < 30;
    }
}
