using System;

namespace DetectiveCaseMaker
{
    class Program
    {
        static FileHandler fileHandler;
        static CaseManager caseManager;
        static RecordManager recordManager;
        static RandomCaseGenerator generator;
        static UserManager userManager;

        static User currentUser;

        static void Main(string[] args)
        {
            Display.Setup();

            fileHandler = new FileHandler();
            caseManager = new CaseManager(fileHandler);
            recordManager = new RecordManager(fileHandler);
            generator = new RandomCaseGenerator();
            userManager = new UserManager(fileHandler);

            bool running = true;

            while (running)
            {
                Console.Clear();
                bool needPause = true;
                Display.Banner();
                Display.Menu("PANGUNAHING MENU", new string[] { "1. Mag-login", "2. Magparehistro", "3. Lumabas" });
                Display.Prompt("Piliin ang numero: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    currentUser = userManager.Login();

                    if (currentUser != null)
                    {
                        InputHelper.Pause(); // let the user read the welcome message

                        CheckSavedGame();    // ask if the user wants to continue an unfinished game

                        // the admin and the player will see different menus
                        if (currentUser.IsAdmin())
                        {
                            AdminMenu();
                        }
                        else
                        {
                            PlayerMenu();
                        }

                        currentUser = null; // logged out
                        needPause = false;
                    }
                    else
                    {
                        Display.Error("Hindi nakapag-login.");
                    }
                }
                else if (choice == "2")
                {
                    userManager.Register();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Paalam, Detektib!");
                    running = false;
                }
                else
                {
                    Display.Error("Maling pagpili. Subukan ulit.");
                }

                // wait so the user can read the message 
                if (needPause)
                {
                    InputHelper.Pause();
                }
            }
        }

        // ADMIN MENU
        static void AdminMenu()
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.Clear();
                Display.StatusBar("Naka-login:  " + currentUser.Username + "   |   Role: Admin");
                Display.Menu("MENU NG ADMIN", new string[] { "1. Maglaro ng Kaso", "2. Gumawa ng Bagong Kaso", "3. Gumawa ng Random na Kaso", "4. Tingnan ang Lahat ng Kaso", "5. Maghanap ng Kaso", "6. Burahin ang Kaso", "7. Tingnan ang Kasaysayan ng Lahat ng Manlalaro", "8. Tingnan ang Lahat ng User", "9. Burahin ang User", "10. Palitan ang Aking Password", "11. Mag-logout" });
                Display.Prompt("Piliin ang numero: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    PlayCase();
                }
                else if (choice == "2")
                {
                    caseManager.CreateCase();
                }
                else if (choice == "3")
                {
                    GenerateRandomCase();
                }
                else if (choice == "4")
                {
                    caseManager.ViewCases();
                }
                else if (choice == "5")
                {
                    caseManager.SearchCase();
                }
                else if (choice == "6")
                {
                    caseManager.DeleteCase();
                }
                else if (choice == "7")
                {
                    recordManager.ViewHistory(currentUser);
                }
                else if (choice == "8")
                {
                    userManager.ViewUsers();
                }
                else if (choice == "9")
                {
                    userManager.DeleteUser();
                }
                else if (choice == "10")
                {
                    userManager.ChangePassword(currentUser);
                }
                else if (choice == "11")
                {
                    Display.Success("Naka-logout ka na.");
                    loggedIn = false;
                }
                else
                {
                    Display.Error("Maling pagpili. Subukan ulit.");
                }

