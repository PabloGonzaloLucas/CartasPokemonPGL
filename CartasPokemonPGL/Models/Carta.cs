namespace CartasPokemonPGL.Models
{
    public class Carta
    {
        public string Nombre { get; set; }
        public string Rareza { get; set; }
        public string NombreRareza { get; set; }
        public string Imagen { get; set; }
        public string NombreImagen { get; set; }
        public Propiedad Propiedades { get; set; }
    }
}
