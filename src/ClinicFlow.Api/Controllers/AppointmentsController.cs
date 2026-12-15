using ClinicFlow.Application.Features.Appointments.Commands.BookAppointment;
using ClinicFlow.Application.Features.Appointments.Queries.GetAppointments;
using ClinicFlow.Application.Features.Invoices.Commands.PayInvoice;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await sender.Send(new GetAppointmentsQuery()));

    [HttpPost]
    public async Task<IActionResult> Create(BookAppointmentCommand command) => Ok(await  sender.Send(command));

    [HttpPost("pay-invoice")]
    public async Task<IActionResult> PayInvoice(PayInvoiceCommand command) => Ok(await sender.Send(command));
}