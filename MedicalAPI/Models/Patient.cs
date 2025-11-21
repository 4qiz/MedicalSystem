namespace MedicalAPI.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public DateTime BirthDate { get; set; }

        public int? PrimaryDoctorId { get; set; }
        public Doctor? PrimaryDoctor { get; set; }

        public IList<PatientDisease> PatientDiseases { get; set; } = new List<PatientDisease>();
    }
}
