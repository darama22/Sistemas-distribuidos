using System;
using System.Collections.Generic;
using System.IO;
using System.ServiceModel;
using System.Runtime.Serialization;


namespace ServicioBiblioteca_SW
{
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, InstanceContextMode = InstanceContextMode.Single)]
    public class ServicioBiblioteca : IServicioBiblioteca
    {

        private int IdAdmin = -1;
        private int CampoOrdenacion = 0;

        //uso list porq es la estructura de datos q mas se parece a ArrayList de java
        //porq en c# arrayList guarda objetos genericos (ArrayList<object>) 
        private List<TRepositorio> repositorios = new List<TRepositorio>();

        // ruta donde estan los ficheros de datos del servidor(lo uso en FileStream)
        private string path;

        public ServicioBiblioteca()
        {
            try
            {
                path = Path.Combine(Directory.GetCurrentDirectory(), "..\\..\\");
                path += "\\";
                
                //Console.WriteLine("Path: " + path);
            }
            catch (IOException ex)
            {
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
                        C = o1.Isbn.CompareTo(o2.Isbn);
                        break;
                    case 1:
                        C = o1.Titulo.CompareTo(o2.Titulo);
                        break;
                    case 2:
                        C = o1.Autor.CompareTo(o2.Autor);
                        break;
                    case 3:
                        C = o1.Anio.CompareTo(o2.Anio);
                        break;
                    case 4:
                        C = o1.Pais.CompareTo(o2.Pais);
                        break;
                    case 5:
                        C = o1.Idioma.CompareTo(o2.Idioma);
                        break;
                    case 6:
                        C = o1.NoLibros.CompareTo(o2.NoLibros);
                        break;
                    case 7:
                        C = o1.NoPrestados.CompareTo(o2.NoPrestados);
                        break;
                    case 8:
                        C = o1.NoListaEspera.CompareTo(o2.NoListaEspera);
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



                using (FileStream fs = new FileStream(aux, FileMode.OpenOrCreate, FileAccess.Read))
                using (BinaryReader fich = new BinaryReader(fs))
                {

                    if (fs.Length == 0)
                    {
                        return 0;
                    }

                    int cont = fich.ReadInt32();

                    string nom = fich.ReadString();
                    string direc = fich.ReadString();

                    TRepositorio repoTemp = new TRepositorio(nom, direc, NomFichero);

                    for (int i = 0; i < cont; i++)
                    {

                        TLibro l = new TLibro();

                        string isbn = fich.ReadString();
                        l.Isbn = isbn;

                        string titulo = fich.ReadString();
                        l.Titulo = titulo;

                        string autor = fich.ReadString();
                        l.Autor = autor;

                        int anio = fich.ReadInt32();
                        l.Anio = anio;

                        string pais = fich.ReadString();
                        l.Pais = pais;

                        string idioma = fich.ReadString();
                        l.Idioma = idioma;

                        int noLibros = fich.ReadInt32();
                        l.NoLibros = noLibros;

                        int noPrestados = fich.ReadInt32();
                        l.NoPrestados = noPrestados;

                        int noListaEspera = fich.ReadInt32();
                        l.NoListaEspera = noListaEspera;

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
                // Console.WriteLine("buscando en: " + rep.nombre);

                for (int j = 0; j < rep.libros.Count; j++)
                {
                    TLibro lib = rep.libros[j];
                    if (lib.Isbn.Equals(Libro.Isbn))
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
            /* Libro.NoLibros = 1; */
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

                    if (lib.Isbn.Equals(Isbn))
                    {

                        // sumamos los q se compran al stock

                        lib.NoLibros = lib.NoLibros + NoLibros;

                        int espera = lib.NoListaEspera;
                        int disponibles = lib.NoLibros;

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

                        lib.NoListaEspera = lib.NoListaEspera - cant;
                        lib.NoLibros = lib.NoLibros - cant;
                        lib.NoPrestados = lib.NoPrestados + cant;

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

                    if (lib.Isbn.Equals(Isbn))
                    {

                        int disponibles = lib.NoLibros;

                        if (disponibles < NoLibros)
                        {
                            return 2;
                        }

                        lib.NoLibros = disponibles - NoLibros;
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

                string isbnActual = l.Isbn;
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

            string isbn = l.Isbn;
            string titulo = l.Titulo;
            string autor = l.Autor;
            int anio = l.Anio;
            string pais = l.Pais;
            string idioma = l.Idioma;
            int noLibros = l.NoLibros;
            int noPrestados = l.NoPrestados;
            int noListaEspera = l.NoListaEspera;

            TLibro copia = new TLibro(isbn, titulo, autor, anio, pais, idioma, noLibros, noPrestados, noListaEspera);

            // si no es admin ocultamos algunos datos
            if (IdAdmin == -1 || IdAdmin != Ida)
            {
                copia.NoPrestados = 0;
                copia.NoListaEspera = 0;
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

            int disponibles = libro.NoLibros;

            if (disponibles > 0)
            {
                // le resto porq hay uno menos
                libro.NoLibros = disponibles - 1;
                // y se suma uno a prestados
                libro.NoPrestados = libro.NoPrestados + 1;
            }
            else
            {
                libro.NoListaEspera = libro.NoListaEspera + 1;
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

            if (libro.NoPrestados > 0)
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

            int enEspera = libro.NoListaEspera;
            int prestados = libro.NoPrestados;

            if (enEspera > 0)
            {

                libro.NoListaEspera = enEspera - 1;
                libro.NoPrestados = prestados + 1;
                codigo = 0;

            }
            else if (prestados > 0)
            {

                // quitamos 1 de los libros prstados y lo sumamos a los disponibles en stock
                libro.NoPrestados = prestados - 1;
                libro.NoLibros = libro.NoLibros + 1;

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

                using (FileStream fs = new FileStream(rutaCompleta, FileMode.Create, FileAccess.Write))
                using (BinaryWriter fich = new BinaryWriter(fs))
                {

                    int numLibros = rep.libros.Count;
                    fich.Write(numLibros);
                    fich.Write(rep.nombre);
                    fich.Write(rep.direccion);

                    for (int i = 0; i < rep.libros.Count; i++)
                    {

                        TLibro l = rep.libros[i];

                        fich.Write(l.Isbn);
                        fich.Write(l.Titulo);
                        fich.Write(l.Autor);
                        fich.Write(l.Anio);
                        fich.Write(l.Pais);
                        fich.Write(l.Idioma);
                        fich.Write(l.NoLibros);
                        fich.Write(l.NoPrestados);
                        fich.Write(l.NoListaEspera);
                    }
                }

                return true;

            }
            catch (Exception e)
            {
                return false;
            }
        }


    }
}


