using System;
using System.ServiceModel;

namespace ServidorBiblioteca
{
    class Servidor
    {
        static void Main(string[] args)
        {
           
                Console.WriteLine("***** Host del Servicio GestorBibliotecario WCF *****");

                using (ServiceHost nuestrohost = new ServiceHost(typeof(ServicioBiblioteca_SW.ServicioBiblioteca)))
                {
                   Console.WriteLine(nuestrohost);


                    // abrimos nuestro servidor como se hace en los apuntes del tema 6
                    nuestrohost.Open();
                    Console.WriteLine("Servidor funcionando .....");

                    Console.WriteLine("Nombre: {0}", nuestrohost.Description.ConfigurationName);
                    Console.WriteLine("Puerto: {0}", nuestrohost.BaseAddresses[0].Port);
                    Console.WriteLine("Path: {0}", nuestrohost.BaseAddresses[0].LocalPath);
                    Console.WriteLine("Protocolo: {0} ", nuestrohost.BaseAddresses[0].Scheme);
                    

                    Console.WriteLine("Pulsa una tecla para cerrarlo");
                    Console.ReadLine();

                    nuestrohost.Close();
                }
            
            
        }
    }
}
