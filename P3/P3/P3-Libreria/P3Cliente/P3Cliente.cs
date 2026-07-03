using System;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;

namespace P3_Libreria
{

    public class P3Cliente
    {

        public static int idAdmin = -1;

        public static int menuPrincipal()
        {
            int salida = 0;
            do
            {
                Console.WriteLine("\nGESTOR BIBLIOTECARIO 1.0(M. PRINCIPAL)");
                Console.WriteLine("***************************************");
                Console.WriteLine("\t1.- M. Administracion");
                Console.WriteLine("\t2.- Consulta de libros");
                Console.WriteLine("\t3.- Prestamo de libros");
                Console.WriteLine("\t4.- Devolucion de libros");
                Console.WriteLine("\t0.- Salir");
                Console.Write(" Elige opcion: ");
                int.TryParse(Console.ReadLine(), out salida);
                if (salida < 0 || salida > 4)
                    Console.WriteLine("\n\n *** Error en la entrada de Datos.***\n");
            } while (salida < 0 || salida > 4);
            return salida;
        }

        public static int menuAdministracion()
        {
            int salida = 0;
            do
            {
                Console.WriteLine("\nGESTOR BIBLIOTECARIO 1.0(M. ADMINISTRACION)");
                Console.WriteLine("********************************************");
                Console.WriteLine("\t1.- Cargar Repositorio");
                Console.WriteLine("\t2.- Guardar Repositorio");
                Console.WriteLine("\t3.- Nuevo libro");
                Console.WriteLine("\t4.- Comprar libros");
                Console.WriteLine("\t5.- Retirar libros");
                Console.WriteLine("\t6.- Ordenar libros");
                Console.WriteLine("\t7.- Buscar libros");
                Console.WriteLine("\t8.- Listar libros");
                Console.WriteLine("\t0.- Salir");
                Console.WriteLine(" Elige opcion: ");
                int.TryParse(Console.ReadLine(), out salida);
                if (salida < 0 || salida > 8)
                    Console.WriteLine("\n\n *** Error en la entrada de Datos.***\n");
            } while (salida < 0 || salida > 8);
            return salida;
        }

