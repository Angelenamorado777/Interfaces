public class Laptop : IDispositivoElectronico
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; set; }
        public int NivelBateria { get; set; }

        public Laptop(string marca, string modelo, int nivelBateria)
        {
            Marca = marca;
            Modelo = modelo;
            NivelBateria = nivelBateria;
            EstaEncendido = false; 
        }
        public void Encender()
        {
            EstaEncendido = true;
            Console.WriteLine($"{Marca} {Modelo} se ha encendido.");
        }

        public void Apagar()
        {
            EstaEncendido = false;
            Console.WriteLine($"{Marca} {Modelo} se ha apagado.");
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "Encendida" : "Apagada";
            Console.WriteLine($"Laptop: {Marca} {Modelo} | Estado: {estado} | Batería: {NivelBateria}%");
            Console.WriteLine();
        }
    }