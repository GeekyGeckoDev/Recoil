using Shared.DTOs;

namespace UI.Clients
{
    public class ConfigClient
    {
        private readonly HttpClient _httpClient;

        public ConfigClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<HttpResponseMessage> CreateConfigAsync (ConfigCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/config/create-config", dto);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to create config. {response}");
            }

            return response;
        }

        public async Task<List<ConfigTableViewDto>> GetAllConfigsAsync ()
        {
            var response = await _httpClient.GetAsync("api/config/get-all-configs");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to get alert configurations. Status code: {response.StatusCode}");
            }
            var configs = await response.Content.ReadFromJsonAsync<List<ConfigTableViewDto>>();

            return configs ?? new List<ConfigTableViewDto>();

        }
    }
}
