
using System.Text.Json;


namespace Functions
{
    class LoadJson
    {

         public static List<Models.SavedDog>? LoadFromJson()
{
    if (!File.Exists("personajes.json"))
        return null;

    string json = File.ReadAllText("personajes.json");

    return JsonSerializer.Deserialize<List<Models.SavedDog>>(json);
}

    }
}
