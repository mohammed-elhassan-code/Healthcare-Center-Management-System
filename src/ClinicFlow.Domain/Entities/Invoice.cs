using ClinicFlow.Domain.Enums;

namespace ClinicFlow.Domain.Entities;

public class Invoice
{
    public Guid Id { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public PaymentMethod? Method { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }

    public Guid AppointmentId { get; private set; }
    public Appointment Appointment { get; private set; } = null!;

    private Invoice() { }

    public Invoice(Guid appointmentId, decimal amount)
    {
        Id = Guid.NewGuid();
        AppointmentId = appointmentId;
        Amount = amount;
        Status = PaymentStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsPaid(PaymentMethod method)
    {
        Status = PaymentStatus.Paid;
        Method = method;
        PaidAtUtc = DateTime.UtcNow;
    }
}
