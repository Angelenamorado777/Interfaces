namespace Dispositivos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Telefono telefono = new Telefono("Samsung", "Galaxy S22");
            Laptop laptop = new Laptop("Acer", "Predator Helios Neo", 85);

            Console.WriteLine(" ESTADO INICIAL");
            telefono.MostrarEstado();
            laptop.MostrarEstado();

            Console.WriteLine("ENCENDIENDO DISPOSITIVOS");
            telefono.Encender();
            laptop.Encender();
            Console.WriteLine();
            telefono.MostrarEstado();
            laptop.MostrarEstado();

            Console.WriteLine("APAGANDO DISPOSITIVOS");
            telefono.Apagar();
            laptop.Apagar();
            Console.WriteLine();
            telefono.MostrarEstado();
            laptop.MostrarEstado();

            Console.ReadKey();
        }
    }
}