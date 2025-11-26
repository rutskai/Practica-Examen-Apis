
namespace Functions
{
    class ListCharacters
    {
        public static void ShowListCharacters(List<Models.SavedCharacter> savedCharacters)
        {

            if (savedCharacters!=null && savedCharacters?.Count>0)
            {
                
            Console.WriteLine("=== MIS PERSONAJES ===");
           int count=1;
            foreach (var character in savedCharacters)
            {
                Console.WriteLine($"{count}. {character.Name} ({character.Species} - {character.Status})");
                count++;
            }
            }
            else
            {
                Console.WriteLine("No hay personajes disponibles.");
                return;
            }



        }
    }
}