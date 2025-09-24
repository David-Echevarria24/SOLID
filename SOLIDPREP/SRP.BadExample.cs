using System;

namespace SRP.BadExample
{
    public class UserManager
    {
        public void CreateUser(string username)
        {
            Console.WriteLine($"User '{username}' created.");
            LogToFile($"User '{username}' created at {DateTime.Now}");
        }

        private void LogToFile(string message)
        {
            // Imagine this writes to a file
            Console.WriteLine($"[FileLog]: {message}");
        }
    }

    class Program
    {
        static void Main()
        {
            var userManager = new UserManager();
            userManager.CreateUser("alice");
        }
    }
}

