

using Models;

namespace Functions
{
    class GetCharacter
    {
        public static async Task GetSearchCharacter(List<Models.SavedCharacter> savedCharacters)
        {

            Console.WriteLine("Por favor, introduce el nombre del personaje:");
            string nameCharacter = (Console.ReadLine() ?? "").ToLower();

            try
            {

                var content = await JsonDeserialize.GetCharacterAsync(nameCharacter);

                if (content == null || content?.Results == null)
                {
                    Console.WriteLine("Error al acceder al contenido.");
                    return;
                }

                var characterSelected = content?.Results.FirstOrDefault();

                if (characterSelected == null)
                {
                    Console.WriteLine("No se encontró ningún personaje con ese nombre.");
                    return;
                }

                string name = characterSelected.Name;
                string status = characterSelected.Status;
                string gender = characterSelected.Gender;
                string species = characterSelected.Species;

                if (name == null || status == null || gender == null || species == null)
                {
                    Console.WriteLine("Personaje no encontrado.");
                    return;
                }
                Console.WriteLine($"\nNombre: {name}\nEstado: {status}\nEspecie: {species}\nGénero: {gender} ");

                Console.WriteLine("\nDesea guardar el personaje (s/n)?");
                string option = (Console.ReadLine() ?? "").ToLower();


                if (option == "s")
                {
                    foreach (var characters in savedCharacters)
                    {
                        if (characters.Name == name)
                        {
                            Console.WriteLine("El personaje está repetido.");
                            return;
                        }
                    }
                    savedCharacters.Add(new SavedCharacter { Name = name, Status = status, Species = species });
                    Console.WriteLine("\nPersonaje guardado correctamente...");

                }
                else
                {
                    Console.WriteLine("Saliendo...");
                    return;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error: {ex.Message}");
                return;
            }


        }
    }
}