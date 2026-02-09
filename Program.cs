using static System.Console;
using System.Net.Http;
using System.Net.Http.Json;

namespace PokeApi
{
    public class PokeApiResponse
    {
        public List<Pokemon> Results { get; set; } = new List<Pokemon>();
    }

    public class Pokemon
    {
        public string Name {get; set;} = "";
        public string Url { get; set; } = "";
    }
    class Program
    {
        static async Task Main()
        {
            using HttpClient client = new HttpClient();

            PokeApiResponse? response =
                await client.GetFromJsonAsync<PokeApiResponse>
                    ("https://pokeapi.co/api/v2/pokemon?limit=10");

            if (response == null)
            {
                WriteLine("No data received.");
                return;
            }

            WriteLine("Pokemon I've caught so far!");

            foreach (Pokemon pokemon in response.Results)
            {
                WriteLine(pokemon.Name);
            }
        }
    }
}