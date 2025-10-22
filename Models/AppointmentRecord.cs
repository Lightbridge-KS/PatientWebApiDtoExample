namespace PatientWebApiDtoExample.Models;

/// <summary>
/// Represents an appointment for a patient.
/// Uses C# record type for immutability and value-based equality.
/// </summary>
/// <param name="Id">Unique identifier for the appointment</param>
/// <param name="PatientId">Reference to the patient (foreign key)</param>
/// <param name="AppointmentDateTime">Date and time of the appointment</param>
/// <param name="Status">Current status: "Scheduled", "Completed", or "Cancelled"</param>
public record AppointmentRecord(
    int Id,
    int PatientId,
    DateTime AppointmentDateTime,
    string Status
);
