
using Shared.DTOs.EmployeeDTOs;

namespace UI.API.Clients
{
    public class RegisterClient
    {
        private readonly HttpClient _httpClient;

        public RegisterClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<HttpResponseMessage> RegisterAsync(UserRegistrationDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/User/register", dto);

            Console.WriteLine($"CALLED URL: {response.RequestMessage?.RequestUri}");
            Console.WriteLine($"STATUS: {response.StatusCode}");

            return response;
        }

        public async Task<List<UserInfoDto>> GetAllUsersAsync ()
        {
            return await _httpClient.GetFromJsonAsync<List<UserInfoDto>>("api/User/get-users")
                ?? new List<UserInfoDto>();
        }

    }
}
