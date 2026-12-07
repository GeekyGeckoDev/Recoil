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

        public async Task<HttpResponseMessage> UpdateUserRoleAsync(UserRoleUpdateDto dto)
        {
            var response = await _httpClient.PatchAsJsonAsync(
                $"api/user/{dto.UserId}/role",
                dto);

            var content = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Error: {content}");

            return response;
        }
        public async Task<UserInfoDto> GetCurrentUserAsync()
        {
            var response = await _httpClient.GetAsync("api/user/me");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserInfoDto>();
        }

        public async Task<UserInfoDto> GetUserInfoByIdAsync (Guid userId)
        {
            var response = await _httpClient.GetAsync($"api/user/users/{userId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserInfoDto>();
        }


        public async Task<HttpResponseMessage> UpdateUserAsync(UserUpdateDto dto)
        {
            var response = await _httpClient.PatchAsJsonAsync(
                $"api/user/{dto.Id}",
                dto);
            return response;
        }

        public async Task<List<UserInfoDto>> GetAllUsersAsync()
        {
            var response = await _httpClient.GetAsync("api/user/get-users");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<UserInfoDto>>();
        }
    }
}
