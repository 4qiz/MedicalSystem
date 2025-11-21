namespace MedicalAPI.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Specialty { get; set; } = null!;

        public IList<Patient> Patients { get; set; } = new List<Patient>();
    }
}