        public static void submenuAdmin(GestorBibliotecario_inf gestor)
        {

            int opc;

            do
            {

                opc = menuAdministracion();

                switch (opc)
                {

                    case 1:
                        {

                            Console.WriteLine("Elige opción: 1");
                            Console.WriteLine("Introduce el nombre del fichero de datos: ");
                            string fichero = Console.ReadLine();

                            int res = gestor.AbrirRepositorio(idAdmin, fichero);

                            if (res == -1)
                                Console.WriteLine(" *** Administrador no valido.**");
                            else if (res == -2)
                                Console.WriteLine(" *** Ya existe un repositorio con ese fichero.**");
                            else if (res == 0)
                                Console.WriteLine(" *** No se pudo abrir el fichero.**");
                            else
                                Console.WriteLine(" *** El repositorio ha sido cargado.**");

                            break;
                        }

                    case 2:
                        {
                        
                            Console.WriteLine(" Elige opción: 2");
                            int nRepos = gestor.NRepositorios(idAdmin);

                            if (nRepos == -1)
                            {
                                Console.WriteLine(" *** Administrador no valido.**");
                            }
                            else if (nRepos == 0)
                            {
                                Console.WriteLine(" *** No hay repositorios cargados.**");
                            }
                            else
                            {

                                // muestro los repositorios en forma de tabla(o eso intento)
                                Console.WriteLine("POS | NOMBRE | DIRECCION | NUMERO DE LIBROS");
                                Console.WriteLine("-----------------------------------------------------");

                                int total = 0;

                                for (int i = 0; i < nRepos; i++)
                                {
                                    TDatosRepositorio dr = gestor.DatosRepositorio(idAdmin, i);
                                    if (dr != null)
                                    {
                                        Console.WriteLine((i + 1) + " | " + dr.getNombre() + " | " + dr.getDireccion()
                                                + " | " + dr.getNLibros());
                                        total = total + dr.getNLibros();
                                    }
                                }

                                Console.WriteLine("0 | Todos los repositorios | " + total);

                                Console.WriteLine(" Elige repositorio: ");
                                int elec = 0;
                                int.TryParse(Console.ReadLine(), out elec);

                                int idx;
                                if (elec == 0)
                                    idx = -1;
                                else
                                    idx = elec - 1;

                                int res = gestor.GuardarRepositorio(idAdmin, idx);

                                if (res == -1)
                                    Console.WriteLine(" *** Administrador no valido.**");
                                else if (res == -2)
                                    Console.WriteLine(" *** El repositorio no existe.**");
                                else if (res == 0)
                                    Console.WriteLine(" *** No se pudo guardar.**");
                                else
                                    Console.WriteLine(" *** Se ha guardado el/los repositorios seleccionados de la biblioteca.**");
                            }

                            break;
                        }

                    case 3:
                        {

                            Console.WriteLine(" Elige opción: 3");

                            Console.WriteLine(" Introduce el Isbn: ");
                            string isbn = Console.ReadLine();

                            Console.WriteLine(" Introduce el Titulo: ");
                            string titulo = Console.ReadLine();

                            Console.WriteLine(" Introduce el Autor: ");
                            string autor = Console.ReadLine();

                            Console.WriteLine(" Introduce el Año: ");
                            int año = 0;
                            int.TryParse(Console.ReadLine(), out año);

                            Console.WriteLine(" Introduce el Pais: ");
                            string pais = Console.ReadLine();

                            Console.WriteLine(" Introduce el Idioma: ");
                            string idioma = Console.ReadLine();

                            Console.WriteLine(" Introduce el numero de ejemplares: ");
                            int nLib = 0;
                            int.TryParse(Console.ReadLine(), out nLib);

                            // inicializamos los campos q no introduce el usuario
                            TLibro libro = new TLibro(isbn, titulo, autor, año, pais, idioma, nLib, 0, 0);

                            int nRepos = gestor.NRepositorios(idAdmin);

                            if (nRepos == -1)
                            {
                                Console.WriteLine(" *** Administrador no valido.**");
                            }
                            else if (nRepos == 0)
                            {
                                Console.WriteLine(" *** No hay repositorios cargados.**");
                            }
                            else
                            {

                                // muestro los repositorios en forma de tabla(o eso intento)
                                Console.WriteLine("POS | NOMBRE | DIRECCION | NUMERO DE LIBROS");
                                Console.WriteLine("-----------------------------------------------------");

                                for (int i = 0; i < nRepos; i++)
                                {
                                    TDatosRepositorio dr = gestor.DatosRepositorio(idAdmin, i);
                                    if (dr != null)
                                    {
                                        Console.WriteLine((i + 1) + " | " + dr.getNombre() + " | " + dr.getDireccion()
                                                + " | " + dr.getNLibros());
                                    }
                                }

                                Console.WriteLine(" Elige repositorio: ");
                                int elec = 0;
                                int.TryParse(Console.ReadLine(), out elec);

                                int res = gestor.NuevoLibro(idAdmin, libro, elec - 1);

                                if (res == -1)
                                    Console.WriteLine(" *** Administrador no valido.**");
                                else if (res == -2)
                                    Console.WriteLine(" *** El repositorio no existe.**");
                                else if (res == 0)
                                    Console.WriteLine(" *** Ya existe un libro con ese ISBN.**");
                                else
                                    Console.WriteLine(" *** El libro ha sido añadido correctamente.**");
                            }

                            break;
                        }

                    case 4:
                        {

                            Console.WriteLine(" Elige opción: 4");

                            Console.WriteLine(" Introduce Isbn a Buscar: ");
                            string isbn = Console.ReadLine();

                            int posicion = gestor.Buscar(idAdmin, isbn);

                            if (posicion >= 0)
                            {

                                TLibro libro = gestor.Descargar(idAdmin, -1, posicion);
                                if (libro != null)
                                {
                                    libro.Mostrar(posicion, true);

                                    Console.WriteLine(" ¿este es el libro del que deseas comprar mas unidades (s/n)? ");
                                    string confirma = Console.ReadLine();

                                    if (confirma.Equals("s") || confirma.Equals("S"))
                                    {

                                        Console.WriteLine(" Introduce cuantos ejemplares compras: ");
                                        int n = 0;
                                        int.TryParse(Console.ReadLine(), out n);

                                        int res = gestor.Comprar(idAdmin, isbn, n);

                                        if (res == -1)
                                            Console.WriteLine(" *** Administrador no valido.**");
                                        else if (res == 0)
                                            Console.WriteLine(" *** No se encontro el libro.**");
                                        else
                                            Console.WriteLine(" *** Se han añadido los nuevos ejemplares.**");
                                    }
                                }

                            }
                            else if (posicion == -1)
                            {
                                Console.WriteLine(" *** Administrador no valido.**");
                            }
                            else
                            {
                                Console.WriteLine(" *** Libro no encontrado.**");
                            }

                            break;
                        }

                    case 5:
                        {

                            Console.WriteLine(" Elige opción: 5");

                            Console.WriteLine(" Introduce Isbn a Buscar: ");
                            string isbn = Console.ReadLine();

                            /*
                             * int po1 = gestor.Buscar(idAdmin, isbn);
                             */

                            int posicion = gestor.Buscar(idAdmin, isbn);

                            if (posicion >= 0)
                            {

                                TLibro libro = gestor.Descargar(idAdmin, -1, posicion);
                                if (libro != null)
                                {
                                    libro.Mostrar(posicion, true);

                                    Console.WriteLine("¿este es el libro que deseas retirar unidades (s/n)? ");
                                    string confirma = Console.ReadLine();

                                    if (confirma.Equals("s") || confirma.Equals("S"))
                                    {

                                        Console.WriteLine("Introduce cuantos ejemplares retiras: ");
                                        int n = 0;
                                        int.TryParse(Console.ReadLine(), out n);

                                        int res = gestor.Retirar(idAdmin, isbn, n);

                                        if (res == -1)
                                            Console.WriteLine(" *** Administrador no valido.**");
                                        else if (res == 0)
                                            Console.WriteLine(" *** No se encontro el libro.**");
                                        else if (res == 1)
                                            Console.WriteLine(" *** Se han retirado los ejemplares indicados.**");
                                        else if (res == 2)
                                            Console.WriteLine(" *** No hay suficientes ejemplares disponibles.**");
                                    }
                                }

                            }
                            else if (posicion == -1)
                            {
                                Console.WriteLine(" *** Administrador no valido.**");
                            }
                            else
                            {
                                Console.WriteLine(" *** Libro no encontrado.**");
                            }

                            break;
                        }

                    case 6:
                        {

                            Console.WriteLine(" Elige opción: 6");

                            Console.WriteLine(" Codigos de Ordenacion");
                            Console.WriteLine(" 0.- Por Isbn");
                            Console.WriteLine(" 1.- Por Titulo");
                            Console.WriteLine(" 2.- Por Autor");
                            Console.WriteLine(" 3.- Por Año");
                            Console.WriteLine(" 4.- Por Pais");
                            Console.WriteLine(" 5.- Por Idioma");
                            Console.WriteLine(" 6.- Por num. libros Disponibles");
                            Console.WriteLine(" 7.- Por num. libros Prestados");
                            Console.WriteLine(" 8.- Por num. libros en espera");

                            Console.WriteLine(" Introduce Codigo: ");
                            int campo = 0;
                            int.TryParse(Console.ReadLine(), out campo);

                            bool res = gestor.Ordenar(idAdmin, campo);

                            // comprobamos si se ordeno bien
                            if (res == true)
                                Console.WriteLine(" *** La biblioteca ha sido ordenada.**");
                            else
                                Console.WriteLine(" *** Administrador no valido.**");

                            break;
                        }

                    case 7:
                        {

                            Console.WriteLine(" Elige opción: 7");

                            Console.WriteLine(" Introduce el texto a Buscar: ");
                            string texto = Console.ReadLine();

                            Console.WriteLine(" Codigos de Busqueda");
                            Console.WriteLine(" I.- Por Isbn");
                            Console.WriteLine(" T.- Por Titulo");
                            Console.WriteLine(" A.- Por Autor");
                            Console.WriteLine(" P.- Por Pais");
                            Console.WriteLine(" D.- Por Idioma");
                            Console.WriteLine(" *.- todos los campos");
                            Console.WriteLine(" Introduce Codigo: ");
                            string campo = Console.ReadLine();

                            int nRepos = gestor.NRepositorios(idAdmin);

                            if (nRepos <= 0)
                            {
                                Console.WriteLine(" *** No hay repositorios cargados.**");
                            }
                            else
                            {

                                // muestro los repositorios en forma de tabla(o eso intento)
                                Console.WriteLine("POS | NOMBRE | DIRECCION | NUMERO DE LIBROS");
                                Console.WriteLine("-----------------------------------------------------");

                                int totalLibros = 0;

                                for (int i = 0; i < nRepos; i++)
                                {
                                    TDatosRepositorio dr = gestor.DatosRepositorio(idAdmin, i);
                                    if (dr != null)
                                    {
                                        Console.WriteLine((i + 1) + " | " + dr.getNombre() + " | " + dr.getDireccion()
                                                + " | " + dr.getNLibros());
                                        totalLibros = totalLibros + dr.getNLibros();
                                    }
                                }

                                Console.WriteLine(" Elige repositorio: ");
                                int elec = 0;
                                int.TryParse(Console.ReadLine(), out elec);

                                int total;
                                bool usarMezcla;

                                if (elec == 0)
                                {
                                    total = gestor.NLibros(-1);
                                    usarMezcla = true;
                                }
                                else
                                {
                                    total = gestor.NLibros(elec - 1);
                                    usarMezcla = false;
                                }

                                bool primera = true;

                                for (int i = 0; i < total; i++)
                                {

                                    TLibro libro;
                                    if (usarMezcla)
                                        libro = gestor.Descargar(idAdmin, -1, i);
                                    else
                                        libro = gestor.Descargar(idAdmin, elec - 1, i);

                                    bool encontrado = false;

                                    // buscamos por campo si el campo es igual muestro el libro
                                    if (campo.Equals("I") || campo.Equals("i"))
                                    {
                                        if (libro.getIsbn().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("T") || campo.Equals("t"))
                                    {
                                        if (libro.getTitulo().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("A") || campo.Equals("a"))
                                    {
                                        if (libro.getAutor().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("P") || campo.Equals("p"))
                                    {
                                        if (libro.getPais().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("D") || campo.Equals("d"))
                                    {
                                        if (libro.getIdioma().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("*"))
                                    {
                                        if (libro.getIsbn().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getTitulo().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getAutor().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getPais().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getIdioma().Contains(texto))
                                            encontrado = true;
                                    }

                                    if (encontrado)
                                    {
                                        if (libro != null)
                                        {
                                            libro.Mostrar(i, primera);
                                            primera = false;
                                        }
                                    }
                                }

                                if (primera)
                                {
                                    Console.WriteLine("No se encontraron resultados.");
                                }
                            }

                            Console.WriteLine("Pulsa la tecla return para continuar.....");
                            Console.ReadLine();

                            break;
                        }

                    case 8:
                        {

                            Console.WriteLine(" Elige opción: 8");

                            int total = gestor.NLibros(-1);

                            // si hay libros los mostramos todos
                            if (total > 0)
                            {

                                bool primera = true;

                                for (int i = 0; i < total; i++)
                                {
                                    TLibro libro = gestor.Descargar(idAdmin, -1, i);
                                    if (libro != null)
                                    {
                                        libro.Mostrar(i, primera);
                                        primera = false;
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("No hay libros cargados.");
                            }

                            break;
                        }

                    case 0:
                        {

                            bool res = gestor.Desconexion(idAdmin);

                            if (res == true)
                                Console.WriteLine(" *** Sesion de administrador cerrada.**");
                            else
                                Console.WriteLine(" *** Error al desconectar.**");

                            idAdmin = -1;

                            break;
                        }

                }

            } while (opc != 0);
        }

        public static void Main(string[] args)
        {

            Console.WriteLine("Introduce la direccion del servidor (localhost): ");
            string host = Console.ReadLine();

            // pa darle al enter sin escribir localhost mas comodo
            if (host.Equals(""))
            {
                host = "localhost";
            }

            GestorBibliotecario_inf gestor = null;

            try
            {
                
                ChannelServices.RegisterChannel(new TcpClientChannel(), false);

                gestor = (GestorBibliotecario_inf)Activator.GetObject(typeof(GestorBibliotecario_inf), "tcp://" + host + ":2026/GestorBiblioteca");
                Console.WriteLine("Conectado al servidor en " + host);

            }
            catch (Exception e)
            {
                Console.WriteLine("No se pudo conectar: " + e.Message);
            }

            int opc;

            do
            {

                opc = menuPrincipal();

                switch (opc)
                {

                    case 1:
                        {

                            Console.WriteLine(" Elige opción: 1");
                            Console.WriteLine("Introduce la contraseña de Administracion: ");
                            string contraseña = Console.ReadLine();

                            int res = gestor.Conexion(contraseña);



                            if (res == -1)
                            {
                                Console.WriteLine(" *** Ya hay un administrador conectado.**");

                            }
                            else if (res == -2)
                            {
                                Console.WriteLine(" *** Contraseña incorrecta.**");

                            }
                            else
                            {
                                idAdmin = res;
                                Console.WriteLine(" *** Contraseña correcta, accediendo al menu de Administracion.**");

                                Console.WriteLine("Pulsa la tecla return para continuar.....");
                                Console.ReadLine();

                                submenuAdmin(gestor);
                            }

                            break;
                        }

                    case 2:
                        {

                            Console.WriteLine(" Elige opción: 2");
                            Console.WriteLine("Introduce el texto a Buscar: ");
                            string texto = Console.ReadLine();

                            Console.WriteLine("Codigos de Consulta");
                            Console.WriteLine("I.- Por Isbn");
                            Console.WriteLine("T.- Por Titulo");
                            Console.WriteLine("A.- Por Autor");
                            Console.WriteLine("P.- Por Pais");
                            Console.WriteLine("D.- Por Idioma");
                            Console.WriteLine("*.- todos los campos");
                            Console.WriteLine("Introduce Codigo: ");
                            string campo = Console.ReadLine();

                            int total = gestor.NLibros(-1);

                            // recorremos todos los libros buscando
                            if (total > 0)
                            {

                                bool primera = true;

                                for (int i = 0; i < total; i++)
                                {

                                    TLibro libro = gestor.Descargar(-1, -1, i);

                                    bool encontrado = false;

                                    // buscamos por campo si el campo es igual muestro el libro
                                    if (campo.Equals("I") || campo.Equals("i"))
                                    {
                                        if (libro.getIsbn().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("T") || campo.Equals("t"))
                                    {
                                        if (libro.getTitulo().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("A") || campo.Equals("a"))
                                    {
                                        if (libro.getAutor().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("P") || campo.Equals("p"))
                                    {
                                        if (libro.getPais().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("D") || campo.Equals("d"))
                                    {
                                        if (libro.getIdioma().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("*"))
                                    {
                                        if (libro.getIsbn().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getTitulo().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getAutor().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getPais().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getIdioma().Contains(texto))
                                            encontrado = true;
                                    }

                                    if (encontrado)
                                    {
                                        if (libro != null)
                                        {
                                            libro.Mostrar(i, primera);
                                            primera = false;
                                        }
                                    }
                                }
                            }

                            Console.WriteLine("Pulsa la tecla return para continuar.....");
                            Console.ReadLine();

                            break;
                        }

                    case 3:
                        {

                            Console.WriteLine(" Elige opción: 3");
                            Console.WriteLine("Introduce el texto a Buscar: ");
                            string texto = Console.ReadLine();

                            Console.WriteLine("Codigos de Consulta");
                            Console.WriteLine("I.- Por Isbn");
                            Console.WriteLine("T.- Por Titulo");
                            Console.WriteLine("A.- Por Autor");
                            Console.WriteLine("P.- Por Pais");
                            Console.WriteLine("D.- Por Idioma");
                            Console.WriteLine("*.- todos los campos");
                            Console.WriteLine("Introduce Codigo: ");
                            string campo = Console.ReadLine();

                            int total = gestor.NLibros(-1);

                            if (total > 0)
                            {

                                bool primera = true;

                                for (int i = 0; i < total; i++)
                                {

                                    TLibro libro = gestor.Descargar(-1, -1, i);

                                    bool encontrado = false;

                                    // buscamos por campo si el campo es igual muestro el libro
                                    if (campo.Equals("I") || campo.Equals("i"))
                                    {
                                        if (libro.getIsbn().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("T") || campo.Equals("t"))
                                    {
                                        if (libro.getTitulo().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("A") || campo.Equals("a"))
                                    {
                                        if (libro.getAutor().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("P") || campo.Equals("p"))
                                    {
                                        if (libro.getPais().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("D") || campo.Equals("d"))
                                    {
                                        if (libro.getIdioma().Contains(texto))
                                            encontrado = true;
                                    }
                                    else if (campo.Equals("*"))
                                    {
                                        if (libro.getIsbn().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getTitulo().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getAutor().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getPais().Contains(texto))
                                            encontrado = true;
                                        else if (libro.getIdioma().Contains(texto))
                                            encontrado = true;
                                    }

                                    if (encontrado)
                                    {
                                        if (libro != null)
                                        {
                                            libro.Mostrar(i, primera);
                                            primera = false;
                                        }
                                    }
                                }

                                Console.WriteLine("¿quieres sacar algun libro de la biblioteca (s/n)? ");
                                string confirma = Console.ReadLine();

                                if (confirma.Equals("s") || confirma.Equals("S"))
                                {

                                    Console.WriteLine("Introduce la posicion del libro a solicitar su prestamo: ");
                                    int posLib = 0;
                                    int.TryParse(Console.ReadLine(), out posLib);
                                    posLib--;

                                    int res = gestor.Prestar(posLib);

                                    if (res != -1)
                                    {
                                        if (res == 1)
                                            Console.WriteLine(" *** Prestamo concedido, recoge el libro en el mostrador.**");
                                        else if (res == 0)
                                            Console.WriteLine(" *** Se te ha puesto en la lista de espera.**");
                                    }
                                    else
                                    {
                                        Console.WriteLine(" *** Posicion incorrecta.**");
                                    }
                                }
                            }

                            Console.WriteLine("Pulsa la tecla return para continuar.....");
                            Console.ReadLine();

                            break;
                        }

                    case 4:
                        {

                            Console.WriteLine(" Elige opción: 4");
                            Console.WriteLine("Introduce el Isbn del libro a devolver: ");
                            string isbn = Console.ReadLine();

                            int total = gestor.NLibros(-1);

                            if (total > 0)
                            {

                                bool primera = true;

                                for (int i = 0; i < total; i++)
                                {

                                    TLibro libro = gestor.Descargar(-1, -1, i);

                                    if (libro.getIsbn().Contains(isbn))
                                    {
                                        if (libro != null)
                                        {
                                            libro.Mostrar(i, primera);
                                            primera = false;
                                        }
                                    }
                                }

                                Console.WriteLine("¿quieres devolver algun libro (s/n)? ");
                                string confirma = Console.ReadLine();

                                if (confirma.Equals("s") || confirma.Equals("S"))
                                {

                                    Console.WriteLine("Introduce la posicion del libro: ");
                                    int posLib = 0;
                                    int.TryParse(Console.ReadLine(), out posLib);
                                    posLib--;


                                    int res = gestor.Devolver(posLib);

                                    if (res != -1)
                                    {
                                        if (res == 0 || res == 1)
                                            Console.WriteLine(" *** Libro devuelto correctamente.**");
                                    }
                                    else
                                    {
                                        Console.WriteLine(" *** No se puede devolver ese libro.**");
                                    }
                                }
                            }

                            Console.WriteLine("Pulsa la tecla return para continuar.....");
                            Console.ReadLine();

                            break;
                        }

                }

            } while (opc != 0);

            Console.WriteLine("Saliendo...");
        }
    }
}

