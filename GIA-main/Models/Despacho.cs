namespace GIA.Models
{
    public class Despacho
    {
        public int Id { get; set; }
        public string Guia { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
    }
}
