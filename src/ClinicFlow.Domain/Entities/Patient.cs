namespace ClinicFlow.Domain.Entities;

public class Patient
{
    public Guid Id {get; private set;}
    public string FullName {get; private set;} = string.Empty;
    public string PhoneNumber {get; private set;} = string.Empty;
    public DateOnly DateOfBirth {get; private set;}

    private Patient() {}

    public Patient(string fullName, string phoneNumber, DateOnly dateOfBirth)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        PhoneNumber = phoneNumber; 
        DateOfBirth = dateOfBirth;
    }
}