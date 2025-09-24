using System;

namespace SRP.GoodExample
{
    public class UserManager
    {
        private readonly Logger _logger;

        public UserManager(Logger logger)
        {
            _logger = logger;
        }

        public void CreateUser(string username)
        {
            Console.WriteLine($"User '{username}' created.");
            _logger.LogToFile($"User '{username}' created at {DateTime.Now}");
        }
    }

    public class Logger
    {
        public void LogToFile(string message)
        {
            // Imagine this writes to a file
            Console.WriteLine($"[FileLog]: {message}");
        }
    }

    class Program
    {
        static void Main()
        {
            var userManager = new UserManager(new Logger());
            userManager.CreateUser("alice");
        }
    }
}
