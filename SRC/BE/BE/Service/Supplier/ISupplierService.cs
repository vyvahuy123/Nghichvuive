using System.Collections.Generic;
using BE.Models;

namespace BE.Service.Suppliers
{
    public interface ISupplierService
    {
        List<Supplier> GetAllSupplier();
        bool AddSupplier(Supplier supplier);
        bool UpdateSupplier(Supplier supplier);
        bool RemoveSupplier(Supplier supplier);
    }
}
