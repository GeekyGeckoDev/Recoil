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
       IncidentUpdateAssignmentDto dto,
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
    }
}
