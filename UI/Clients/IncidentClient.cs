using Shared.DTOs;

namespace UI.Clients
{
    public class IncidentClient
    {
        private readonly HttpClient _httpClient;

        public IncidentClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<IncidentTableviewDto>> GetIncidentsFromUserId ()
        {
            
            return await _httpClient.GetFromJsonAsync<List<IncidentTableviewDto>>("api/Incident/get-user-incidents")
                ?? new List<IncidentTableviewDto>();
        }

        public async Task<List<IncidentTableviewDto>> GetIncidentsByRoleAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<IncidentTableviewDto>>("api/Incident/get-incidents-by-role")
                ?? new List<IncidentTableviewDto>();
        }

        public async Task<IncidentInfoDto?> GetIncidentByIdAsync(Guid incidentId)
        {
            var response = await _httpClient.GetAsync(
                $"api/Incident/get-incident/{incidentId}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<IncidentInfoDto>();
        }

        public async Task<HttpResponseMessage> UpdateIncidentAsync(IncidentUpdateDto dto)
        {
            var response = await _httpClient.PatchAsJsonAsync("api/Incident/update-incident", dto);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Failed to update incident.");
            }

            return response;
        }


    }
}
