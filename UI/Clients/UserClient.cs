namespace UI.Clients
{
    public class UserClient
    {
        private readonly HttpClient _httpClient;

        public UserClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task UpdateUserRoleAsync (UpdateUserRoleDto dto, Guid userId)
        {
            var response = await _httpClient.PatchAsJsonAsync(
                $"api/user/{userId}/role",
                dto);
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Response: {content}");
            response.EnsureSuccessStatusCode();
        }
    }
}
