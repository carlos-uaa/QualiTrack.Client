using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.Services.SupplierService
{
    public interface ISupplierService
    {
        Task<List<Supplier>?> GetSuppliers();
        Task<Supplier> GetSupplierById(int id);
        Task<Supplier> CreateSupplier(Supplier supplier);
        Task<Supplier> UpdateSupplier(Supplier supplier);
        Task<bool> DeleteSupplier(Supplier supplier);

    }
}
