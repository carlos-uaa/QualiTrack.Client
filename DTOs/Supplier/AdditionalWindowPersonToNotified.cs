namespace DigitalPIR.Client.DTOs.Supplier
{
    public class AdditionalWindowPersonToBeNotified
    {
        public int SupplierID { get; }
        public List<int> UserIds { get; }

        public AdditionalWindowPersonToBeNotified(int supplierID, List<int> userIds)
        {
            SupplierID = supplierID;
            UserIds = userIds;
        }
    }
}
