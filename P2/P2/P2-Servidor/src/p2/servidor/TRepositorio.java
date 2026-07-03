package p2.servidor;

/**
 *
 * @author darama
 */

import java.util.ArrayList;

public class TRepositorio {

    String nombre;
    String direccion;
    String fichero;
    ArrayList<TLibro> libros = new ArrayList<>();

    public TRepositorio(String nombre, String direccion, String fichero) {
        this.nombre = nombre;
        this.direccion = direccion;
        this.fichero = fichero;
    }
}
