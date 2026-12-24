using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Appointments.Commands.BookAppointment;

public record BookAppointmentCommand(
    Guid ClinicId,
    Guid DoctorId,
    Guid PatientId,
    DateTime ScheduledAtUtc,
    string? Notes) : IRequest<Guid>;

public class BookAppointmentCommandHandler : IRequestHandler<BookAppointmentCommand, Guid>
{
    private readonly IApplicationDbContext _context;

   public  BookAppointmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(BookAppointmentCommand request, CancellationToken cancellationToken)
    {
        // 1. جلب الطبيب لمعرفة سعر الكشفية
        var doctor = await _context.Doctors
        .FirstOrDefaultAsync(d => d.Id == request.DoctorId, cancellationToken)
        ?? throw new Exception("الطبيب غير موجود");

        // 2. إنشاء الموعد بتوقيت UTC
        var appointment = new Appointment(
            request.ClinicId,
            request.DoctorId,
            request.PatientId,
            request.ScheduledAtUtc,
            request.Notes
        );

        // 3. إصدار الفاتورة تلقائياً بناءً على سعر كشفية الطبيب
        var invoice =new Invoice(appointment.Id , doctor.ConsultationFee);


        _context.Appointments.Add(appointment);
        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync(cancellationToken);
        
        return appointment.Id;

    }
}
