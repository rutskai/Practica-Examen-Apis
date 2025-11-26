using System.Text.Json;
using Models;

namespace Functions
{

    class JsonDeserializer
    {
        static HttpClient client = new HttpClient();

        public static async Task<Results?> GetDogBreedAsync(string breed)
        {

            try
            {
                var response = await

                client.GetAsync($"https://dog.ceo/api/breed/{breed.ToLower()}/images/random");


                var content = await response.Content.ReadAsStringAsync();
                var contentObj = JsonSerializer.Deserialize<Results>(content);
                return contentObj;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al consultar la API: {ex.Message}");
                return null;
            }

        }
    }
}