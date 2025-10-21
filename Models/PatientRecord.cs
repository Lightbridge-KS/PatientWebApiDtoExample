namespace PatientWebApiDtoExample.Models;

public record PatientRecord(
    int Id,
    string Name,
    DateTime BirthDate,
    string Gender
);