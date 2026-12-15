using ClinicFlow.Application.Features.Patients.Commands.CreatePatient;
using ClinicFlow.Application.Features.Patients.Queries.GetPatients;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await sender.Send(new GetPatientsQuery()));

    [HttpPost]
    public async Task<IActionResult> Create(CreatePatientCommand command) => Ok(await sender.Send(command));
}