

namespace DigitalPIR.Client.DataModels
{
    public class ColateralDamage
    {
        public int ColateralDamageID { get; set; }
        public PartMaster Part { get; set; }
        public int QuantityDamaged { get; set; }
    }
}
