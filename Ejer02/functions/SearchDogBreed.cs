
using Models;

namespace Functions
{

    class SearchDogBreed
    {

        public static async Task GetSearchDogBreed(List<Models.SavedDog> perrosGuardados)
        {

            Console.WriteLine("Por favor, ingrese la raza del perro:");
            string breed = (Console.ReadLine() ?? "").ToLower();

            try
            {
                var content = await JsonDeserializer.GetDogBreedAsync(breed);

                if (content == null)
                {
                    Console.WriteLine("No se han encontrado los datos.");
                    return;
                }
                string url = content.Message;
                int? error = content.Code;

                if(url==null){
                    Console.WriteLine("Error accediendo a la url.");
                    return;
                }



                if (error == 404)
                {
                    Console.WriteLine("No se ha encontrado la raza de perro.");
                    return;
                }
                else
                {
                    Console.WriteLine($"\nRaza: {breed}\nImagen: {url}");
                    Console.WriteLine("\nQuieres guardarlo en tu lista?");
                    string option = (Console.ReadLine() ?? "").ToLower();
                    if (option == "s")
                    {


                        foreach (var dog in perrosGuardados)
                        {
                            if (dog.Breed == breed)
                            {
                                Console.WriteLine("Perro repetido.");
                                return;
                            }
                        }

                        perrosGuardados.Add(new SavedDog { Breed = breed, Url = url });
                        Console.WriteLine("\nPerro guardado exitosamente.");

                    }
                    else
                    {
                        Console.WriteLine("Saliendo...");
                        return;
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de la API: {ex.Message}");
                return;
            }
        }
    }
}