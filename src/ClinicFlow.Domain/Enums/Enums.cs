namespace ClinicFlow.Domain.Enums;

public enum AppointmentStatus
{
     Scheduled = 1, // محجوز
    Completed = 2, // مكتمل
    Cancelled = 3  // ملغي
}

public enum PaymentStatus
{
    Pending = 1,   // بانتظار الدفع
    Paid = 2,      // مدفوع
    Refunded = 3   // مسترجع
}

public enum PaymentMethod
{
    
    Cash = 1,      // نقدي
    Card = 2,      // بطاقة بنكية
    Transfer = 3   // تحويل بنكي
}