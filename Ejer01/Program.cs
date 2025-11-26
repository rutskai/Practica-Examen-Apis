
using Functions;

class Program
{

    public static List<Models.SavedCharacter> personajesGuardados = new List<Models.SavedCharacter>();

    static async Task Main(string[] args)
    {

        while (true)
        {
            Console.WriteLine("\n=== Aplicación de personajes ===");
            Console.WriteLine("1) Buscar un personaje\n2) Listar personajes guardados\n3) Salir");
            Console.WriteLine("\nPor favor, elige una opción:");
            int option;

            while (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Entrada inválida. Por favor ingresa un número:");
            }


            switch (option)
            {
                case 1:
                    await GetCharacter.GetSearchCharacter(personajesGuardados);
                    break;

                case 2:
                    ListCharacters.ShowListCharacters(personajesGuardados);
                    break;
                case 3:
                Console.WriteLine("Saliendo...");
                    return;
                default:
                    Console.WriteLine("Solo hay 3 opciones.");
                    break;
            }
        }
    }
}


