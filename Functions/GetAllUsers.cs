using CloudIceTask2.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CloudIceTask2.Functions
{
    public class GetAllUsers
    {
        private readonly UserTableService _userTableService;

        public GetAllUsers(UserTableService userTableService)
        {
            _userTableService = userTableService;
        }

        [Function("GetAllUsers")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "users")]
        HttpRequestData req)
        {
            var users = await _userTableService.GetAllUsersAsync();

            var response = req.CreateResponse(
                HttpStatusCode.OK);

            await response.WriteAsJsonAsync(users);
            return response;
        }
    }
}
