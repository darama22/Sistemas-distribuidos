using System;

namespace P3_Libreria
{
    [Serializable]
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

        public string getIsbn()
        {
            return isbn;
        }

        public string getTitulo()
        {
            return titulo;
        }

        public string getAutor()
        {
            return autor;
        }

        public int getAnio()
        {
            return anio;
        }

        public string getPais()
        {
            return pais;
        }

        public string getIdioma()
        {
            return idioma;
        }

        public int getNoLibros()
        {
            return noLibros;
        }

        public int getNoPrestados()
        {
            return noPrestados;
        }

        public int getNoListaEspera()
        {
            return noListaEspera;
        }

        public void setIsbn(string isbn)
        {
            this.isbn = isbn;
        }

        public void setTitulo(string titulo)
        {
            this.titulo = titulo;
        }

        public void setAutor(string autor)
        {
            this.autor = autor;
        }

        public void setAnio(int anio)
        {
            this.anio = anio;
        }

        public void setPais(string pais)
        {
            this.pais = pais;
        }

        public void setIdioma(string idioma)
        {
            this.idioma = idioma;
        }

        public void setNoLibros(int noLibros)
        {
            this.noLibros = noLibros;
        }

        public void setNoPrestados(int noPrestados)
        {
            this.noPrestados = noPrestados;
        }

        public void setNoListaEspera(int noListaEspera)
        {
            this.noListaEspera = noListaEspera;
        }

        public void Mostrar(int Pos, bool Cabecera)
        {
            if (Cabecera)
            {
                Console.WriteLine(String.Format("{0,-5}{1,-58}{2,-18}{3,-4}{4,-4}{5,-4}",
                                        "POS", "TÍTULO", "ISBN", "DIS", "PRE", "RES"));
                Console.WriteLine(String.Format("     {0,-30}{1,-28}{2,-12}",
                                              "AUTOR", "PAIS (IDIOMA)", "AÑO"));
                for (int i = 0; i < 93; i++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            Console.WriteLine(String.Format("{0,-5}{1,-58}{2,-18}{3,-4}{4,-4}{5,-4}",
                                       Pos + 1, titulo, isbn, noLibros, noPrestados, noListaEspera));
            Console.WriteLine(String.Format("     {0,-30}{1,-28}{2,-12}", autor, pais + " (" + idioma + ")", anio));
        }



    }
}
