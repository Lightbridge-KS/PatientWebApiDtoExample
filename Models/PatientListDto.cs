namespace PatientWebApiDtoExample.Models;

public class PatientListDto
{
    public List<PatientRecord> Patients { get; set; } = new();
    public int TotalCount { get; set; }
}