
package p2.cliente;

/**
 *
 * @author darama
 */

import java.rmi.Naming;
import java.util.Scanner;
import p2.servidor.GestorBibliotecaIntf;
import p2.servidor.TLibro;
import p2.servidor.TDatosRepositorio;

public class P2Cliente {

    public static Scanner sc = new Scanner(System.in);
    public static int idAdmin = -1;

    public static int menuPrincipal() {
        int salida;
        do {
            System.out.println("\nGESTOR BIBLIOTECARIO 1.0(M. PRINCIPAL)");
            System.out.println("***************************************");
            System.out.println("\t1.- M. Administracion");
            System.out.println("\t2.- Consulta de libros");
            System.out.println("\t3.- Prestamo de libros");
            System.out.println("\t4.- Devolucion de libros");
            System.out.println("\t0.- Salir");
            System.out.print(" Elige opcion: ");
            salida = sc.nextInt();
            sc.nextLine();
            if (salida < 0 || salida > 4)
                System.out.println("\n\n *** Error en la entrada de Datos.***\n");
        } while (salida < 0 || salida > 4);
        return salida;
    }

    public static int menuAdministracion() {
        int salida;
        do {
            System.out.println("\nGESTOR BIBLIOTECARIO 1.0(M. ADMINISTRACION)");
            System.out.println("********************************************");
            System.out.println("\t1.- Cargar Repositorio");
            System.out.println("\t2.- Guardar Repositorio");
            System.out.println("\t3.- Nuevo libro");
            System.out.println("\t4.- Comprar libros");
            System.out.println("\t5.- Retirar libros");
            System.out.println("\t6.- Ordenar libros");
            System.out.println("\t7.- Buscar libros");
            System.out.println("\t8.- Listar libros");
            System.out.println("\t0.- Salir");
            System.out.println(" Elige opcion: ");
            salida = sc.nextInt();
            sc.nextLine();
            if (salida < 0 || salida > 8)
                System.out.println("\n\n *** Error en la entrada de Datos.***\n");
        } while (salida < 0 || salida > 8);
        return salida;
    }

