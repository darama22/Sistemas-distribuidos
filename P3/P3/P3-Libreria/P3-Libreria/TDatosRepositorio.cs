using System;

namespace P3_Libreria
{
    [Serializable]
    public class TDatosRepositorio
    {
        private string nombre;
        private string direccion;
        private int nLibros;

        public TDatosRepositorio()
        {
            nombre = "???";
            direccion = "";
            nLibros = 0;
        }

        public TDatosRepositorio(string nombre, string direccion, int nLibros)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.nLibros = nLibros;
        }

        public string getNombre()
        {
            return nombre;
        }

        public string getDireccion()
        {
            return direccion;
        }

        public int getNLibros()
        {
            return nLibros;
        }
    }
}
