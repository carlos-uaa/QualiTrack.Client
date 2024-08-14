using Microsoft.AspNetCore.Components.Forms;

namespace DigitalPIR.Client.Data_Models
{
    public class FileToDisplay
    {
        public string name { get; set; }
        public string ftype { get; set; }
        public string message { get; set; }
        public IBrowserFile File { get; set; } // Agregado para almacenar el archivo
        public byte[] FileContent { get; set; }
    }
}
