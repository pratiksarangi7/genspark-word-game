
using GameApplication.DAL;
using GameApplication.Engine;
using GameApplication.Models;
using GameApplication.Services;

namespace GameApplication
{
    internal class GameApplication
    {
        static void Main(string[] args)
        {
            AuthService authService = new();
            User? u = authService.Authenticate();
            if (u != null)
            {
                Game.PlayGame(u);
            }
            else
            {
                Console.WriteLine("Please authenticate again.");
            }

        }
    }
}