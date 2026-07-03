
package p2.servidor;

/**
 *
 * @author darama
 */

import java.io.Serializable;

public class TDatosRepositorio implements Serializable {

    private String nombre;
    private String direccion;
    private int nLibros;

    public TDatosRepositorio() {
        nombre = "???";
        direccion = "";
        nLibros = 0;
    }

    public TDatosRepositorio(String nombre, String direccion, int nLibros) {
        this.nombre = nombre;
        this.direccion = direccion;
        this.nLibros = nLibros;
    }

    public String getNombre() {
        return nombre;
    }

    public String getDireccion() {
        return direccion;
    }

    public int getNLibros() {
        return nLibros;
    }
}
