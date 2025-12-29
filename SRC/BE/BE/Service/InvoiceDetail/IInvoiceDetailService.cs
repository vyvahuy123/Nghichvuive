using BE.Models;

namespace BE.Service.InvoiceDetails
{
    public interface IInvoiceDetailService
    {
        List<InvoiceDetailService> GetAllInvoiceDetail();
        bool AddInvoiceDetail(InvoiceDetailService invoicedetail);
        bool UpdateInvoiceDetail(InvoiceDetailService invoicedetail);
        bool RemoveInvoiceDetail(InvoiceDetailService invoicedetail);
    }
}
