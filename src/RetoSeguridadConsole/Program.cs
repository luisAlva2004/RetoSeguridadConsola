using System;
using System.Threading.Tasks;
using MongoDB.Driver;
using System.Collections.Generic;
using BCrypt.Net;

namespace RetoSeguridadConsole
{
    class Program
    {
		static string mongoConn = Environment.GetEnvironmentVariable("MONGO_CONN");
        static string dbName = "retodb";

        static async Task Main(string[] args)
        {
            Console.WriteLine("Iniciando app...");

            var client = new MongoClient(mongoConn);
            var db = client.GetDatabase(dbName);
            var users = db.GetCollection<RetoSeguridadConsole.Models.User>("users");

            Console.Write("Usuario: ");
            var u = Console.ReadLine();
            Console.Write("Password: ");
            var p = Console.ReadLine();

			var hashedPassword = BCrypt.Net.BCrypt.HashPassword(p);
			var user = new RetoSeguridadConsole.Models.User 
            {
				Username = u,
				Password = hashedPassword,
				Roles = new System.Collections.Generic.List<string> { "user" }
			};
            await users.InsertOneAsync(user);

            Console.WriteLine("Usuario creado.");

            RetoSeguridadConsole.ApiStarter.Start(new MongoClient(mongoConn));
            Console.WriteLine("Presiona ENTER para terminar.");
            Console.ReadLine();
        }
    }
}
