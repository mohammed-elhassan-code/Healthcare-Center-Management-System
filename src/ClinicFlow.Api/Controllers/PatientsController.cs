using ClinicFlow.Application.Features.Patients.Commands.CreatePatient;
using ClinicFlow.Application.Features.Patients.Queries.GetPatients;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ClinicFlow.Infrastructure.Identity;

namespace ClinicFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientController(ISender sender) : ControllerBase
{
    [Authorize] // القراءة متاحة للجميع 
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await sender.Send(new GetPatientsQuery()));

    [Authorize] // الإضافة متاحة للجميع
    [HttpPost]
    public async Task<IActionResult> Create(CreatePatientCommand command) => Ok(await sender.Send(command));
}