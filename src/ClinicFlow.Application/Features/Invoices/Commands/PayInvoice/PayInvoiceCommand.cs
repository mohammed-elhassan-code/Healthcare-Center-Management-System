using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.Application.Features.Invoices.Commands.PayInvoice;

public record PayInvoiceCommand(Guid InvoiceId, PaymentMethod PaymentMethod) : IRequest<bool>;

public class PayInvoiceCommandHandler : IRequestHandler<PayInvoiceCommand, bool>
{
    private readonly IApplicationDbContext _contex;

    public PayInvoiceCommandHandler(IApplicationDbContext context)
    {
        _contex = context;
    }

    public async Task<bool> Handle(PayInvoiceCommand request, CancellationToken cancellationToken)
    {
        var Invoice = await _contex.Invoices
        .FirstOrDefaultAsync( i => i.Id == request.InvoiceId,cancellationToken)
        ?? throw new Exception("الفاتورة غير موجودة");

        Invoice.MarkAsPaid(request.PaymentMethod);
        await _contex.SaveChangesAsync(cancellationToken);

        return true;
    }
}