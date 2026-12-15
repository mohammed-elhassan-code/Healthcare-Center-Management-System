using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Domain.Entities;
using MediatR;

namespace ClinicFlow.Application.Features.Clinics.Commands.CreateClinic;

// 1. البيانات المطلوبة لتنفيذ الأمر
public record CreateClinicCommand(string Name, string Description) : IRequest<Guid>;

// 2. المعالج (Handler) الذي ينفذ منطق العمل
public class CreateClinicCommandHandler : IRequestHandler<CreateClinicCommand , Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateClinicCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateClinicCommand request , CancellationToken cancellationToken)
    {
        var clinic = new Clinic(request.Name , request.Description);

        _context.Clinics.Add(clinic);

        await _context.SaveChangesAsync(cancellationToken);

        return clinic.Id;
    }
}