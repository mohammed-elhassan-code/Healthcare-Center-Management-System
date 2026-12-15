using System.Net.Http.Headers;
using ClinicFlow.Application.Features.Doctors.Commands.CreateDoctor;
using ClinicFlow.Application.Features.Doctors.Queries.GetDoctors;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await sender.Send(new GetDoctorsQuery()));

    [HttpPost]
    public async Task<IActionResult> Create(CreateDoctorCommand command) => Ok(await sender.Send(command));
    
        
    
}