package p2.servidor;

/**
 *
 * @author darama
 */
import java.io.*;
import java.rmi.*;
import java.rmi.server.*;
import java.util.*;

public class GestorBibliotecaServidor extends UnicastRemoteObject implements GestorBibliotecaIntf {

    private int IdAdmin = -1;
    private int CampoOrdenacion = 0;
    private ArrayList<TRepositorio> repositorios = new ArrayList<>();

    // ruta donde estan los ficheros de datos del servidor(lo uso en random acess
    // file)
    private String path = "";

    public GestorBibliotecaServidor() throws RemoteException {
        super();
        try {
            // osbtengo la ruta del directorio donde estamos(como tu nos dijiste con
            // canonicalPath)
            path = new File(".").getCanonicalPath();
            path += "\\";

            // System.out.println("Ruta del servidor: " + path);
        } catch (Exception e) {
            System.out.println("Error al obtener la ruta: " + e.getMessage());
        }
    }

    private void ordenar(ArrayList<TLibro> lista) {

        lista.sort(new Comparator<TLibro>() {
            @Override
            public int compare(TLibro o1, TLibro o2) {
                int C = 0;
                switch (CampoOrdenacion) {
                    case 0:
                        C = o1.getIsbn().compareTo(o2.getIsbn());
                        break;
                    case 1:
                        C = o1.getTitulo().compareTo(o2.getTitulo());
                        break;
                    case 2:
                        C = o1.getAutor().compareTo(o2.getAutor());
                        break;
                    case 3:
                        C = Integer.compare(o1.getAnio(), o2.getAnio());
                        break;
                    case 4:
                        C = o1.getPais().compareTo(o2.getPais());
                        break;
                    case 5:
                        C = o1.getPais().compareTo(o2.getPais());
                        break;
                    case 6:
                        C = Integer.compare(o1.getNoLibros(), o2.getNoLibros());
                        break;
                    case 7:
                        C = Integer.compare(o1.getNoPrestados(), o2.getNoPrestados());
                        break;
                    case 8:
                        C = Integer.compare(o1.getNoListaEspera(), o2.getNoListaEspera());
                        break;
                }
                return C;
            }
        });
    }

    @Override
    public int Conexion(String Passwd) throws RemoteException {

        if (IdAdmin != -1) {
            return -1;
        }

        if (!Passwd.equals("5634989")) {
            return -2;
        }

        Random r = new Random();
        IdAdmin = r.nextInt(1000000) + 1;

        return IdAdmin;
    }

    @Override
    public boolean Desconexion(int Ida) throws RemoteException {

        if (IdAdmin == -1) {
            return false;
        }

        if (IdAdmin != Ida) {
            return false;
        }

        IdAdmin = -1;

        return true;
    }

    @Override
    public int AbrirRepositorio(int Ida, String NomFichero) throws RemoteException {

        if (IdAdmin == -1) {
            return -1;
        }

        if (IdAdmin != Ida) {
            return -1;
        }

        for (int i = 0; i < repositorios.size(); i++) {

            TRepositorio rep = repositorios.get(i);
            if (rep.fichero.equals(NomFichero)) {
                return -2;
            }
        }

        try {

            String aux = path + NomFichero;

            // System.out.println("LLEGA AQUI 1");

            RandomAccessFile fich = new RandomAccessFile(aux, "r");

            int cont = fich.readInt();

            /*
              String nom = fich.readUTF();
              String direc = fich.readUTF();
              TRepositorio repoTemp = new TRepositorio(nom, direc, NomFichero);
             */

            String nombre = fich.readUTF();
            String dir = fich.readUTF();

            TRepositorio repo = new TRepositorio(nombre, dir, NomFichero);

            for (int i = 0; i < cont; i++) {

                TLibro l = new TLibro();

                String isbn = fich.readUTF();
                l.setIsbn(isbn);

                String titulo = fich.readUTF();
                l.setTitulo(titulo);

                String autor = fich.readUTF();
                l.setAutor(autor);

                int anio = fich.readInt();
                l.setAnio(anio);

                String pais = fich.readUTF();
                l.setPais(pais);

                String idioma = fich.readUTF();
                l.setIdioma(idioma);

                int noLibros = fich.readInt();
                l.setNoLibros(noLibros);

                int noPrestados = fich.readInt();
                l.setNoPrestados(noPrestados);

                int noListaEspera = fich.readInt();
                l.setNoListaEspera(noListaEspera);

                repo.libros.add(l);
            }

            fich.close();

            ordenar(repo.libros);
            repositorios.add(repo);

            return 1;

        } catch (IOException e) {

            System.out.println("ERROR al abrir el repositorio: " + e.getMessage());

            return 0;
        }
    }

