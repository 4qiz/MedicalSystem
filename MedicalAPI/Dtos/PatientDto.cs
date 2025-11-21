namespace MedicalAPI.Dtos
{
    public record PatientDto(int Id, string FullName, DateTime BirthDate, int? PrimaryDoctorId, IEnumerable<string> Diseases);
}
