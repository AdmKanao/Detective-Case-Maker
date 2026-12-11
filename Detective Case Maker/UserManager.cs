using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DetectiveCaseMaker
{
    // manages the accounts: login, register, change password, view and delete users
    class UserManager
    {
        private List<User> users = new List<User>();
        private FileHandler fileHandler;

        // the first admin account (change the password after the first login)
        private string defaultAdminName = "admin";
        private string defaultAdminPassword = "admin123";

        public UserManager(FileHandler fileHandler)
        {
            this.fileHandler = fileHandler;
            users = fileHandler.LoadUsers();

            // if there are no accounts yet, create the admin account
            if (users.Count == 0)
            {
                CreateDefaultAdmin();
            }
        }

        private void CreateDefaultAdmin()
        {
            Admin admin = new Admin();
            admin.Username = defaultAdminName;
            admin.PasswordHash = HashPassword(defaultAdminPassword);
            users.Add(admin);
            fileHandler.SaveUsers(users);
        }

        // turns the password into a hash (SHA-256) so it is not saved as plain text
        private string HashPassword(string password)
        {
            SHA256 sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));

            StringBuilder result = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                result.Append(bytes[i].ToString("x2"));
            }

            return result.ToString();
        }

        // find a user by username (not case sensitive)
        private User FindUser(string username)
        {
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Username.ToLower() == username.ToLower())
                {
                    return users[i];
                }
            }

            return null;
        }

        // LOGIN (3 tries). Returns the user, or null if login failed
        public User Login()
        {
            Console.WriteLine();
            Display.SubHeader("MAG-LOGIN");

            for (int attempt = 1; attempt <= 3; attempt++)
            {
                Display.Prompt("Username: ");
                string username = InputHelper.Clean(Console.ReadLine());
                Display.Prompt("Password: ");
                string password = InputHelper.ReadPassword();

                User user = FindUser(username);

                if (user != null && user.PasswordHash == HashPassword(password))
                {
                    Console.WriteLine();
                    Display.Success("Maligayang pagdating, " + user.Username + "! (" + (user.IsAdmin() ? "Admin" : "Manlalaro") + ")");
                    return user;
                }

                Display.Error("Maling username o password. Natitirang pagkakataon: " + (3 - attempt));
            }

            return null;
        }

        // REGISTER a new player account
        public void Register()
        {
            Console.WriteLine();
            Display.SubHeader("MAGPAREHISTRO");
            string username = InputHelper.ReadText("Pumili ng username: ");

            if (username.Contains(" "))
            {
                Display.Error("Hindi pwedeng may espasyo ang username.");
                return;
            }

            if (FindUser(username) != null)
            {
                Display.Error("May gumagamit na ng username na iyan.");
                return;
            }

            Display.Prompt("Pumili ng password (hindi bababa sa 4 na karakter): ");
            string password = InputHelper.ReadPassword();

            if (password.Length < 4)
            {
                Display.Error("Masyadong maikli ang password.");
                return;
            }

            Display.Prompt("Ulitin ang password: ");
            string confirm = InputHelper.ReadPassword();

            if (password != confirm)
            {
                Display.Error("Hindi magkapareho ang mga password.");
                return;
            }

            Player player = new Player();
            player.Username = username;
            player.PasswordHash = HashPassword(password);
            users.Add(player);
            fileHandler.SaveUsers(users);

            Display.Success("Nagawa na ang account! Maaari ka nang mag-login.");
        }

        // CHANGE THE PASSWORD of the logged-in user
        public void ChangePassword(User user)
        {
            Display.Prompt("Ilagay ang kasalukuyang password: ");
            string oldPassword = InputHelper.ReadPassword();

            if (user.PasswordHash != HashPassword(oldPassword))
            {
                Display.Error("Maling password.");
                return;
            }

            Display.Prompt("Ilagay ang bagong password (hindi bababa sa 4 na karakter): ");
            string newPassword = InputHelper.ReadPassword();

            if (newPassword.Length < 4)
            {
                Display.Error("Masyadong maikli ang password.");
                return;
            }

            Display.Prompt("Ulitin ang bagong password: ");
            string confirm = InputHelper.ReadPassword();

            if (newPassword != confirm)
            {
                Display.Error("Hindi magkapareho ang mga password.");
                return;
            }

            user.PasswordHash = HashPassword(newPassword);
            fileHandler.SaveUsers(users);
            Display.Success("Napalitan na ang password!");
        }

        // VIEW ALL USERS (admin only)
        public void ViewUsers()
        {
            string[] userOptions = new string[users.Count];
            for (int i = 0; i < users.Count; i++)
            {
                userOptions[i] = (i + 1) + ". " + users[i].Username + " (" + (users[i].IsAdmin() ? "Admin" : "Manlalaro") + ")";
            }

            Display.Menu("MGA USER", userOptions);
        }

        // DELETE A USER (admin only, the admin account can't be deleted)
        public void DeleteUser()
        {
            ViewUsers();
            Display.Prompt("Ilagay ang username na buburahin: ");
            string username = InputHelper.Clean(Console.ReadLine());

            User user = FindUser(username);

            if (user == null)
            {
                Display.Error("Hindi nahanap ang user.");
                return;
            }

            if (user.IsAdmin())
            {
                Display.Error("Hindi pwedeng burahin ang account ng admin.");
                return;
            }

            users.Remove(user);
            fileHandler.DeleteSavedGame(user.Username);
            fileHandler.SaveUsers(users);
            Display.Success("Nabura na ang user.");
        }
    }
}