    @Override
    public int GuardarRepositorio(int Ida, int Repo) throws RemoteException {

        if (IdAdmin == -1) {
            return -1;
        }

        if (IdAdmin != Ida) {
            return -1;
        }

        if (Repo == -1) {

            for (int i = 0; i < repositorios.size(); i++) {

                TRepositorio rep = repositorios.get(i);
                boolean Ok = guardar(rep);
                if (Ok == false) {
                    return 0;
                }
            }
            return 1;
        }

        if (Repo < 0 || Repo >= repositorios.size()) {
            return -2;
        }

        TRepositorio rep = repositorios.get(Repo);
        boolean resultado = guardar(rep);

        if (resultado == true) {
            return 1;
        }

        return 0;
    }

    @Override
    public int NRepositorios(int Ida) throws RemoteException {

        if (IdAdmin == -1) {
            return -1;
        }

        if (IdAdmin != Ida) {
            return -1;
        }

        return repositorios.size();
    }

    @Override
    public TDatosRepositorio DatosRepositorio(int Ida, int Repo) throws RemoteException {

        if (IdAdmin == -1) {
            return null;
        }

        if (IdAdmin != Ida) {
            return null;
        }

        if (Repo < 0 || Repo >= repositorios.size()) {
            return new TDatosRepositorio();
        }

        TRepositorio r = repositorios.get(Repo);

        String nombre = r.nombre;
        String dir = r.direccion;
        int nLibros = r.libros.size();

        return new TDatosRepositorio(nombre, dir, nLibros);
    }

    @Override
    public int NuevoLibro(int Ida, TLibro Libro, int Repo) throws RemoteException {

        if (IdAdmin == -1) {
            return -1;
        }

        if (IdAdmin != Ida) {
            return -1;
        }

        if (Repo < 0 || Repo >= repositorios.size()) {
            return -2;
        }

        boolean repetido = false;

        // buscamos si ya existe el libro pa no repetirlo
        for (int i = 0; i < repositorios.size(); i++) {

            TRepositorio rep = repositorios.get(i);
            // System.out.println("buscando en: " + rep.nombre);

            for (int j = 0; j < rep.libros.size(); j++) {
                TLibro lib = rep.libros.get(j);
                if (lib.getIsbn().equals(Libro.getIsbn())) {
                    repetido = true;
                }
            }
        }

        if (repetido) {
            return 0;
        }

        repositorios.get(Repo).libros.add(Libro);
        /* Libro.setNoLibros(1); */
        ordenar(repositorios.get(Repo).libros);

        return 1;
    }

