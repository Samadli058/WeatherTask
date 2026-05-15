using Newtonsoft.Json;
using System.Net.Http;

namespace WeatherTask
{
    public class WeatherResponse
    {
        public MainInfo main { get; set; }
        public WeatherInfo[] weather { get; set; }
        public string name { get; set; }
    }

    public class MainInfo
    {
        public double temp { get; set; }
        public int humidity { get; set; }
    }

    public class WeatherInfo
    {
        public string description { get; set; }
    }

    public class WeatherService
    {
        private const string ApiKey = "API";
        private const string BaseUrl =
            "https://api.openweathermap.org/data/2.5/weather?q=";

        private readonly HttpClient _client;

        public WeatherService()
        {
            _client = new HttpClient();
        }

        public async Task<WeatherResponse> GetWeatherAsync(string city)
        {
            string url =
                $"{BaseUrl}{city}&appid={ApiKey}&units=metric";

            HttpResponseMessage response =
                await _client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Seher tapilmadi");
                return null;
            }

            string json =
                await response.Content.ReadAsStringAsync();

            WeatherResponse data =
                JsonConvert.DeserializeObject<WeatherResponse>(json);

            return data;
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            WeatherService service = new WeatherService();

            Console.Write("Seher daxil edin: ");
            string city = Console.ReadLine();

            WeatherResponse result =
                await service.GetWeatherAsync(city);

            if (result != null)
            {
                Console.WriteLine("\n------ HAVA MELUMATI ------");

                Console.WriteLine($"Seher      : {result.name}");
                Console.WriteLine($"Temperatur : {result.main.temp} C");
                Console.WriteLine($"Rutubet    : {result.main.humidity}%");
                Console.WriteLine($"Hava       : {result.weather[0].description}");
            }
        }
    }
}