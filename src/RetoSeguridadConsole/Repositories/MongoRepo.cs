using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using RetoSeguridadConsole.Models;

namespace RetoSeguridadConsole.Repositories
{
    public class MongoRepo
    {
        private readonly IMongoCollection<User>  _users;

        public MongoRepo(IMongoDatabase database)
        {
            _users = database.GetCollection<User>("users");
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _users.Find(_ => true).ToListAsync();
        }

        public async Task AddUserAsync(User u)
        {
            await _users.InsertOneAsync(u);
        }

        public async Task<bool> UpdatePasswordAsync(string username, string newPassHash)
        {
			var filter = Builders<User>.Filter.Eq(x => x.Username, username);
			var update = Builders<User>.Update.Set(x => x.Password, newPassHash);
			var result = await _users.UpdateOneAsync(filter, update);
			return result.ModifiedCount > 0;
		}

        public async Task<User> GetUserByUsernameAsync(string username)
        {
			return await _users.Find(x => x.Username == username).FirstOrDefaultAsync();
		}
    }
}
