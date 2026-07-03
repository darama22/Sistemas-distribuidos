using System;
using System.Collections.Generic;
using System.IO;


namespace P3_Libreria
{
    public class GestorBibliotecaServidor : MarshalByRefObject, GestorBibliotecario_inf
    {

        private int IdAdmin = -1;
        private int CampoOrdenacion = 0;

        //uso list porq es la estructura de datos q mas se parece a ArrayList de java
        //porq en c# arrayList guarda objetos genericos (ArrayList<object>) 
        private List<TRepositorio> repositorios = new List<TRepositorio>();

        // ruta donde estan los ficheros de datos del servidor(lo uso en FileStream)
        private string path;

        public GestorBibliotecaServidor()
        {
            try
            {
                //metodo pa obtener el directorio (como dijo el profesor)
                path = Path.Combine(Directory.GetCurrentDirectory(), "..\\..\\");
                path += "\\";
                
                //Console.WriteLine("Path: " + path);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error en el path: " + ex.Message);
            }
        }

        //código para Ordenar una estructura de datos que tenga definido el método sort.
        //********************************************************************************
        private void ordenar(List<TLibro> Libros)
        {
            Libros.Sort(delegate (TLibro o1, TLibro o2)
            {
                int C = 0;
                switch (CampoOrdenacion)
                {
                    case 0:
                        C = o1.getIsbn().CompareTo(o2.getIsbn());
                        break;
                    case 1:
                        C = o1.getTitulo().CompareTo(o2.getTitulo());
                        break;
                    case 2:
                        C = o1.getAutor().CompareTo(o2.getAutor());
                        break;
                    case 3:
                        C = o1.getAnio().CompareTo(o2.getAnio());
                        break;
                    case 4:
                        C = o1.getPais().CompareTo(o2.getPais());
                        break;
                    case 5:
                        C = o1.getIdioma().CompareTo(o2.getIdioma());
                        break;
                    case 6:
                        C = o1.getNoLibros().CompareTo(o2.getNoLibros());
                        break;
                    case 7:
                        C = o1.getNoPrestados().CompareTo(o2.getNoPrestados());
                        break;
                    case 8:
                        C = o1.getNoListaEspera().CompareTo(o2.getNoListaEspera());
                        break;
                }
                return C;
            });
        }

        public int Conexion(string Passwd)
        {

            if (IdAdmin != -1)
            {
                return -1;
            }

            if (Passwd != "5634989")
            {
                return -2;
            }

            Random r = new Random();
            IdAdmin = r.Next(1000000) + 1;

            return IdAdmin;
        }

        public bool Desconexion(int Ida)
        {

            if (IdAdmin == -1)
            {
                return false;
            }

            if (IdAdmin != Ida)
            {
                return false;
            }

            IdAdmin = -1;

            return true;
        }

        public int AbrirRepositorio(int Ida, string NomFichero)
        {

            if (IdAdmin == -1)
            {
                return -1;
            }

            if (IdAdmin != Ida)
            {
                return -1;
            }

            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio rep = repositorios[i];
                if (rep.fichero.Equals(NomFichero))
                {
                    return -2;
                }
            }

            try
            {

                string aux = Path.Combine(path, NomFichero);


                //abro el fichero en modo lectura
                using (FileStream fileS = new FileStream(aux, FileMode.OpenOrCreate, FileAccess.Read))
                using (BinaryReader fichero = new BinaryReader(fileS))
                {

                    if (fileS.Length == 0)
                    {
                        return 0;
                    }

                    int cont = fichero.ReadInt32();

                    string nom = fichero.ReadString();
                    string direc = fichero.ReadString();

                    TRepositorio repoTemp = new TRepositorio(nom, direc, NomFichero);

                    for (int i = 0; i < cont; i++)
                    {

                        TLibro l = new TLibro();

                        string isbn = fichero.ReadString();
                        l.setIsbn(isbn);

                        string titulo = fichero.ReadString();
                        l.setTitulo(titulo);

                        string autor = fichero.ReadString();
                        l.setAutor(autor);

                        int anio = fichero.ReadInt32();
                        l.setAnio(anio);

                        string pais = fichero.ReadString();
                        l.setPais(pais);

                        string idioma = fichero.ReadString();
                        l.setIdioma(idioma);

                        int noLibros = fichero.ReadInt32();
                        l.setNoLibros(noLibros);

                        int noPrestados = fichero.ReadInt32();
                        l.setNoPrestados(noPrestados);

                        int noListaEspera = fichero.ReadInt32();
                        l.setNoListaEspera(noListaEspera);

                        repoTemp.libros.Add(l);
                    }

                    ordenar(repoTemp.libros);
                    repositorios.Add(repoTemp);

                    return 1;
                }

            }
            catch (Exception e)
            {

                Console.WriteLine("ERROR al abrir el repositorio: " + e.Message);

                return 0;
            }
        }

