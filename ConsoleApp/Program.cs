
using Domain.Models;
using Infrastructure.Repositories;

// Создаём объекты Repository
var patientRepo = new PatientRepository();
var doctorRepo = new DoctorRepository();
var appointmentRepo = new AppointmentRepository();

while (true)
{
    Console.Clear();

    Console.WriteLine("==============================");
    Console.WriteLine("       MINI HOSPITAL");
    Console.WriteLine("==============================");
    Console.WriteLine("1. Add Patient");
    Console.WriteLine("2. Show Patients");
    Console.WriteLine("3. Find Patient");
    Console.WriteLine("4. Update Patient");
    Console.WriteLine("5. Delete Patient");
    Console.WriteLine("------------------------------");
    Console.WriteLine("6. Add Doctor");
    Console.WriteLine("7. Show Doctors");
    Console.WriteLine("------------------------------");
    Console.WriteLine("8. Add Appointment");
    Console.WriteLine("9. Show Appointments");
    Console.WriteLine("10. Delete Appointment");
    Console.WriteLine("0. Exit");
    Console.WriteLine("==============================");

    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                await AddPatient();
                break;

            case "2":
                await ShowPatients();
                break;

            case "3":
                await FindPatient();
                break;

            case "4":
                await UpdatePatient();
                break;

            case "5":
                await DeletePatient();
                break;

            case "6":
                await AddDoctor();
                break;

            case "7":
                await ShowDoctors();
                break;

            case "8":
                await AddAppointment();
                break;

            case "9":
                await ShowAppointments();
                break;

            case "10":
                await DeleteAppointment();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress Enter to continue...");
    Console.ReadLine();
}

// =============================
// PATIENT METHODS
// =============================

async Task AddPatient()
{
    Console.Write("Full name: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Age: ");
    if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
    {
        Console.WriteLine("Invalid age!");
        return;
    }

    Console.Write("Gender: ");
    string gender = Console.ReadLine() ?? "";

    Console.Write("Phone: ");
    string phone = Console.ReadLine() ?? "";

    var patient = new Patient
    {
        FullName = name,
        Age = age,
        Gender = gender,
        Phone = phone
    };

    await patientRepo.Add(patient);

    Console.WriteLine("Patient added successfully!");
}

async Task ShowPatients()
{
    var patients = await patientRepo.GetAll();

    foreach (var p in patients)
    {
        Console.WriteLine(
            $"ID: {p.Id} | Name: {p.FullName} | Age: {p.Age} | Gender: {p.Gender} | Phone: {p.Phone}");
    }
}

async Task FindPatient()
{
    Console.Write("Patient ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
        return;

    var patient = await patientRepo.GetById(id);

    if (patient == null)
    {
        Console.WriteLine("Patient not found!");
        return;
    }

    Console.WriteLine($"Name: {patient.FullName}");
    Console.WriteLine($"Age: {patient.Age}");
    Console.WriteLine($"Gender: {patient.Gender}");
    Console.WriteLine($"Phone: {patient.Phone}");
}

async Task UpdatePatient()
{
    Console.Write("Patient ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
        return;

    var patient = await patientRepo.GetById(id);

    if (patient == null)
    {
        Console.WriteLine("Patient not found!");
        return;
    }

    Console.Write("New name: ");
    patient.FullName = Console.ReadLine() ?? "";

    Console.Write("New age: ");
    if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
        return;

    patient.Age = age;

    Console.Write("New gender: ");
    patient.Gender = Console.ReadLine() ?? "";

    Console.Write("New phone: ");
    patient.Phone = Console.ReadLine() ?? "";

    await patientRepo.Update(patient);

    Console.WriteLine("Patient updated!");
}

async Task DeletePatient()
{
    Console.Write("Patient ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
        return;

    var patient = await patientRepo.GetById(id);

    if (patient == null)
    {
        Console.WriteLine("Patient not found!");
        return;
    }

    await patientRepo.Delete(id);

    Console.WriteLine("Patient deleted!");
}

// =============================
// DOCTOR METHODS
// =============================

async Task AddDoctor()
{
    Console.Write("Full name: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Specialization: ");
    string specialization = Console.ReadLine() ?? "";

    Console.Write("Phone: ");
    string phone = Console.ReadLine() ?? "";

    var doctor = new Doctor
    {
        FullName = name,
        Specialization = specialization,
        Phone = phone
    };

    await doctorRepo.Add(doctor);

    Console.WriteLine("Doctor added!");
}

async Task ShowDoctors()
{
    var doctors = await doctorRepo.GetAll();

    foreach (var d in doctors)
    {
        Console.WriteLine(
            $"ID: {d.Id} | Name: {d.FullName} | Specialization: {d.Specialization} | Phone: {d.Phone}");
    }
}

// =============================
// APPOINTMENT METHODS
// =============================

async Task AddAppointment()
{
    Console.Write("Patient ID: ");

    if (!int.TryParse(Console.ReadLine(), out int patientId))
        return;

    var patient = await patientRepo.GetById(patientId);

    if (patient == null)
    {
        Console.WriteLine("Patient not found!");
        return;
    }

    Console.Write("Doctor ID: ");

    if (!int.TryParse(Console.ReadLine(), out int doctorId))
        return;

    var doctor = await doctorRepo.GetById(doctorId);

    if (doctor == null)
    {
        Console.WriteLine("Doctor not found!");
        return;
    }

    Console.Write("Appointment date (yyyy-MM-dd HH:mm): ");

    if (!DateTime.TryParseExact(
        Console.ReadLine(),
        "yyyy-MM-dd HH:mm",
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None,
        out DateTime date))
    {
        Console.WriteLine("Invalid date!");
        return;
    }

    Console.Write("Description: ");
    string description = Console.ReadLine() ?? "";

    var appointment = new Appointment
    {
        PatientId = patientId,
        DoctorId = doctorId,
        AppointmentDate = date,
        Description = description
    };

    await appointmentRepo.Add(appointment);

    Console.WriteLine("Appointment added!");
}

async Task ShowAppointments()
{
    var appointments = await appointmentRepo.GetAll();

    foreach (var a in appointments)
    {
        var patient = await patientRepo.GetById(a.PatientId);
        var doctor = await doctorRepo.GetById(a.DoctorId);

        Console.WriteLine(
            $"ID: {a.Id} | Patient: {patient?.FullName ?? "Unknown"} | Doctor: {doctor?.FullName ?? "Unknown"} | Date: {a.AppointmentDate} | Description: {a.Description}");
    }
}

async Task DeleteAppointment()
{
    Console.Write("Appointment ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
        return;

    var appointment = await appointmentRepo.GetById(id);

    if (appointment == null)
    {
        Console.WriteLine("Appointment not found!");
        return;
    }

    await appointmentRepo.Delete(id);

    Console.WriteLine("Appointment deleted!");
}
