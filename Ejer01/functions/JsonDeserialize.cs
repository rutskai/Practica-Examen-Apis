
using System.Text.Json;
using Models;

namespace Functions
{
    

class JsonDeserialize
{


static HttpClient client = new HttpClient();

    public static async Task<CharacterResults?> GetCharacterAsync(string name)
    {
        
        try
        {
           
            var response = await client.GetAsync($"https://rickandmortyapi.com/api/character/?name={name.ToLower()}");
         

            if (!response.IsSuccessStatusCode) return null;
            var responseString = await response.Content.ReadAsStringAsync();
            var content=JsonSerializer.Deserialize<CharacterResults>(responseString);

            return content;
            
           

        }
        catch { return null; }

}

    }
}