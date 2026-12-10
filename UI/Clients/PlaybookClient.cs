using Shared.DTOs;

namespace UI.Clients
{
    public class PlaybookClient
    {
        private readonly HttpClient _httpClient;

        public PlaybookClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<HttpResponseMessage> CreatePlaybookAsync (PlaybookCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/playbook/create-playbook", dto);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Failed to create playbook");
            }

            return response;
        }
    }
}
