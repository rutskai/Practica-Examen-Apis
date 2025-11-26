using System.Text.Json.Serialization;

namespace Models
{

    public class CharacterResults
    {
        [JsonPropertyName("results")]
        public List<Character> Results { get; set; } = new List<Character>();
    }

    public class Character
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("species")]
        public string Species  { get; set; } = "";
        [JsonPropertyName("name")]
        public String Name { get; set; } = "";
        [JsonPropertyName("status")]
        public String Status { get; set; } = "";
        [JsonPropertyName("gender")]
        public String Gender { get; set; } = "";
    }

    public class SavedCharacter
    {
        public string Name { get; set; } = "";
        public string Status { get; set; } = "";
        public string Species { get; set; } = "";
        
    }

}