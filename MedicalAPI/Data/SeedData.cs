using MedicalAPI.Models;

namespace MedicalAPI.Data
{
    public class SeedData
    {
        public static void EnsureSeedData(AppDbContext db)
        {
            if (db.Doctors.Any()) return;

            // Врачи
            var d1 = new Doctor { FullName = "Иванов Иван Иванович", Specialty = "Терапевт" };
            var d2 = new Doctor { FullName = "Петров Пётр Петрович", Specialty = "Кардиолог" };
            var d3 = new Doctor { FullName = "Сидорова Мария Алексеевна", Specialty = "Невролог" };
            var d4 = new Doctor { FullName = "Кузнецов Алексей Сергеевич", Specialty = "Хирург" };
            var d5 = new Doctor { FullName = "Васильева Ольга Дмитриевна", Specialty = "Эндокринолог" };
            db.Doctors.AddRange(d1, d2, d3, d4, d5);

            // Болезни
            var disease1 = new Disease { Name = "Грипп", Description = "Острое вирусное заболевание" };
            var disease2 = new Disease { Name = "Гипертония", Description = "Повышенное давление" };
            var disease3 = new Disease { Name = "Мигрень", Description = "Сильные головные боли" };
            var disease4 = new Disease { Name = "Диабет", Description = "Нарушение обмена глюкозы" };
            var disease5 = new Disease { Name = "Артрит", Description = "Воспаление суставов" };
            db.Diseases.AddRange(disease1, disease2, disease3, disease4, disease5);

            // Пациенты
            var p1 = new Patient { FullName = "Анна Смирнова", BirthDate = new DateTime(1990, 1, 1), PrimaryDoctor = d1 };
            p1.PatientDiseases.Add(new PatientDisease { Patient = p1, Disease = disease1, DiagnosedAt = DateTime.UtcNow.AddMonths(-2) });

            var p2 = new Patient { FullName = "Павел Кузнецов", BirthDate = new DateTime(1980, 5, 12), PrimaryDoctor = d2 };
            p2.PatientDiseases.Add(new PatientDisease { Patient = p2, Disease = disease2, DiagnosedAt = DateTime.UtcNow.AddYears(-1) });

            var p3 = new Patient { FullName = "Мария Лебедева", BirthDate = new DateTime(1975, 3, 23), PrimaryDoctor = d3 };
            p3.PatientDiseases.Add(new PatientDisease { Patient = p3, Disease = disease3, DiagnosedAt = DateTime.UtcNow.AddMonths(-6) });

            var p4 = new Patient { FullName = "Алексей Морозов", BirthDate = new DateTime(1965, 11, 5), PrimaryDoctor = d4 };
            p4.PatientDiseases.Add(new PatientDisease { Patient = p4, Disease = disease5, DiagnosedAt = DateTime.UtcNow.AddYears(-2) });

            var p5 = new Patient { FullName = "Ольга Васильева", BirthDate = new DateTime(1985, 7, 17), PrimaryDoctor = d5 };
            p5.PatientDiseases.Add(new PatientDisease { Patient = p5, Disease = disease4, DiagnosedAt = DateTime.UtcNow.AddMonths(-3) });

            db.Patients.AddRange(p1, p2, p3, p4, p5);

            db.SaveChanges();
        }

    }
}