                InputHelper.Pause();
            }
        }

        // PLAYER MENU
        static void PlayerMenu()
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.Clear();
                Display.StatusBar("Naka-login:  " + currentUser.Username + "   |   Role: Manlalaro");
                Display.Menu("MENU NG MANLALARO", new string[] { "1. Maglaro ng Kaso", "2. Maglaro ng Random na Kaso", "3. Tingnan ang Lahat ng Kaso", "4. Maghanap ng Kaso", "5. Aking Kasaysayan at Progreso", "6. Palitan ang Aking Password", "7. Mag-logout" });
                Display.Prompt("Piliin ang numero: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    PlayCase();
                }
                else if (choice == "2")
                {
                    GenerateRandomCase();
                }
                else if (choice == "3")
                {
                    caseManager.ViewCases();
                }
                else if (choice == "4")
                {
                    caseManager.SearchCase();
                }
                else if (choice == "5")
                {
                    recordManager.ViewHistory(currentUser);
                }
                else if (choice == "6")
                {
                    userManager.ChangePassword(currentUser);
                }
                else if (choice == "7")
                {
                    Display.Success("Naka-logout ka na.");
                    loggedIn = false;
                }
                else
                {
                    Display.Error("Maling pagpili. Subukan ulit.");
                }

                InputHelper.Pause();
            }
        }

        // if the user left a game unfinished, ask if they want to continue it
        static void CheckSavedGame()
        {
            SavedGame saved = fileHandler.FindSavedGame(currentUser.Username);

            if (saved == null)
            {
                return;
            }

            bool asking = true;

            while (asking)
            {
                Console.Clear();
                Display.Box("MAY HINDI PA TAPOS NA LARO", new string[] {
                    "Kaso: " + saved.GameCase.Title,
                    "Mga pahiwatig na nahanap: " + saved.ClueIds.Count + " sa " + saved.GameCase.Locations.Count,
                    "Gusto mo bang ipagpatuloy ang larong ito?" }, ConsoleColor.Yellow);
                Display.Menu("ANO ANG GUSTO MO?", new string[] {
                    "1. Oo, ipagpatuloy ang laro",
                    "2. Hindi, burahin ang naka-save na laro",
                    "3. Mamaya na" });
                Display.Prompt("Piliin ang numero: ");
                string answer = Console.ReadLine();

                if (answer == "1")
                {
                    GameSession session = new GameSession(saved.GameCase, currentUser, recordManager, fileHandler, saved);
                    session.Start();
                    InputHelper.Pause();
                    asking = false;
                }
                else if (answer == "2")
                {
                    fileHandler.DeleteSavedGame(currentUser.Username);
                    Display.Success("Nabura na ang naka-save na laro.");
                    InputHelper.Pause();
                    asking = false;
                }
                else if (answer == "3")
                {
                    asking = false;
                }
                else
                {
                    Display.Error("Maling pagpili. Subukan ulit.");
                    InputHelper.Pause();
                }
            }
        }

        // PLAY A CASE (the player picks a case by its ID) the game start here
        static void PlayCase()
        {
            if (caseManager.Count() == 0)
            {
                Display.Warning("Wala pang kasong malalaro.");
                return;
            }

            caseManager.ViewCases();
            Display.Prompt("Ilagay ang ID ng kasong lalaruin: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Display.Error("Maling ID.");
                return;
            }

            Case current = caseManager.FindCase(id);

            if (current == null)
            {
                Display.Error("Hindi nahanap ang kaso.");
                return;
            }

            StartGame(current);
        }

        // starts the game for the logged-in user
        static void StartGame(Case current)
        {
            GameSession session = new GameSession(current, currentUser, recordManager, fileHandler, null);
            session.Start();
        }

        // GENERATE A RANDOM CASE
        static void GenerateRandomCase()
        {
            Display.Loading("Gumagawa ng random na kaso");
            Case c = generator.Generate();

            Console.WriteLine();

            if (currentUser.IsAdmin())
            {
                caseManager.AddCase(c);
                Display.Success("Nakagawa ng random na kaso at na-save ito! ID ng Kaso: " + c.Id);
            }
            else
            {
                Display.Success("Nakagawa ng random na kaso para sa iyo! (Hindi ito nase-save.)");
            }

            string[] suspectLines = new string[c.Suspects.Count];
            for (int i = 0; i < c.Suspects.Count; i++)
            {
                suspectLines[i] = (i + 1) + ". " + c.Suspects[i];
            }

            Display.Box(c.Title, new string[] { c.Story }, ConsoleColor.Magenta);
            Display.Box("MGA SUSPEK", suspectLines, ConsoleColor.Cyan);

            Console.WriteLine();
            Display.Prompt("Laruin ang kasong ito ngayon? (O/H): ");
            string answer = Console.ReadLine().ToUpper();

            if (answer == "O")
            {
                StartGame(c);
            }
        }
    }
}
