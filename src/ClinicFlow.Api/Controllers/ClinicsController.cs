using ClinicFlow.Application.Features.Clinics.Commands.CreateClinic;
using ClinicFlow.Application.Features.Clinics.Queries.GetClinics;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ClinicFlow.Infrastructure.Identity;

namespace ClinicFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClinicsController : ControllerBase
{
    private readonly ISender _sender;

    public ClinicsController(ISender sender)
    {
        _sender = sender;
    }


    [Authorize] // القراءة (GetAll) متاحة لأي موظف مسجل دخول
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _sender.Send(new GetClinicsQuery());
        return Ok(result);
    }

    [Authorize(Roles = Roles.Admin)] // إضافة عيادة (Create) متاحة لـ مدير المركز فقط
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClinicCommand command)
    {
        var id = await _sender.Send(command);
        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }
}