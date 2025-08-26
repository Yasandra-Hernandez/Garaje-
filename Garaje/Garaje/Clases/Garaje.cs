using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garaje.Clases
{
    public class Garaje
    {
        public int NumeroGaraje { get; set; }
        public string Descripcion { get; set; }
        public int CapacidadEspacios { get; set; }
        public int EspaciosOcupados { get; set; }
       
        public Garaje(int numeroGaraje, string descripcion, int capacidadEspacios, int espaciosOcupados)
        {
            NumeroGaraje = numeroGaraje;
            Descripcion = descripcion;
            CapacidadEspacios = capacidadEspacios;
            EspaciosOcupados = espaciosOcupados;
        }


        public int ObtenerEspaciosDisponibles()
        {
            return CapacidadEspacios - EspaciosOcupados;
        }

        public void OcuparEspacios(int espaciosSolicitados)
        {
           
            EspaciosOcupados = EspaciosOcupados + espaciosSolicitados;
        }


    }
}
