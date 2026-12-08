using Shared.DTOs;

namespace UI.Clients
{
    public class AssignmentClient
    {
        private readonly HttpClient _httpCLient;

        public AssignmentClient(HttpClient httpClient)
        {
            _httpCLient = httpClient;
        }

        public async Task<HttpResponseMessage> UpdateAssigmentAsync(
       AssignmentUpdateDto dto,
       Guid alertId)
        {
            var response = await _httpCLient.PatchAsJsonAsync(
                $"api/incident-assignment/update-assignment?alertId={alertId}",
                dto);

            var content = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Response: {content}");

            return response;
        }

        public async Task<List<IncidentAssignmentDto>> GetAssignmentsByUserIdAsync(Guid userId)
        {
            var response = await _httpCLient.GetAsync($"api/incident-assignment/assignments/{userId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to get assignments for user. Status code: {response.StatusCode}");
            }
            var assignments = await response.Content.ReadFromJsonAsync<List<IncidentAssignmentDto>>();
            return assignments ?? new List<IncidentAssignmentDto>();
        }

        public async Task<List<AssignmentInfoDto>> GetAssignmentsByIncidentIdAsync(Guid incidentId)
        {
            var response = await _httpCLient.GetAsync($"api/incident-assignment/assignments-by-incident/{incidentId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to get assignments for incident. Status code: {response.StatusCode}");
            }
            var assignments = await response.Content.ReadFromJsonAsync<List<AssignmentInfoDto>>();
            return assignments ?? new List<AssignmentInfoDto>();
        }
    }
}
