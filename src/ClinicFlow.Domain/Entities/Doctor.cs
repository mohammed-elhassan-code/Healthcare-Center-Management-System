using System.Reflection;

namespace ClinicFlow.Domain.Entities;

public class Doctor
{
    public Guid Id {get; private set;}
    public string FullName {get; private set;} = string.Empty;
    public string Specialty {get; private set;} = string.Empty;
    public decimal ConsultationFee {get; private set;} // سعر الكشفية

    // ربط الطبيب بحسابه في نظام الصلاحيات (Identity) مستقبلاً
    public string? UserId {get; private set;}

    // العلاقة مع العيادة
    public Guid ClinicId {get; private set;}
    public Clinic Clinic { get; private set; } = null!;

    private Doctor() {}

    public Doctor(string fullName, string specialty, decimal consultationFee, Guid clinicId)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Specialty = specialty;
        ConsultationFee = consultationFee;
        ClinicId = clinicId;
    }
}