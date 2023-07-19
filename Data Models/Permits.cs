namespace DigitalPIR.Client.DataModels
{
    public class Permits
    {
        public int PermitID { get; set; }
        public bool View { get; set; }
        public bool Create { get; set; }
        public bool Update { get; set; }
        public bool Deactivate { get; set; }
        public bool Delete { get; set; }

        public void set(int V, int C, int U, int DA, int D)
        {
            View = Convert.ToBoolean(V);
            Create = Convert.ToBoolean(C);
            Update = Convert.ToBoolean(U);
            Deactivate = Convert.ToBoolean(DA);
            Delete = Convert.ToBoolean(D);
        }
    }
}
