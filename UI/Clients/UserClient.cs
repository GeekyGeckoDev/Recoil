using Shared.DTOs.EmployeeDTOs;

namespace UI.Clients
{
    public class UserClient
    {
        private readonly HttpClient _httpClient;

        public UserClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task UpdateUserRoleAsync (UserRoleUpdateDto dto)
        {
            var response = await _httpClient.PatchAsJsonAsync(
                $"api/user/{dto.UserId}/role",
                dto);
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Response: {content}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<UserInfoDto> GetCurrentUserAsync()
        {
            var response = await _httpClient.GetAsync("api/user/me");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserInfoDto>();
        }

        public async Task UpdateUserAsync(UserUpdateDto dto, Guid userId)
        {
            var response = await _httpClient.PatchAsJsonAsync(
                $"api/user/{userId}",
                dto);
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Response: {content}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<UserInfoDto>> GetAllUsersAsync()
        {
            var response = await _httpClient.GetAsync("api/user/get-users");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<UserInfoDto>>();
        }
    }
}
