using ClinicFlow.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Doctors.Queries.GetDoctors;

public record DoctorDto(
    Guid Id,
    string FullName,
    String Speciality,
    decimal ConsultationFee,
    Guid ClinicId,
    string ClinicName
);

public record GetDoctorsQuery : IRequest<List<DoctorDto>>;

public class GetDoctorsQueryHandler : IRequestHandler<GetDoctorsQuery , List<DoctorDto>>
{
    private readonly IApplicationDbContext _context;

    public GetDoctorsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DoctorDto>> Handle(GetDoctorsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Doctors
        .AsNoTracking()
        .Select(d => new DoctorDto(
            d.Id,
            d.FullName,
            d.Specialty,
            d.ConsultationFee,
            d.ClinicId,
            d.Clinic.Name
        )).ToListAsync(cancellationToken);
    }
}