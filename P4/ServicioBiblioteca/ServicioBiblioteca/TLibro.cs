using System;
using System.Runtime.Serialization;

namespace ServicioBiblioteca_SW
{
    [DataContract]
    public class TLibro
    {
        private string isbn;
        private string titulo;
        private string autor;
        private int anio;
        private string pais;
        private string idioma;
        private int noLibros;
        private int noPrestados;
        private int noListaEspera;

        public TLibro()
        {
            isbn = "";
            titulo = "";
            autor = "";
            anio = 0;
            pais = "";
            idioma = "";
            noLibros = 0;
            noPrestados = 0;
            noListaEspera = 0;
        }

        public TLibro(string isbn, string titulo, string autor, int anio, string pais, string idioma, int noLibros, int noPrestados, int noListaEspera)
        {
            this.isbn = isbn;
            this.titulo = titulo;
            this.autor = autor;
            this.anio = anio;
            this.pais = pais;
            this.idioma = idioma;
            this.noLibros = noLibros;
            this.noPrestados = noPrestados;
            this.noListaEspera = noListaEspera;
        }

        [DataMember]
        public string Isbn
        {
            get { return isbn; }
            set { isbn = value; }
        }

        [DataMember]
        public string Titulo
        {
            get { return titulo; }
            set { titulo = value; }
        }

        [DataMember]
        public string Autor
        {
            get { return autor; }
            set { autor = value; }
        }

        [DataMember]
        public int Anio
        {
            get { return anio; }
            set { anio = value; }
        }

        [DataMember]
        public string Pais
        {
            get { return pais; }
            set { pais = value; }
        }

        [DataMember]
        public string Idioma
        {
            get { return idioma; }
            set { idioma = value; }
        }

        [DataMember]
        public int NoLibros
        {
            get { return noLibros; }
            set { noLibros = value; }
        }

        [DataMember]
        public int NoPrestados
        {
            get { return noPrestados; }
            set { noPrestados = value; }
        }

        [DataMember]
        public int NoListaEspera
        {
            get { return noListaEspera; }
            set { noListaEspera = value; }
        }

        // en wcf el cliente no tiene esta clase tiene una copia generada q solo tiene las propiedades
        // por eso Mostrar se pone en el cliente como metodo static


        /*public void Mostrar(int Pos, bool Cabecera)
        {
            if (Cabecera)
            {
                Console.WriteLine(String.Format("{0,-5}{1,-58}{2,-18}{3,-4}{4,-4}{5,-4}", "POS", "TÍTULO", "ISBN", "DIS", "PRE", "RES"));
                Console.WriteLine(String.Format("     {0,-30}{1,-28}{2,-12}", "AUTOR", "PAIS (IDIOMA)", "AÑO"));
                for (int i = 0; i < 93; i++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            Console.WriteLine(String.Format("{0,-5}{1,-58}{2,-18}{3,-4}{4,-4}{5,-4}", Pos + 1, titulo, isbn, noLibros, noPrestados, noListaEspera));
            Console.WriteLine(String.Format("     {0,-30}{1,-28}{2,-12}", autor, pais + " (" + idioma + ")", anio));
        }*/
    }
}
