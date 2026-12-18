using ClinicFlow.Application.Features.Appointments.Commands.BookAppointment;
using ClinicFlow.Application.Features.Appointments.Queries.GetAppointments;
using ClinicFlow.Application.Features.Invoices.Commands.PayInvoice;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ClinicFlow.Infrastructure.Identity;

namespace ClinicFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController(ISender sender) : ControllerBase
{
    [Authorize] // عرض المواعيد (GetAll) متاح للجميع
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await sender.Send(new GetAppointmentsQuery()));

    [Authorize(Roles = $"{Roles.Admin},{Roles.Receptionist}")] // حجز موعد (Book) متاح لـ المدير وموظف الاستقبال فقط
    [HttpPost]
    public async Task<IActionResult> Create(BookAppointmentCommand command) => Ok(await  sender.Send(command));

    [Authorize(Roles = $"{Roles.Admin},{Roles.Receptionist}")] // دفع فاتورة (PayInvoice) متاح لـ المدير وموظف الاستقبال فقط
    [HttpPost("pay-invoice")]
    public async Task<IActionResult> PayInvoice(PayInvoiceCommand command) => Ok(await sender.Send(command));
}