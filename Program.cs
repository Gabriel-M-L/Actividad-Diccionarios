namespace Actividad_Diccionarios;
class Program
{
    static Dictionary <string, int> stock = new Dictionary<string, int>();
    static void Main(string[] args)
    {
        stock.Add("madera", 0);
        stock.Add("hierro", 0);
        stock.Add("soga", 0);
        List<string> opciones = new List<string>(){"Ver inventario.", "Actualizar el stock.", "Consumir un recurso.", "Consultar recurso.", "Salir."};
        int cantidadOpciones = opciones.Count;
            int opcionElegida;
            int nSeleccionado = 0;
        
            do
            {
                
                MostrarMenu(opciones, nSeleccionado, "");
                opcionElegida = PedirOpcionNum(cantidadOpciones, "Seleccione una opción: ");
                ejecutarOpcion(opciones, opcionElegida, cantidadOpciones); 
            }while(opcionElegida != cantidadOpciones);
    }
    private static void ejecutarOpcion(List<string> opciones, int nElegido, int cantidadOpciones)
        {
            if (nElegido != cantidadOpciones)
            {
                Console.WriteLine("\nLa opcion elegida fue " + opciones[nElegido - 1] + ".");
                string material;
                int cantidad;
                switch(nElegido)
                {
                    case 1:
                    foreach(var coso in stock){
                        Console.WriteLine(coso);
                    }
                    break;

                    case 2:
                    material = ingresarString("Ingrese el material que quiere agregar stock: ");
                    cantidad = ingresarInt("Ingrese la cantidad que quiere agregar: ");
                    if (stock.ContainsKey(material)){
                        stock[material] += cantidad;
                    }
                    else{
                        stock.Add(material, cantidad);
                    }
                    break;

                    case 3:
                    material = ingresarString("Ingrese el material que quiere restar stock: ");
                    cantidad = ingresarInt("Ingrese la cantidad que quiere restar: ");
                    if (stock.ContainsKey(material) && cantidad < stock[material]){
                        stock[material] -= cantidad;
                        if (stock[material] < 5){
                            Console.WriteLine("Peligro, el stock de " + material + " es muy bajo.");
                        }
                    }
                    break;

                    case 4:
                    material = ingresarString("Ingrese el material que quiere restar stock: ");
                    if (stock.ContainsKey(material)){
                        Console.WriteLine("Stock: " + stock[material] + ".");
                    }
                    break;
                }
            }
        }
    private static int PedirOpcionNum(int cantidadOpciones, string v)
        {
            int numero = ingresarInt(v);
            while (numero < 1 || numero>cantidadOpciones) 
            {
                Console.WriteLine("Ingrese los datos correctamente.");
                numero = ingresarInt(v);
            }
            return numero;
        }
    private static int ingresarInt(string v)
        {
            int numero = 0;
            Console.Write(v);
            while(int.TryParse(Console.ReadLine(),out numero) && numero < 0){
                Console.WriteLine("ingrese los datos correctamente.");
                Console.Write(v);
            }
            return numero;
        }
         private static double ingresarDouble(string v)
        {
            Console.Write(v);
            double numero = double.Parse(Console.ReadLine());
            return numero;
        }
        private static string ingresarString(string v)
        {
            Console.Write(v);
            string texto = Console.ReadLine().ToLower();
            return texto;
        }
     private static void MostrarMenu(List<string> opciones, int nSeleccionado, string v)
        {
            Console.WriteLine();
            for (int i = 0; i < opciones.Count; i++)
            {
                Console.WriteLine((i + 1)+ ".   " + opciones[i]);
            }
            Console.WriteLine(v);
        }
}