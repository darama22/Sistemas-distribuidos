package p2.servidor;

/**
 *
 * @author darama
 */

import java.io.Serializable;

public class TLibro implements Serializable {

    private String isbn;
    private String titulo;
    private String autor;
    private int anio;
    private String pais;
    private String idioma;
    private int noLibros;
    private int noPrestados;
    private int noListaEspera;

    public TLibro() {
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

    public TLibro(String isbn, String titulo, String autor, int anio, String pais, String idioma, int noLibros,int noPrestados, int noListaEspera) {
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

    public String getIsbn() {
        return isbn;
    }

    public String getTitulo() {
        return titulo;
    }

    public String getAutor() {
        return autor;
    }

    public int getAnio() {
        return anio;
    }

    public String getPais() {
        return pais;
    }

    public String getIdioma() {
        return idioma;
    }

    public int getNoLibros() {
        return noLibros;
    }

    public int getNoPrestados() {
        return noPrestados;
    }

    public int getNoListaEspera() {
        return noListaEspera;
    }

    public void setIsbn(String isbn) {
        this.isbn = isbn;
    }

    public void setTitulo(String titulo) {
        this.titulo = titulo;
    }

    public void setAutor(String autor) {
        this.autor = autor;
    }

    public void setAnio(int anio) {
        this.anio = anio;
    }

    public void setPais(String pais) {
        this.pais = pais;
    }

    public void setIdioma(String idioma) {
        this.idioma = idioma;
    }

    public void setNoLibros(int noLibros) {
        this.noLibros = noLibros;
    }

    public void setNoPrestados(int noPrestados) {
        this.noPrestados = noPrestados;
    }

    public void setNoListaEspera(int noListaEspera) {
        this.noListaEspera = noListaEspera;
    }

    private String Ajustar(String S, int Ancho) {
        byte v[] = S.getBytes();
        int c = 0;
        int len = 0;
        int uin;
        for (int i = 0; i < v.length; i++) {
            uin = Byte.toUnsignedInt(v[i]);
            if (uin > 128) {
                c++;
            }
        }

        len = c / 2;

        for (int i = 0; i < len; i++) {
            S = S + " ";
        }

        return S;
    }

    public void Mostrar(int Pos, boolean Cabecera) {
        if (Cabecera) {
            System.out
                    .println(String.format("%-5s%-58s%-18s%-4s%-4s%-4s", "POS", "TITULO", "ISBN", "DIS", "PRE", "RES"));
            System.out.println(String.format("     %-30s%-28s%-12s", "AUTOR", "PAIS (IDIOMA)", "AÑO"));
            for (int i = 0; i < 93; i++) {
                System.out.print("*");
            }
            System.out.print("\n");
        }

        String T = Ajustar(String.format("%-58s", titulo), 58);
        String A = Ajustar(String.format("%-30s", autor), 30);
        String PI = Ajustar(String.format("%-28s", pais + " (" + idioma + ")"), 28);

        System.out.println(
                String.format("%-5d%s%-18s%-4d%-4d%-4d", Pos + 1, T, isbn, noLibros, noPrestados, noListaEspera));
        System.out.println(String.format("     %s%s%-12d", A, PI, anio));
    }

}
