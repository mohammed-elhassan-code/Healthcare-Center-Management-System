using ClinicFlow.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Clinics.Queries.GetClinics;

// 1. نموذج البيانات المرجعة للواجهة (DTO)
public record ClinicDto(Guid Id, string Name, String Description, bool IsActive, int DoctorsCount);

// 2. الاستعلام
public record GetClinicsQuery : IRequest<List<ClinicDto>>;

// 3. المعالج
public class GetClinicQueryHandler : IRequestHandler<GetClinicsQuery, List<ClinicDto>>
{
    private readonly IApplicationDbContext _contex;

    public GetClinicQueryHandler(IApplicationDbContext context)
    {
        _contex = context;
    }

    public async Task<List<ClinicDto>> Handle(GetClinicsQuery request, CancellationToken cancellationToken)
    {
        return await _contex.Clinics
        .AsNoTracking()
        .Select(c => new ClinicDto(
            c.Id,
            c.Name,
            c.Description,
            c.IsActive,
            c.Doctors.Count
        )).ToListAsync(cancellationToken);
    }
}
