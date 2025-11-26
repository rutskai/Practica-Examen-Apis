using System.Text.Json.Serialization;

namespace Models
{
    public class Results
    {
         [JsonPropertyName("message")]
        public String Message {get; set;}="";
        [JsonPropertyName("status")]
         public String Status {get; set;}="";

         [JsonPropertyName("code")]
        public int? Code { get; set; }
    }

      public class SavedDog
    {
        public string Breed { get; set; } ="";
        public string Url { get; set; }="";
    }
}