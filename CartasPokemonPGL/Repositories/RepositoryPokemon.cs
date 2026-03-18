using CartasPokemonPGL.Models;

using System.Xml.Linq;

namespace CartasPokemonPGL.Repositories
{
    public class RepositoryPokemon
    {
        private XDocument document;

        public RepositoryPokemon()
        {
            string resourceName = "CartasPokemonPGL.pokemon.xml";
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);
            this.document = XDocument.Load(stream);
        }

        public List<Carta> GetCartasAsync()
        {
            var consulta = from datos in this.document.Descendants("card")
                           select datos;

            List<Carta> cards = new List<Carta>();

            foreach (var tag in consulta)
            {
                Carta c = new Carta();

                c.Nombre = (string?)tag.Element("name");

                var setRarity = tag.Elements("set").FirstOrDefault(s => s.Attribute("rarity") != null);
                if (setRarity != null)
                {
                    c.Rareza = (string?)setRarity.Attribute("rarity");
                    c.NombreRareza = (string?)setRarity;
                }

                var setPic = tag.Elements("set").FirstOrDefault(s => s.Attribute("picURL") != null);
                if (setPic != null)
                {
                    c.Imagen = (string?)setPic.Attribute("picURL");
                    c.NombreImagen = (string?)setPic;
                }

                Propiedad props = new Propiedad();
                var propTag = tag.Element("prop");
                if (propTag != null)
                {
                    props.MainType = (string?)propTag.Element("maintype");
                    props.Tipo = (string?)propTag.Element("type");
                    props.Pt = (int?)propTag.Element("pt") ?? 0;
                    props.EvolvesFrom = (string?)propTag.Element("Evolves_From");
                    props.EvolvesTo = (string?)propTag.Element("Evolves_To");
                }

                c.Propiedades = props;

                cards.Add(c);
            }

            return cards;
        }


        public List<Carta> GetCartasByNameAsync(string nombre)
        {
            var consulta = from datos in this.document.Descendants("card")
                           where datos.Element("name").Value.Contains(nombre)
                           select datos;

            List<Carta> cards = new List<Carta>();

            foreach (var tag in consulta)
            {
                Carta c = new Carta();

                c.Nombre = (string?)tag.Element("name");

                var setRarity = tag.Elements("set").FirstOrDefault(s => s.Attribute("rarity") != null);
                if (setRarity != null)
                {
                    c.Rareza = (string?)setRarity.Attribute("rarity");
                    c.NombreRareza = (string?)setRarity;
                }

                var setPic = tag.Elements("set").FirstOrDefault(s => s.Attribute("picURL") != null);
                if (setPic != null)
                {
                    c.Imagen = (string?)setPic.Attribute("picURL");
                    c.NombreImagen = (string?)setPic;
                }

                Propiedad props = new Propiedad();
                var propTag = tag.Element("prop");
                if (propTag != null)
                {
                    props.MainType = (string?)propTag.Element("maintype");
                    props.Tipo = (string?)propTag.Element("type");
                    props.Pt = (int?)propTag.Element("pt") ?? 0;
                    props.EvolvesFrom = (string?)propTag.Element("Evolves_From");
                    props.EvolvesTo = (string?)propTag.Element("Evolves_To");
                }

                c.Propiedades = props;

                cards.Add(c);
            }

            return cards;
        }
    }
}
