using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class ResourceUri
    {
        public int Id { get; set; }
        public string Uri { get; set; } = null!;
        public string type { get; set; }
        public string Name { get; set; }
    }
}
