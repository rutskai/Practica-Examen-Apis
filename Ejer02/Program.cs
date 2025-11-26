using Functions;
class Programs
{


    static async Task Main(string[] args)
    {
        List<Models.SavedDog> perrosGuardados = new List<Models.SavedDog>();


        while (true)
        {

            Console.WriteLine("\n=== Aplicación de razas de perros ===");
            Console.WriteLine("1) Buscar raza de perro\n2) Listar razas guardadas\n3) Guardar en Json\n4) Salir");
            Console.WriteLine("\nIngrese la opción deseada:");
            int option;

            while (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Entrada inválida. Por favor ingresa un número.");
            }


            switch (option)
            {
                case 1:
                    await SearchDogBreed.GetSearchDogBreed(perrosGuardados);
                    break;
                case 2:
                    ListSavedDogs.GetListSavedDogs(perrosGuardados);
                    break;

                case 3:
                    ToJson.SaveArrayToJson(perrosGuardados);
                    break;
                case 4:
                    Console.WriteLine("Saliendo...");
                    return;
                default:
                    Console.WriteLine("Solo hay 4 opciones.");
                    break;
            }
        }
    }
}
