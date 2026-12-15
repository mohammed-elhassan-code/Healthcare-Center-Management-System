using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Domain.Entities;
using MediatR;

namespace ClinicFlow.Application.Features.Doctors.Commands.CreateDoctor;

public record CreateDoctorCommand(
    string FullName,
    string Speciality,
    decimal ConsultationFee,
    Guid Id
) : IRequest<Guid>;

public class CreateDoctorCommandHandler : IRequestHandler<CreateDoctorCommand , Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateDoctorCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateDoctorCommand request , CancellationToken cancellationToken)
    {
        var doctor = new Doctor(
            request.FullName,
            request.Speciality,
            request.ConsultationFee,
            request.Id
        );

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync(cancellationToken);

        return doctor.Id;
    }
}