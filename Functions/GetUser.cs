using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using CloudIceTask2.Services;

namespace CloudIceTask2.Functions
{
    public class GetUser
    {
        private readonly UserTableService _userTableService;

        public GetUser(UserTableService userTableService)
        {
            _userTableService = userTableService;
        }

        [Function("GetUser")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(
                AuthorizationLevel.Anonymous,
                "get",
                Route = "users/{id}")]
            HttpRequestData req,
            string id)
        {
            var user = await _userTableService.GetUserAsync(id);

            if (user == null)
            {
                var notFound = req.CreateResponse(
                    HttpStatusCode.NotFound);

                await notFound.WriteStringAsync(
                    "User not found.");

                return notFound;
            }

            var response = req.CreateResponse(
                HttpStatusCode.OK);

            await response.WriteAsJsonAsync(user);

            return response;
        }
    }
}