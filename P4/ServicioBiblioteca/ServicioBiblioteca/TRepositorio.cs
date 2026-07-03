using System;
using System.Collections.Generic;


namespace ServicioBiblioteca_SW
{

    public class TRepositorio
    {
        public string nombre;
        public string direccion;
        public string fichero;

        public List<TLibro> libros = new List<TLibro>();

        public TRepositorio(string nombre, string direccion, string fichero)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.fichero = fichero;
        }
    }
}