        public int GuardarRepositorio(int Ida, int Repo)
        {

            if (IdAdmin == -1)
            {
                return -1;
            }

            if (IdAdmin != Ida)
            {
                return -1;
            }

            if (Repo == -1)
            {
                for (int i = 0; i < repositorios.Count; i++)
                {
                    TRepositorio r = repositorios[i];
                    bool Ok = guardar(r);
                    if (Ok == false)
                    {
                        return 0;
                    }
                }
                return 1;
            }

            if (Repo < 0 || Repo >= repositorios.Count)
            {
                return -2;
            }

            TRepositorio rep = repositorios[Repo];
            bool resultado = guardar(rep);

            if (resultado == true)
            {
                return 1;
            }

            return 0;
        }

        public int NRepositorios(int Ida)
        {

            if (IdAdmin == -1)
            {
                return -1;
            }

            if (IdAdmin != Ida)
            {
                return -1;
            }

            return repositorios.Count;
        }

        public TDatosRepositorio DatosRepositorio(int Ida, int Repo)
        {

            if (IdAdmin == -1)
            {
                return null;
            }

            if (IdAdmin != Ida)
            {
                return null;
            }

            if (Repo < 0 || Repo >= repositorios.Count)
            {
                return new TDatosRepositorio();
            }

            TRepositorio r = repositorios[Repo];

            string nombre = r.nombre;
            string dir = r.direccion;
            int nLibros = r.libros.Count;

            return new TDatosRepositorio(nombre, dir, nLibros);
        }

        public int NuevoLibro(int Ida, TLibro Libro, int Repo)
        {

            if (IdAdmin == -1)
            {
                return -1;
            }

            if (IdAdmin != Ida)
            {
                return -1;
            }

            if (Repo < 0 || Repo >= repositorios.Count)
            {
                return -2;
            }

            bool repetido = false;

            // buscamos si ya existe el libro pa no repetirlo
            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio rep = repositorios[i];


                for (int j = 0; j < rep.libros.Count; j++)
                {
                    TLibro lib = rep.libros[j];
                    if (lib.getIsbn().Equals(Libro.getIsbn()))
                    {
                        repetido = true;
                    }
                }
            }

            if (repetido)
            {
                return 0;
            }

            repositorios[Repo].libros.Add(Libro);
            /* Libro.setNoLibros(1); */
            ordenar(repositorios[Repo].libros);

