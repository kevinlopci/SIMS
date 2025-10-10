using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace SimsConsole.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient()
        {
            // WHY: one shared HttpClient avoids socket exhaustion
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5000") // placeholder, update later
            };
        }

        // WHY: async task placeholder for when backend exists
        public async Task<string> GetIncidentsAsync()
        {
            // temporary dummy response
            await Task.Delay(100); 
            return "[TODO] API call not implemented yet";
        }
    }
}