    @Override
    public int Comprar(int Ida, String Isbn, int NoLibros) throws RemoteException {

        if (IdAdmin == -1) {
            return -1;
        }

        if (IdAdmin != Ida) {
            return -1;
        }

        for (int i = 0; i < repositorios.size(); i++) {

            TRepositorio rep = repositorios.get(i);
            for (int j = 0; j < rep.libros.size(); j++) {
                TLibro lib = rep.libros.get(j);

                if (lib.getIsbn().equals(Isbn)) {

                    // sumamos los q se compran al stock
                    int actual = lib.getNoLibros();
                    lib.setNoLibros(actual + NoLibros);

                    int espera = lib.getNoListaEspera();
                    int disponibles = lib.getNoLibros();

                    // cuantos de la lista de espera se pueden atender
                    int cant;
                    if (espera < disponibles) {
                        cant = espera;
                    } else {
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

    @Override
    public int Retirar(int Ida, String Isbn, int NoLibros) throws RemoteException {

        if (IdAdmin == -1) {
            return -1;
        }

        if (IdAdmin != Ida) {
            return -1;
        }

        for (int i = 0; i < repositorios.size(); i++) {

            TRepositorio rep = repositorios.get(i);
            for (int j = 0; j < rep.libros.size(); j++) {

                TLibro lib = rep.libros.get(j);

                if (lib.getIsbn().equals(Isbn)) {

                    int disponibles = lib.getNoLibros();

                    if (disponibles < NoLibros) {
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

    @Override
    public boolean Ordenar(int Ida, int Campo) throws RemoteException {

        if (IdAdmin == -1) {
            return false;
        }

        if (IdAdmin != Ida) {
            return false;
        }

        CampoOrdenacion = Campo;

        for (int i = 0; i < repositorios.size(); i++) {
            TRepositorio rep = repositorios.get(i);
            ordenar(rep.libros);
        }

        return true;
    }

    @Override
    public int NLibros(int Repo) throws RemoteException {

        if (Repo == -1) {
            int total = 0;

            for (int i = 0; i < repositorios.size(); i++) {
                TRepositorio rep = repositorios.get(i);
                total = total + rep.libros.size();
            }
            return total;
        }

        if (Repo < 0 || Repo >= repositorios.size()) {
            return -1;
        }

        return repositorios.get(Repo).libros.size();
    }

    @Override
    public int Buscar(int Ida, String Isbn) throws RemoteException {

        if (IdAdmin == -1) {
            return -1;
        }

        if (IdAdmin != Ida) {
            return -1;
        }

        // creo el ArrayList de mezcla con todos los repositorios y todos los libros
        ArrayList<TLibro> mezcla = new ArrayList<>();
        for (int i = 0; i < repositorios.size(); i++) {

            TRepositorio rep = repositorios.get(i);
            for (int j = 0; j < rep.libros.size(); j++) {
                mezcla.add(rep.libros.get(j));
            }
        }
        // ordeno la mezcla
        ordenar(mezcla);

        int posEncontrada = -2;

        for (int i = 0; i < mezcla.size(); i++) {
            TLibro l = mezcla.get(i);

            String isbnActual = l.getIsbn();
            if (isbnActual.equals(Isbn)) {
                posEncontrada = i;
            }
        }

        return posEncontrada;
    }

    @Override
    public TLibro Descargar(int Ida, int Repo, int Pos) throws RemoteException {

        ArrayList<TLibro> lista;

        if (Repo == -1) {
            // creo el ArrayList de mezcla con todos los repositorios y todos los libros
            ArrayList<TLibro> lista2 = new ArrayList<>();
            for (int i = 0; i < repositorios.size(); i++) {

                TRepositorio rep = repositorios.get(i);
                for (int j = 0; j < rep.libros.size(); j++) {
                    lista2.add(rep.libros.get(j));
                }
            }
            // ordeno la mezcla
            ordenar(lista2);
            // y la asigno a lista
            lista = lista2;

        } else {
            if (Repo < 0 || Repo >= repositorios.size()) {
                return null;
            }
            lista = repositorios.get(Repo).libros;
        }

        if (Pos < 0 || Pos >= lista.size()) {
            return null;
        }

        TLibro l = lista.get(Pos);

        String isbn = l.getIsbn();
        String titulo = l.getTitulo();
        String autor = l.getAutor();
        int anio = l.getAnio();
        String pais = l.getPais();
        String idioma = l.getIdioma();
        int noLibros = l.getNoLibros();
        int noPrestados = l.getNoPrestados();
        int noListaEspera = l.getNoListaEspera();

        TLibro copia = new TLibro(isbn, titulo, autor, anio, pais, idioma, noLibros, noPrestados, noListaEspera);

        // si no es admin ocultamos algunos datos
        if (IdAdmin == -1 || IdAdmin != Ida) {
            copia.setNoPrestados(0);
            copia.setNoListaEspera(0);
        }

        return copia;
    }

    @Override
    public int Prestar(int Pos) throws RemoteException {

        // creo el ArrayList de mezcla con todos los repositorios y todos los libros
        ArrayList<TLibro> mezcla = new ArrayList<>();
        for (int i = 0; i < repositorios.size(); i++) {

            TRepositorio rep = repositorios.get(i);
            for (int j = 0; j < rep.libros.size(); j++) {
                mezcla.add(rep.libros.get(j));
            }
        }
        // ordeno la mezcla
        ordenar(mezcla);

        if (Pos < 0) {
            return -1;
        }

        if (Pos >= mezcla.size()) {
            return -1;
        }

        TLibro libro = mezcla.get(Pos);

        int disponibles = libro.getNoLibros();

        if (disponibles > 0) {
            // le resto porq hay uno menos
            libro.setNoLibros(disponibles - 1);
            // y se suma uno a prestados
            libro.setNoPrestados(libro.getNoPrestados() + 1);
        } else {
            libro.setNoListaEspera(libro.getNoListaEspera() + 1);
        }

        for (int i = 0; i < repositorios.size(); i++) {
            TRepositorio r = repositorios.get(i);

            if (r.libros.contains(libro)) {
                ordenar(r.libros);
                break;
            }
        }

        if (libro.getNoPrestados() > 0) {
            return 1;
        }

        return 0;
    }

    @Override
    public int Devolver(int Pos) throws RemoteException {

        // creo el ArrayList de mezcla con todos los repositorios y todos los libros
        ArrayList<TLibro> mezcla = new ArrayList<>();
        for (int i = 0; i < repositorios.size(); i++) {

            TRepositorio rep = repositorios.get(i);
            for (int j = 0; j < rep.libros.size(); j++) {
                mezcla.add(rep.libros.get(j));
            }
        }
        ordenar(mezcla);

        // System.out.println("devolviendo...");
        if (Pos < 0) {
            return -1;
        }

        if (Pos >= mezcla.size()) {
            return -1;
        }

        TLibro libro = mezcla.get(Pos);
        int codigo;

        int enEspera = libro.getNoListaEspera();
        int prestados = libro.getNoPrestados();

        if (enEspera > 0) {

            libro.setNoListaEspera(enEspera - 1);
            libro.setNoPrestados(prestados + 1);
            codigo = 0;

        } else if (prestados > 0) {

            // quitamos 1 de los libros prstados y lo sumamos a los disponibles en stock
            libro.setNoPrestados(prestados - 1);
            libro.setNoLibros(libro.getNoLibros() + 1);

            codigo = 1;

        } else {
            return 2;
        }

        for (int i = 0; i < repositorios.size(); i++) {
            TRepositorio rep = repositorios.get(i);

            if (rep.libros.contains(libro)) {
                ordenar(rep.libros);
                // break;
            }
        }

        return codigo;
    }

    // funcion auxiliar pa guardar los repositorios 
    public boolean guardar(TRepositorio rep) {

        if (rep == null) {
            return false;
        }

        if (rep.fichero == null) {
            return false;
        }

        if (rep.fichero.equals("")) {
            return false;
        }

        try {

            String rutaCompleta = path + rep.fichero;
            RandomAccessFile fich = new RandomAccessFile(rutaCompleta, "rw");


            int numLibros = rep.libros.size();
            fich.writeInt(numLibros);
            fich.writeUTF(rep.nombre);
            fich.writeUTF(rep.direccion);

            for (int i = 0; i < rep.libros.size(); i++) {

                TLibro l = rep.libros.get(i);

                fich.writeUTF(l.getIsbn());
                fich.writeUTF(l.getTitulo());
                fich.writeUTF(l.getAutor());
                fich.writeInt(l.getAnio());
                fich.writeUTF(l.getPais());
                fich.writeUTF(l.getIdioma());
                fich.writeInt(l.getNoLibros());
                fich.writeInt(l.getNoPrestados());
                fich.writeInt(l.getNoListaEspera());
            }

            fich.close();

            return true;

        } catch (Exception e) {
            return false;
        }
    }
}
