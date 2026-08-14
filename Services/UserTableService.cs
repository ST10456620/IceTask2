using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Data.Tables;
using CloudIceTask2.Models;


namespace CloudIceTask2.Services
{
    public class UserTableService
    {
        private readonly TableClient _tableClient;

        public UserTableService()
        {
            string connectionString = Environment.GetEnvironmentVariable("UserStorageConnection")
                ?? throw new InvalidOperationException("UserStorageConnection is not configured.");

            _tableClient = new TableClient(connectionString, "Users");

            _tableClient.CreateIfNotExists();
        }

        public async Task CreateUserAsync(User user)
        {
            await _tableClient.AddEntityAsync(user);
        }

        public async Task<User?> GetUserAsync(string userId)
        {
            try
            {
                var response = await _tableClient.GetEntityAsync<User>(
                    "User",
                    userId);

                return response.Value;

            }
            catch
            {
                return null;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();

            await foreach (User user in _tableClient.QueryAsync<User>())
            {
                users.Add(user);
            }
            return users;
        }
    }
}
