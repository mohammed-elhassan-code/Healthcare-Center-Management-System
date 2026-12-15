using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Domain.Entities;
using MediatR;

namespace ClinicFlow.Application.Features.Patients.Commands.CreatePatient;

public record CreatePatientCommand(
    string FullName, 
    string PhoneNumber, 
    DateOnly DateOfBirth) : IRequest<Guid>;

public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreatePatientCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        var patient = new Patient(request.FullName, request.PhoneNumber, request.DateOfBirth);

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync(cancellationToken);

        return patient.Id;
    }
}
