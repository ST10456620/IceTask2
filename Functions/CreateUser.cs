using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using CloudIceTask2.Models;
using CloudIceTask2.Services;

namespace UserManagementFunctions.Functions
{
    public class CreateUser
    {
        private readonly UserTableService _userTableService;

        public CreateUser(UserTableService userTableService)
        {
            _userTableService = userTableService;
        }

        [Function("CreateUser")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "users")]
            HttpRequestData req)
        {
            try
            {
                var user = await JsonSerializer.DeserializeAsync<User>(
                    req.Body,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (user == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);

                    await badResponse.WriteStringAsync(
                        "Invalid JSON user data.");

                    return badResponse;
                }

                if (string.IsNullOrWhiteSpace(user.FirstName) ||
                    string.IsNullOrWhiteSpace(user.LastName) ||
                    string.IsNullOrWhiteSpace(user.Email))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);

                    await badResponse.WriteStringAsync(
                        "FirstName, LastName and Email are required.");

                    return badResponse;
                }

                user.PartitionKey = "Users";

                if (string.IsNullOrWhiteSpace(user.RowKey))
                {
                    user.RowKey = Guid.NewGuid().ToString();
                }

                await _userTableService.CreateUserAsync(user);

                var response = req.CreateResponse(HttpStatusCode.Created);

                await response.WriteAsJsonAsync(user);

                return response;
            }
            catch (Exception ex)
            {
                var response = req.CreateResponse(
                    HttpStatusCode.InternalServerError);

                await response.WriteStringAsync(
                    $"Error creating user: {ex.Message}");

                return response;
            }
        }
    }
}

