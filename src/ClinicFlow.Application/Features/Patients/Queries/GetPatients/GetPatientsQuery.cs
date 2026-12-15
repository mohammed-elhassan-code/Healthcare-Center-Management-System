using ClinicFlow.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Patients.Queries.GetPatients;

public record PatientDto(Guid Id, string FullName, string PhoneNumber, DateOnly DateOfBirth);

public record GetPatientsQuery : IRequest<List<PatientDto>>;

public class GetPatientsQueryHandler : IRequestHandler<GetPatientsQuery, List<PatientDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPatientsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDto>> Handle(GetPatientsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Patients
            .AsNoTracking()
            .Select(p => new PatientDto(p.Id, p.FullName, p.PhoneNumber, p.DateOfBirth))
            .ToListAsync(cancellationToken);
    }
}
