using GameApplication.DAL;
using GameApplication.Models;

namespace GameApplication.Services
{
    public class AuthService
    {
        public User? Authenticate()
        {
            string userName;
            string password;
            string passwordHash;
            User u;
            UserRepository userRepository = new();

            Console.WriteLine("Enter 1 to login, 2 to register: ");
            string inp = Console.ReadLine() ?? "";
            inp.Trim();
            switch (inp)
            {
                // login:
                case "1":
                    Console.Write("Enter Username: ");
                    userName = Console.ReadLine()!.Trim();
                    Console.Write("Enter password: ");
                    password = Console.ReadLine()!;
                    passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
                    u = new(userName, passwordHash);
                    User dbUser = userRepository.GetUser(userName)!;

                    if (dbUser != null)
                    {
                        bool verified = BCrypt.Net.BCrypt.Verify(password, dbUser.PasswordHash);
                        Console.WriteLine("here ", verified);
                        if (verified)
                        {
                            u.Id = dbUser.Id;
                            return u;
                        }
                        else
                        {
                            Console.WriteLine("Invalid credentials. please try again!");
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("User doesn't exist. Please check credentials.");
                        break;
                    }
                case "2":
                    Console.Write("Enter Username: ");
                    userName = Console.ReadLine()!.Trim();
                    Console.Write("Enter password: ");
                    password = Console.ReadLine()!;
                    passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
                    u = new(userName, passwordHash);
                    var createdUser = userRepository.CreateUser(u);
                    if (createdUser != null) return createdUser;
                    break;
                default:
                    throw new Exception("Invalid input. Please try again!");
            }
            return null;

        }
    }
}