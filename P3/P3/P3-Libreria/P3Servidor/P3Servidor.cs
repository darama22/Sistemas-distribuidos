using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;

namespace P3_Libreria
{
    class P3Servidor
    {
        static void Main(string[] args)
        {
            try
            {

                ChannelServices.RegisterChannel(new TcpChannel(2026), false);
                //lo pongo a false por la seguridad

                // registramos el gestor con el modo de singleton 
                RemotingConfiguration.RegisterWellKnownServiceType(
                    typeof(GestorBibliotecaServidor),
                    "GestorBiblioteca",
                    WellKnownObjectMode.Singleton);

                Console.WriteLine("Servidor de C# Funcionando en Remoting ....");
                Console.WriteLine("Pulsa enter para cerrarlo.....");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error : " + ex.Message);
                Console.ReadLine();
            }
        }
    }
}
 