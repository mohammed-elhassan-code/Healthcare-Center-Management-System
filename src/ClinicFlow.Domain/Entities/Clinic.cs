namespace ClinicFlow.Domain.Entities;

public class Clinic
{
    public Guid Id {get; private set;}
    public string Name {get; private set;} = string.Empty;
    public string Description {get; private set;} = string.Empty;
    public bool IsActive {get; private set;}

    
    // العلاقات (Navigation Properties)
    public ICollection<Doctor> Doctors {get; private set;} = new List<Doctor>();
    private Clinic() {} // مطلوب لـ EF Core

    public Clinic(string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        IsActive = true;
    }
}