            return 1;
        }

        public int Comprar(int Ida, string Isbn, int NoLibros)
        {

            if (IdAdmin == -1)
            {
                return -1;
            }

            if (IdAdmin != Ida)
            {
                return -1;
            }

            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio rep = repositorios[i];
                for (int j = 0; j < rep.libros.Count; j++)
                {
                    TLibro lib = rep.libros[j];

                    if (lib.getIsbn().Equals(Isbn))
                    {

                        // sumamos los q se compran al stock
                        int actual = lib.getNoLibros();
                        lib.setNoLibros(actual + NoLibros);

                        int espera = lib.getNoListaEspera();
                        int disponibles = lib.getNoLibros();

                        // cuantos de la lista de espera se pueden atender
                        int cant;
                        if (espera < disponibles)
                        {
                            cant = espera;
                        }
                        else
                        {
                            cant = disponibles;
                        }

                        lib.setNoListaEspera(lib.getNoListaEspera() - cant);
                        lib.setNoLibros(lib.getNoLibros() - cant);
                        lib.setNoPrestados(lib.getNoPrestados() + cant);

                        ordenar(rep.libros);
                        return 1;
                    }
                }
            }

            return 0;
        }

        public int Retirar(int Ida, string Isbn, int NoLibros)
        {

            if (IdAdmin == -1)
            {
                return -1;
            }

            if (IdAdmin != Ida)
            {
                return -1;
            }

            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio rep = repositorios[i];
                for (int j = 0; j < rep.libros.Count; j++)
                {

                    TLibro lib = rep.libros[j];

                    if (lib.getIsbn().Equals(Isbn))
                    {

                        int disponibles = lib.getNoLibros();

                        if (disponibles < NoLibros)
                        {
                            return 2;
                        }

                        lib.setNoLibros(disponibles - NoLibros);
                        ordenar(rep.libros);
                        return 1;
                    }
                }
            }

            return 0;
        }

        public bool Ordenar(int Ida, int Campo)
        {

            if (IdAdmin == -1)
            {
                return false;
            }

            if (IdAdmin != Ida)
            {
                return false;
            }

            CampoOrdenacion = Campo;

            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio rep = repositorios[i];
                ordenar(rep.libros);
            }

            return true;
        }

        public int NLibros(int Repo)
        {

            if (Repo == -1)
            {
                int total = 0;

                for (int i = 0; i < repositorios.Count; i++)
                {
                    TRepositorio rep = repositorios[i];
                    total = total + rep.libros.Count;
                }
                return total;
            }

            if (Repo < 0 || Repo >= repositorios.Count)
            {
                return -1;
            }

            return repositorios[Repo].libros.Count;
        }

        public int Buscar(int Ida, string Isbn)
        {

            if (IdAdmin == -1)
            {
                return -1;
            }

            if (IdAdmin != Ida)
            {
                return -1;
            }

            // creo el List de mezcla con todos los repositorios y todos los libros
            List<TLibro> mezcla = new List<TLibro>();
            for (int i = 0; i < repositorios.Count; i++)
            {

                TRepositorio rep = repositorios[i];
                for (int j = 0; j < rep.libros.Count; j++)
                {
                    mezcla.Add(rep.libros[j]);
                }
            }
            // ordeno la mezcla
            ordenar(mezcla);

            int posEncontrada = -2;

            for (int i = 0; i < mezcla.Count; i++)
            {
                TLibro l = mezcla[i];

                string isbnActual = l.getIsbn();
                if (isbnActual.Equals(Isbn))
                {
                    posEncontrada = i;
                }
            }

            return posEncontrada;
        }

        public TLibro Descargar(int Ida, int Repo, int Pos)
        {

            List<TLibro> lista;

            if (Repo == -1)
            {
                // creo el List de mezcla con todos los repositorios y todos los libros
                List<TLibro> lista2 = new List<TLibro>();
                for (int i = 0; i < repositorios.Count; i++)
                {
                    TRepositorio rep = repositorios[i];
                    for (int j = 0; j < rep.libros.Count; j++)
                    {
                        lista2.Add(rep.libros[j]);
                    }
                }
                // ordeno la mezcla
                ordenar(lista2);
                // y la asigno a lista
                lista = lista2;

            }
            else
            {
                if (Repo < 0 || Repo >= repositorios.Count)
                {
                    return null;
                }
                lista = repositorios[Repo].libros;
            }

            if (Pos < 0 || Pos >= lista.Count)
            {
                return null;
            }

            TLibro l = lista[Pos];

            string isbn = l.getIsbn();
            string titulo = l.getTitulo();
            string autor = l.getAutor();
            int anio = l.getAnio();
            string pais = l.getPais();
            string idioma = l.getIdioma();
            int noLibros = l.getNoLibros();
            int noPrestados = l.getNoPrestados();
            int noListaEspera = l.getNoListaEspera();

            TLibro copia = new TLibro(isbn, titulo, autor, anio, pais, idioma, noLibros, noPrestados, noListaEspera);

            // si no es admin ocultamos algunos datos
            if (IdAdmin == -1 || IdAdmin != Ida)
            {
                copia.setNoPrestados(0);
                copia.setNoListaEspera(0);
            }

            return copia;
        }

        public int Prestar(int Pos)
        {

            // creo el List de mezcla con todos los repositorios y todos los libros
            List<TLibro> mezcla = new List<TLibro>();
            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio rep = repositorios[i];
                for (int j = 0; j < rep.libros.Count; j++)
                {
                    mezcla.Add(rep.libros[j]);
                }
            }
            // ordeno la mezcla
            ordenar(mezcla);

            if (Pos < 0)
            {
                return -1;
            }

            if (Pos >= mezcla.Count)
            {
                return -1;
            }

            TLibro libro = mezcla[Pos];

            int disponibles = libro.getNoLibros();

            if (disponibles > 0)
            {
                // le resto porq hay uno menos
                libro.setNoLibros(disponibles - 1);
                // y se suma uno a prestados
                libro.setNoPrestados(libro.getNoPrestados() + 1);
            }
            else
            {
                libro.setNoListaEspera(libro.getNoListaEspera() + 1);
            }

            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio r = repositorios[i];

                if (r.libros.Contains(libro))
                {
                    ordenar(r.libros);
                    break;
                }
            }

            if (libro.getNoPrestados() > 0)
            {
                return 1;
            }

            return 0;
        }

        public int Devolver(int Pos)
        {

            // creo el List de mezcla con todos los repositorios y todos los libros
            List<TLibro> mezcla = new List<TLibro>();
            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio rep = repositorios[i];
                for (int j = 0; j < rep.libros.Count; j++)
                {
                    mezcla.Add(rep.libros[j]);
                }
            }
            ordenar(mezcla);



            if (Pos < 0)
            {
                return -1;
            }

            if (Pos >= mezcla.Count)
            {
                return -1;
            }

            TLibro libro = mezcla[Pos];
            int codigo;

            int enEspera = libro.getNoListaEspera();
            int prestados = libro.getNoPrestados();

            if (enEspera > 0)
            {

                libro.setNoListaEspera(enEspera - 1);
                libro.setNoPrestados(prestados + 1);
                codigo = 0;

            }
            else if (prestados > 0)
            {

                // quitamos 1 de los libros prstados y lo sumamos a los disponibles en stock
                libro.setNoPrestados(prestados - 1);
                libro.setNoLibros(libro.getNoLibros() + 1);

                codigo = 1;

            }
            else
            {
                return 2;
            }

            for (int i = 0; i < repositorios.Count; i++)
            {
                TRepositorio rep = repositorios[i];

                if (rep.libros.Contains(libro))
                {
                    ordenar(rep.libros);
                    // break;
                }
            }

            return codigo;
        }

        // funcion auxiliar pa guardar los repositorios
        public bool guardar(TRepositorio rep)
        {

            if (rep == null)
            {
                return false;
            }

            if (rep.fichero == null)
            {
                return false;
            }

            if (rep.fichero.Equals(""))
            {
                return false;
            }

            try
            {

                string rutaCompleta = Path.Combine(path, rep.fichero);

                //creo el fichero y lo abro en modo escritura
                using (FileStream fileS = new FileStream(rutaCompleta, FileMode.Create, FileAccess.Write))
                using (BinaryWriter fichero = new BinaryWriter(fileS))
                {

                    int numLibros = rep.libros.Count;
                    fichero.Write(numLibros);
                    fichero.Write(rep.nombre);
                    fichero.Write(rep.direccion);

                    for (int i = 0; i < rep.libros.Count; i++)
                    {

                        TLibro l = rep.libros[i];

                        fichero.Write(l.getIsbn());
                        fichero.Write(l.getTitulo());
                        fichero.Write(l.getAutor());
                        fichero.Write(l.getAnio());
                        fichero.Write(l.getPais());
                        fichero.Write(l.getIdioma());
                        fichero.Write(l.getNoLibros());
                        fichero.Write(l.getNoPrestados());
                        fichero.Write(l.getNoListaEspera());
                    }
                }

                return true;

            }
            catch (Exception e)
            {
                return false;
            }
        }

        // sobrescribo el metodo InitializeLifetimeService para q el objeto no se destruya
        // osea q tiene tiempo infinito en memoria porq como es null no se reinicia el contador
        public override object InitializeLifetimeService()
        {
            return null;
        }



    }
}


