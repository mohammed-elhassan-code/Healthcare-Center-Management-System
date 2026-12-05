using ClinicFlow.Domain.Enums;

namespace ClinicFlow.Domain.Entities;

public class Appointment
{
    public Guid Id {get; private set;}
    public DateTime ScheduledAtUtc {get; private set;} // دائماً بتوقيت UTC
    public AppointmentStatus Status {get; private set;}
    public string? Notes {get; private set;}

    public Guid ClinicId {get; private set;}
    public Clinic Clinic {get; private set;} = null!;

    public Guid DoctorId {get; private set;}
    public Doctor Doctor {get; private set;} = null!;

    public Guid PatientId {get; private set;}
    public Patient Patient {get; private set;} = null!;

    public Invoice? Invoice {get; private set;}

    private Appointment() { }

    public Appointment(Guid clinicId, Guid doctorId, Guid patientId, DateTime scheduledAtUtc, string? notes = null)
    {
        Id = Guid.NewGuid();
        ClinicId = clinicId;
        DoctorId = doctorId;
        PatientId = patientId;
        ScheduledAtUtc = DateTime.SpecifyKind(scheduledAtUtc, DateTimeKind.Utc);
        Status = AppointmentStatus.Scheduled;
        Notes = notes;
    }

    public void Complete() => Status = AppointmentStatus.Completed;
    public void Cancel() => Status = AppointmentStatus.Cancelled;



}