using System.Net.Http.Headers;
using ClinicFlow.Application.Features.Doctors.Commands.CreateDoctor;
using ClinicFlow.Application.Features.Doctors.Queries.GetDoctors;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ClinicFlow.Infrastructure.Identity;

namespace ClinicFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController(ISender sender) : ControllerBase
{
    [Authorize] // القراءة (GetAll) متاحة لأي موظف
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await sender.Send(new GetDoctorsQuery()));


    [Authorize(Roles = Roles.Admin)] // إضافة طبيب (Create) متاحة لـ مدير المركز فقط
    [HttpPost]
    public async Task<IActionResult> Create(CreateDoctorCommand command) => Ok(await sender.Send(command));
    
        
    
}