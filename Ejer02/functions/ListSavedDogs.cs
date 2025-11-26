

namespace Functions
{
    class ListSavedDogs
    {
        public static void GetListSavedDogs(List<Models.SavedDog> perrosGuardados)
        {
              if (perrosGuardados.Count == 0)
            {
                Console.WriteLine("No hay razas guardadas.");
                return;
            }

            int count=1;

            Console.WriteLine("\n=== Razas guardadas ===");
           foreach (var perro in perrosGuardados)
           {
            Console.WriteLine($"{count}. {perro.Breed} -> {perro.Url}");
            count ++;
           }



        }
    }
}