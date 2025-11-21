using MedicalAPI.Models;

namespace MedicalAPI.Data
{
    public class SeedData
    {
        public static void EnsureSeedData(AppDbContext db)
        {
            if (db.Doctors.Any()) return;

            var d1 = new Doctor { FullName = "Dr. Ivanov", Specialty = "Therapist" };
            var d2 = new Doctor { FullName = "Dr. Petrov", Specialty = "Cardiologist" };
            db.Doctors.AddRange(d1, d2);

            var disease1 = new Disease { Name = "Flu", Description = "Influenza" };
            var disease2 = new Disease { Name = "Hypertension", Description = "High blood pressure" };
            db.Diseases.AddRange(disease1, disease2);

            var p1 = new Patient { FullName = "Anna S.", BirthDate = new DateTime(1990, 1, 1), PrimaryDoctor = d1 };
            p1.PatientDiseases.Add(new PatientDisease { Patient = p1, Disease = disease1, DiagnosedAt = DateTime.UtcNow.AddMonths(-2) });



            var p2 = new Patient { FullName = "Pavel K.", BirthDate = new DateTime(1980, 5, 12), PrimaryDoctor = d2 };
            p2.PatientDiseases.Add(new PatientDisease { Patient = p2, Disease = disease2, DiagnosedAt = DateTime.UtcNow.AddYears(-1) });

            db.Patients.AddRange(p1, p2);

            db.SaveChanges();
        }
    }
}
