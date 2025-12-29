using BE.Models;

namespace BE.Service.Invoices
{
    public interface IInvoiceService
    {
        List<Invoice> GetAllInvoice();
        bool AddInvoice(Invoice invoice);
        bool UpdateInvoice(Invoice invoice);
        bool RemoveInvoice(Invoice invoice);
    }
}
