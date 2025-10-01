using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;
using DigitalPIR.Client.DTOs.Supplier;
using DigitalPIR.Server.Models;

namespace DigitalPIR.Client.Services.SupplierService
{
    public interface ISupplierService
    {
        Task<List<Supplier>?> GetSuppliers();
        Task<Supplier> GetSupplierById(int id);
        Task<Supplier> CreateSupplier(Supplier supplier);
        Task<Supplier> UpdateSupplier(Supplier supplier);
        Task<ServiceResponse<bool>> AddSupplierUserInfoToSupplier(SupplierUserInfo supplierUserInfo, int supplierId, string type);
        Task<ServiceResponse<bool>> UpdateSupplierUserInfo(SupplierUserInfo supplierUserInfo);
        Task<ServiceResponse<bool>> DeleteSupplierUserInfo(int supplierUserInfoId, int supplierId, string type);
        Task<bool> DeleteSupplier(Supplier supplier);
        Task<List<Users>?> GetAdditionalWPsToBeNotified(int supplierID);
        Task<bool> SetAdditionalWPsToBeNotified(AdditionalWindowPersonToBeNotified addWp);

    }
}
