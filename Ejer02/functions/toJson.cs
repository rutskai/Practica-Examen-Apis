
using System.Text.Json;

namespace Functions
{

    class ToJson
    {

        public static void SaveArrayToJson(List<Models.SavedDog> perrosGuardados)
    {
        string json = JsonSerializer.Serialize(perrosGuardados, new JsonSerializerOptions
        {
            WriteIndented = true
        });


        File.WriteAllText("./savedDogs.json", json);

        Console.WriteLine("Archivo JSON guardado correctamente.");
    }

    }
}