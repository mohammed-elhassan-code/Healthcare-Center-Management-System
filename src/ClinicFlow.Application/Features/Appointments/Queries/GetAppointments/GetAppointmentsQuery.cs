using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Appointments.Queries.GetAppointments;

public record AppointmentDto(
    Guid Id,
    DateTime ScheduledAtUtc,
    AppointmentStatus Status,
    string ClinicName,
    string DoctorName,
    string PatientName,
    Guid? InvoiceId,
    decimal Amount,
    PaymentStatus? PaymentStatus);

public record GetAppointmentsQuery : IRequest<List<AppointmentDto>>;

public class GetAppointmentsQueryHandler : IRequestHandler<GetAppointmentsQuery, List<AppointmentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAppointmentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<AppointmentDto>> Handle(GetAppointmentsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Appointments
            .AsNoTracking()
            .OrderByDescending(a => a.ScheduledAtUtc)
            .Select(a => new AppointmentDto(
                a.Id,
                a.ScheduledAtUtc,
                a.Status,
                a.Clinic.Name,
                a.Doctor.FullName,
                a.Patient.FullName,
                a.Invoice != null ? a.Invoice.Id : null,
                a.Invoice != null ? a.Invoice.Amount : 0,
                a.Invoice != null ? a.Invoice.Status : null))
            .ToListAsync(cancellationToken);
    }
}
