using System;
using System.Runtime.Serialization;

namespace ServicioBiblioteca_SW
{
    [DataContract]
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

        [DataMember]
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        [DataMember]
        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }

        [DataMember]
        public int NLibros
        {
            get { return nLibros; }
            set { nLibros = value; }
        }
    }
}

