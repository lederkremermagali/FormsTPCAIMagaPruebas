using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoE.RendicionHDRMediaDistancia
{
    internal class RendicionHDRMediaDistanciaModel
    {
        
        public List<HojaDeRuta> HojasDeRuta { get; } = new()
        {
            new HojaDeRuta { IdHDR =1, Estado =""},
            new HojaDeRuta { IdHDR =2, Estado =""},
            new HojaDeRuta { IdHDR =3, Estado =""},
            new HojaDeRuta { IdHDR =4, Estado =""},
            new HojaDeRuta { IdHDR =5, Estado =""},
            new HojaDeRuta { IdHDR =6, Estado =""}
        };

        internal void ActualizarHDR(HojaDeRuta hdr)
        {
            bool encontrada = false;

            foreach (var hoja in HojasDeRuta)
            {
                if (hoja.IdHDR == hdr.IdHDR)
                {
                    hoja.Estado = hdr.Estado;
                    encontrada = true;
                    break;
                }
            }

            if (!encontrada)
            {
                MessageBox.Show("La Hoja de Ruta ingresada no existe.");
            }
        }
    }
}