    public static void submenuAdmin(GestorBibliotecaIntf gestor) throws Exception {

        int opc;

        do {

            opc = menuAdministracion();

            switch (opc) {

                case 1: {

                    System.out.println("Elige opción: 1");
                    System.out.println("Introduce el nombre del fichero de datos: ");
                    String fichero = sc.nextLine();

                    int res = gestor.AbrirRepositorio(idAdmin, fichero);

                    if (res == -1)
                        System.out.println(" *** Administrador no valido.**");
                    else if (res == -2)
                        System.out.println(" *** Ya existe un repositorio con ese fichero.**");
                    else if (res == 0)
                        System.out.println(" *** No se pudo abrir el fichero.**");
                    else
                        System.out.println(" *** El repositorio ha sido cargado.**");

                    break;
                }

                case 2: {

                    System.out.println(" Elige opción: 2");
                    int nRepos = gestor.NRepositorios(idAdmin);

                    if (nRepos == -1) {
                        System.out.println(" *** Administrador no valido.**");
                    } else if (nRepos == 0) {
                        System.out.println(" *** No hay repositorios cargados.**");
                    } else {

                        // muestro los repositorios en forma de tabla(o eso intento)
                        System.out.println("POS | NOMBRE | DIRECCION | NUMERO DE LIBROS");
                        System.out.println("-----------------------------------------------------");

                        int total = 0;

                        for (int i = 0; i < nRepos; i++) {
                            TDatosRepositorio dr = gestor.DatosRepositorio(idAdmin, i);
                            if (dr != null) {
                                System.out.println((i + 1) + " | " + dr.getNombre() + " | " + dr.getDireccion()
                                        + " | " + dr.getNLibros());
                                total = total + dr.getNLibros();
                            }
                        }

                        System.out.println("0 | Todos los repositorios | " + total);

                        System.out.println(" Elige repositorio: ");
                        int elec = sc.nextInt();
                        sc.nextLine();

                        int idx;
                        if (elec == 0)
                            idx = -1;
                        else
                            idx = elec - 1;

                        int res = gestor.GuardarRepositorio(idAdmin, idx);

                        if (res == -1)
                            System.out.println(" *** Administrador no valido.**");
                        else if (res == -2)
                            System.out.println(" *** El repositorio no existe.**");
                        else if (res == 0)
                            System.out.println(" *** No se pudo guardar.**");
                        else
                            System.out.println(" *** Se ha guardado el/los repositorios seleccionados de la biblioteca.**");
                    }

                    break;
                }

                case 3: {

                    System.out.println(" Elige opción: 3");

                    System.out.println(" Introduce el Isbn: ");
                    String isbn = sc.nextLine();

                    System.out.println(" Introduce el Titulo: ");
                    String titulo = sc.nextLine();

                    System.out.println(" Introduce el Autor: ");
                    String autor = sc.nextLine();

                    System.out.println(" Introduce el Año: ");
                    int año = sc.nextInt();
                    sc.nextLine();

                    System.out.println(" Introduce el Pais: ");
                    String pais = sc.nextLine();

                    System.out.println(" Introduce el Idioma: ");
                    String idioma = sc.nextLine();

                    System.out.println(" Introduce el numero de ejemplares: ");
                    int nLib = sc.nextInt();
                    sc.nextLine();

                    // inicializamos los campos q no introduce el usuario
                    TLibro libro = new TLibro(isbn, titulo, autor, año, pais, idioma, nLib, 0, 0);

                    int nRepos = gestor.NRepositorios(idAdmin);

                    if (nRepos == -1) {
                        System.out.println(" *** Administrador no valido.**");
                    } else if (nRepos == 0) {
                        System.out.println(" *** No hay repositorios cargados.**");
                    } else {

                        // muestro los repositorios en forma de tabla(o eso intento)
                        System.out.println("POS | NOMBRE | DIRECCION | NUMERO DE LIBROS");
                        System.out.println("-----------------------------------------------------");

                        for (int i = 0; i < nRepos; i++) {
                            TDatosRepositorio dr = gestor.DatosRepositorio(idAdmin, i);
                            if (dr != null) {
                                System.out.println((i + 1) + " | " + dr.getNombre() + " | " + dr.getDireccion()
                                        + " | " + dr.getNLibros());
                            }
                        }

                        System.out.println(" Elige repositorio: ");
                        int elec = sc.nextInt();
                        sc.nextLine();

                        int res = gestor.NuevoLibro(idAdmin, libro, elec - 1);

                        if (res == -1)
                            System.out.println(" *** Administrador no valido.**");
                        else if (res == -2)
                            System.out.println(" *** El repositorio no existe.**");
                        else if (res == 0)
                            System.out.println(" *** Ya existe un libro con ese ISBN.**");
                        else
                            System.out.println(" *** El libro ha sido añadido correctamente.**");
                    }

                    break;
                }

                case 4: {

                    System.out.println(" Elige opción: 4");

                    System.out.println(" Introduce Isbn a Buscar: ");
                    String isbn = sc.nextLine();

                    int posicion = gestor.Buscar(idAdmin, isbn);

                    if (posicion >= 0) {

                        TLibro libro = gestor.Descargar(idAdmin, -1, posicion);
                        if (libro != null) {
                            libro.Mostrar(posicion, true);

                            System.out.println(" ¿este es el libro del que deseas comprar mas unidades (s/n)? ");
                            String confirma = sc.nextLine();

                            if (confirma.equals("s") || confirma.equals("S")) {

                                System.out.println(" Introduce cuantos ejemplares compras: ");
                                int n = sc.nextInt();
                                sc.nextLine();

                                int res = gestor.Comprar(idAdmin, isbn, n);

                                if (res == -1)
                                    System.out.println(" *** Administrador no valido.**");
                                else if (res == 0)
                                    System.out.println(" *** No se encontro el libro.**");
                                else
                                    System.out.println(" *** Se han añadido los nuevos ejemplares.**");
                            }
                        }

                    } else if (posicion == -1) {
                        System.out.println(" *** Administrador no valido.**");
                    } else {
                        System.out.println(" *** Libro no encontrado.**");
                    }

                    break;
                }

                case 5: {

                    System.out.println(" Elige opción: 5");

                    System.out.println(" Introduce Isbn a Buscar: ");
                    String isbn = sc.nextLine();

                    /*
                     * int po1 = gestor.Buscar(idAdmin, isbn);
                     */

                    int posicion = gestor.Buscar(idAdmin, isbn);

                    if (posicion >= 0) {

                        TLibro libro = gestor.Descargar(idAdmin, -1, posicion);
                        if (libro != null) {
                            libro.Mostrar(posicion, true);

                            System.out.println("¿este es el libro que deseas retirar unidades (s/n)? ");
                            String confirma = sc.nextLine();

                            if (confirma.equals("s") || confirma.equals("S")) {

                                System.out.println("Introduce cuantos ejemplares retiras: ");
                                int n = sc.nextInt();
                                sc.nextLine();

                                int res = gestor.Retirar(idAdmin, isbn, n);

                                if (res == -1)
                                    System.out.println(" *** Administrador no valido.**");
                                else if (res == 0)
                                    System.out.println(" *** No se encontro el libro.**");
                                else if (res == 1)
                                    System.out.println(" *** Se han retirado los ejemplares indicados.**");
                                else if (res == 2)
                                    System.out.println(" *** No hay suficientes ejemplares disponibles.**");
                            }
                        }

                    } else if (posicion == -1) {
                        System.out.println(" *** Administrador no valido.**");
                    } else {
                        System.out.println(" *** Libro no encontrado.**");
                    }

                    break;
                }

                case 6: {

                    System.out.println(" Elige opción: 6");

                    System.out.println(" Codigos de Ordenacion");
                    System.out.println(" 0.- Por Isbn");
                    System.out.println(" 1.- Por Titulo");
                    System.out.println(" 2.- Por Autor");
                    System.out.println(" 3.- Por Año");
                    System.out.println(" 4.- Por Pais");
                    System.out.println(" 5.- Por Idioma");
                    System.out.println(" 6.- Por num. libros Disponibles");
                    System.out.println(" 7.- Por num. libros Prestados");
                    System.out.println(" 8.- Por num. libros en espera");

                    System.out.println(" Introduce Codigo: ");
                    int campo = sc.nextInt();
                    sc.nextLine();

                    boolean res = gestor.Ordenar(idAdmin, campo);

                    // comprobamos si se ordeno bien
                    if (res == true)
                        System.out.println(" *** La biblioteca ha sido ordenada.**");
                    else
                        System.out.println(" *** Administrador no valido.**");

                    break;
                }

                case 7: {

                    System.out.println(" Elige opción: 7");

                    System.out.println(" Introduce el texto a Buscar: ");
                    String texto = sc.nextLine();

                    System.out.println(" Codigos de Busqueda");
                    System.out.println(" I.- Por Isbn");
                    System.out.println(" T.- Por Titulo");
                    System.out.println(" A.- Por Autor");
                    System.out.println(" P.- Por Pais");
                    System.out.println(" D.- Por Idioma");
                    System.out.println(" *.- todos los campos");
                    System.out.println(" Introduce Codigo: ");
                    String campo = sc.nextLine();

                    int nRepos = gestor.NRepositorios(idAdmin);

                    if (nRepos <= 0) {
                        System.out.println(" *** No hay repositorios cargados.**");
                    } else {

                        // muestro los repositorios en forma de tabla(o eso intento)
                        System.out.println("POS | NOMBRE | DIRECCION | NUMERO DE LIBROS");
                        System.out.println("-----------------------------------------------------");

                        int totalLibros = 0;

                        for (int i = 0; i < nRepos; i++) {
                            TDatosRepositorio dr = gestor.DatosRepositorio(idAdmin, i);
                            if (dr != null) {
                                System.out.println((i + 1) + " | " + dr.getNombre() + " | " + dr.getDireccion()
                                        + " | " + dr.getNLibros());
                                totalLibros = totalLibros + dr.getNLibros();
                            }
                        }

                        System.out.println(" Elige repositorio: ");
                        int elec = sc.nextInt();
                        sc.nextLine();

                        int total;
                        boolean usarMezcla;

                        if (elec == 0) {
                            total = gestor.NLibros(-1);
                            usarMezcla = true;
                        } else {
                            total = gestor.NLibros(elec - 1);
                            usarMezcla = false;
                        }

                        boolean primera = true;

                        for (int i = 0; i < total; i++) {

                            TLibro libro;
                            if (usarMezcla)
                                libro = gestor.Descargar(idAdmin, -1, i);
                            else
                                libro = gestor.Descargar(idAdmin, elec - 1, i);

                            boolean encontrado = false;

                            // buscamos por campo si el campo es igual muestro el libro
                            if (campo.equals("I") || campo.equals("i")) {
                                if (libro.getIsbn().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("T") || campo.equals("t")) {
                                if (libro.getTitulo().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("A") || campo.equals("a")) {
                                if (libro.getAutor().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("P") || campo.equals("p")) {
                                if (libro.getPais().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("D") || campo.equals("d")) {
                                if (libro.getIdioma().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("*")) {
                                if (libro.getIsbn().contains(texto))
                                    encontrado = true;
                                else if (libro.getTitulo().contains(texto))
                                    encontrado = true;
                                else if (libro.getAutor().contains(texto))
                                    encontrado = true;
                                else if (libro.getPais().contains(texto))
                                    encontrado = true;
                                else if (libro.getIdioma().contains(texto))
                                    encontrado = true;
                            }

                            if (encontrado) {
                                if (libro != null) {
                                    libro.Mostrar(i, primera);
                                    primera = false;
                                }
                            }
                        }

                        if (primera) {
                            System.out.println("No se encontraron resultados.");
                        }
                    }

                    System.out.println("Pulsa la tecla return para continuar.....");
                    sc.nextLine();

                    break;
                }

                case 8: {

                    System.out.println(" Elige opción: 8");

                    int total = gestor.NLibros(-1);

                    // si hay libros los mostramos todos
                    if (total > 0) {

                        boolean primera = true;

                        for (int i = 0; i < total; i++) {
                            TLibro libro = gestor.Descargar(idAdmin, -1, i);
                            if (libro != null) {
                                libro.Mostrar(i, primera);
                                primera = false;
                            }
                        }
                    } else {
                        System.out.println("No hay libros cargados.");
                    }

                    break;
                }

                case 0: {

                    boolean res = gestor.Desconexion(idAdmin);

                    if (res == true)
                        System.out.println(" *** Sesion de administrador cerrada.**");
                    else
                        System.out.println(" *** Error al desconectar.**");

                    idAdmin = -1;

                    break;
                }

            }

        } while (opc != 0);
    }

    public static void main(String[] args) throws Exception {

        System.out.println("Introduce la direccion del servidor (localhost): ");
        String host = sc.nextLine();

        // pa darle al enter sin escribir localhost mas comodo
        if (host.equals("")) {
            host = "localhost";
        }

        GestorBibliotecaIntf gestor = null;

        try {

            gestor = (GestorBibliotecaIntf) Naming.lookup("rmi://" + host + ":2026/GestorBiblioteca");
            System.out.println("Conectado al servidor en " + host);

        } catch (Exception e) {
            System.out.println("No se pudo conectar: " + e.getMessage());
        }

        int opc;

        do {

            opc = menuPrincipal();

            switch (opc) {

                case 1: {

                    System.out.println(" Elige opción: 1");
                    System.out.println("Introduce la contraseña de Administracion: ");
                    String contraseña = sc.nextLine();

                    int res = gestor.Conexion(contraseña);

                    // System.out.println("resultado conexion: " + res);

                    if (res == -1) {
                        System.out.println(" *** Ya hay un administrador conectado.**");

                    } else if (res == -2) {
                        System.out.println(" *** Contraseña incorrecta.**");

                    } else {
                        idAdmin = res;
                        System.out.println(" *** Contraseña correcta, accediendo al menu de Administracion.**");

                        System.out.println("Pulsa la tecla return para continuar.....");
                        sc.nextLine();

                        submenuAdmin(gestor);
                    }

                    break;
                }

                case 2: {

                    System.out.println(" Elige opción: 2");
                    System.out.println("Introduce el texto a Buscar: ");
                    String texto = sc.nextLine();

                    System.out.println("Codigos de Consulta");
                    System.out.println("I.- Por Isbn");
                    System.out.println("T.- Por Titulo");
                    System.out.println("A.- Por Autor");
                    System.out.println("P.- Por Pais");
                    System.out.println("D.- Por Idioma");
                    System.out.println("*.- todos los campos");
                    System.out.println("Introduce Codigo: ");
                    String campo = sc.nextLine();

                    int total = gestor.NLibros(-1);

                    // recorremos todos los libros buscando
                    if (total > 0) {

                        boolean primera = true;

                        for (int i = 0; i < total; i++) {

                            TLibro libro = gestor.Descargar(-1, -1, i);

                            boolean encontrado = false;

                            // buscamos por campo si el campo es igual muestro el libro
                            if (campo.equals("I") || campo.equals("i")) {
                                if (libro.getIsbn().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("T") || campo.equals("t")) {
                                if (libro.getTitulo().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("A") || campo.equals("a")) {
                                if (libro.getAutor().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("P") || campo.equals("p")) {
                                if (libro.getPais().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("D") || campo.equals("d")) {
                                if (libro.getIdioma().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("*")) {
                                if (libro.getIsbn().contains(texto))
                                    encontrado = true;
                                else if (libro.getTitulo().contains(texto))
                                    encontrado = true;
                                else if (libro.getAutor().contains(texto))
                                    encontrado = true;
                                else if (libro.getPais().contains(texto))
                                    encontrado = true;
                                else if (libro.getIdioma().contains(texto))
                                    encontrado = true;
                            }

                            if (encontrado) {
                                if (libro != null) {
                                    libro.Mostrar(i, primera);
                                    primera = false;
                                }
                            }
                        }
                    }

                    System.out.println("Pulsa la tecla return para continuar.....");
                    sc.nextLine();

                    break;
                }

                case 3: {

                    System.out.println(" Elige opción: 3");
                    System.out.println("Introduce el texto a Buscar: ");
                    String texto = sc.nextLine();

                    System.out.println("Codigos de Consulta");
                    System.out.println("I.- Por Isbn");
                    System.out.println("T.- Por Titulo");
                    System.out.println("A.- Por Autor");
                    System.out.println("P.- Por Pais");
                    System.out.println("D.- Por Idioma");
                    System.out.println("*.- todos los campos");
                    System.out.println("Introduce Codigo: ");
                    String campo = sc.nextLine();

                    int total = gestor.NLibros(-1);

                    if (total > 0) {

                        boolean primera = true;

                        for (int i = 0; i < total; i++) {

                            TLibro libro = gestor.Descargar(-1, -1, i);

                            boolean encontrado = false;

                            // buscamos por campo si el campo es igual muestro el libro
                            if (campo.equals("I") || campo.equals("i")) {
                                if (libro.getIsbn().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("T") || campo.equals("t")) {
                                if (libro.getTitulo().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("A") || campo.equals("a")) {
                                if (libro.getAutor().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("P") || campo.equals("p")) {
                                if (libro.getPais().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("D") || campo.equals("d")) {
                                if (libro.getIdioma().contains(texto))
                                    encontrado = true;
                            } else if (campo.equals("*")) {
                                if (libro.getIsbn().contains(texto))
                                    encontrado = true;
                                else if (libro.getTitulo().contains(texto))
                                    encontrado = true;
                                else if (libro.getAutor().contains(texto))
                                    encontrado = true;
                                else if (libro.getPais().contains(texto))
                                    encontrado = true;
                                else if (libro.getIdioma().contains(texto))
                                    encontrado = true;
                            }

                            if (encontrado) {
                                if (libro != null) {
                                    libro.Mostrar(i, primera);
                                    primera = false;
                                }
                            }
                        }

                        System.out.println("¿quieres sacar algun libro de la biblioteca (s/n)? ");
                        String confirma = sc.nextLine();

                        if (confirma.equals("s") || confirma.equals("S")) {

                            System.out.println("Introduce la posicion del libro a solicitar su prestamo: ");
                            int posLib = sc.nextInt();
                            posLib--;
                            sc.nextLine();

                            int res = gestor.Prestar(posLib);

                            if (res != -1) {
                                if (res == 1)
                                    System.out.println(" *** Prestamo concedido, recoge el libro en el mostrador.**");
                                else if (res == 0)
                                    System.out.println(" *** Se te ha puesto en la lista de espera.**");
                            } else {
                                System.out.println(" *** Posicion incorrecta.**");
                            }
                        }
                    }

                    System.out.println("Pulsa la tecla return para continuar.....");
                    sc.nextLine();

                    break;
                }

                case 4: {

                    System.out.println(" Elige opción: 4");
                    System.out.println("Introduce el Isbn del libro a devolver: ");
                    String isbn = sc.nextLine();

                    int total = gestor.NLibros(-1);

                    if (total > 0) {

                        boolean primera = true;

                        for (int i = 0; i < total; i++) {

                            TLibro libro = gestor.Descargar(-1, -1, i);

                            if (libro.getIsbn().contains(isbn)) {
                                if (libro != null) {
                                    libro.Mostrar(i, primera);
                                    primera = false;
                                }
                            }
                        }

                        System.out.println("¿quieres devolver algun libro (s/n)? ");
                        String confirma = sc.nextLine();

                        if (confirma.equals("s") || confirma.equals("S")) {

                            System.out.println("Introduce la posicion del libro: ");
                            int posLib = sc.nextInt();
                            sc.nextLine();
                            posLib--;
                            

                            int res = gestor.Devolver(posLib);

                            if (res != -1) {
                                if (res == 0 || res == 1)
                                    System.out.println(" *** Libro devuelto correctamente.**");
                            } else {
                                System.out.println(" *** No se puede devolver ese libro.**");
                            }
                        }
                    }

                    System.out.println("Pulsa la tecla return para continuar.....");
                    sc.nextLine();

                    break;
                }

            }

        } while (opc != 0);

        System.out.println("Saliendo...");
        sc.close();
    }
}
