using System;
using System.IO;

namespace ER_management
{
    public class user_verify
    {
        private static readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "users.txt");

        public static bool VerifyUser(string username, string password, out string targetForm)
        {
            targetForm = "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(',');
                if (parts.Length < 3) continue;

                string fileUser = parts[0].Trim();
                string filePass = parts[1].Trim();
                string fileForm = parts[2].Trim().ToLower();

                if (fileUser == username.Trim() && filePass == password.Trim())
                {
                    targetForm = fileForm;
                    return true;
                }
            }
            return false;
        }
    }
}