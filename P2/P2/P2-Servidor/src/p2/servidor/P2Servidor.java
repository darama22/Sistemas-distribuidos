
package p2.servidor;

/**
 *
 * @author darama
 */

import java.rmi.RemoteException;
import java.rmi.registry.LocateRegistry;
import java.rmi.registry.Registry;

public class P2Servidor {

    public static void main(String[] args) {
        try {

            Registry registro = LocateRegistry.createRegistry(2026);
            GestorBibliotecaServidor gestor = new GestorBibliotecaServidor();
            registro.rebind("GestorBiblioteca", gestor);

            System.out.println("Servidor Funcionando ....");

        } catch (RemoteException e) {
            System.out.println("Error: " + e.getMessage());
        }
    }
}
