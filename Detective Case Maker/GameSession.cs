using System;

namespace DetectiveCaseMaker
{
    // one game: a detective playing one case
    class GameSession
    {
        private Case currentCase;
        private User player;
        private ClueNotebook notebook = new ClueNotebook();
        private RecordManager recordManager;
        private FileHandler fileHandler;
        private int wrongTries = 0;
        private bool resumed = false; // true when the player continues a saved game

        // resume = the saved game to continue or new game
        public GameSession(Case currentCase, User player, RecordManager recordManager, FileHandler fileHandler, SavedGame resume)
        {
            this.currentCase = currentCase;
            this.player = player;
            this.recordManager = recordManager;
            this.fileHandler = fileHandler;

            if (resume != null)
            {
                resumed = true;
                notebook.ImportFrom(resume);
                wrongTries = resume.WrongTries;
            }
        }

        // SAVE THE GAME (so the player can continue it later)
        private void SaveProgress()
        {
            SavedGame game = new SavedGame();
            game.Username = player.Username;
            game.GameCase = currentCase;
            notebook.ExportTo(game);
            game.WrongTries = wrongTries;

            fileHandler.StoreSavedGame(game);
        }

        // START THE GAME
        public void Start()
        {
            if (resumed)
            {
                Display.Loading("Ibinabalik ang naka-save na laro");
            }
            else
            {
                Display.CaseIntro(currentCase.Title, currentCase.Story);
                SaveProgress(); 
                // the game is saved from the start
            }

            bool playing = true;

            while (playing)
            {
                Console.Clear();
                Console.WriteLine(currentCase.Title);
                Console.WriteLine(currentCase.Story);
                Console.WriteLine();
                Display.Menu("MENU NG DETEKTIB", new string[] {
                    "1. Mag-imbestiga sa Isang Lugar",
                    "2. Tingnan ang Notebook ng mga Pahiwatig",
                    "3. Maghanap ng Pahiwatig",
                    "4. Akusahan ang Suspek",
                    "5. Magpahinga (i-save ang laro at lumabas)",
                    "6. Sumuko (burahin ang laro)" });
                Display.Prompt("Piliin ang numero: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Investigate();
                }
                else if (choice == "2")
                {
                    notebook.View();
                }
                else if (choice == "3")
                {
                    notebook.Search();
                }
                else if (choice == "4")
                {
                    // Accuse returns true if the case is finished (solved or failed)
                    if (Accuse())
                    {
                        playing = false;
                        fileHandler.DeleteSavedGame(player.Username); // the game is finished
                    }
                }
                else if (choice == "5")
                {
                    SaveProgress();
                    Display.Success("Na-save ang laro mo. Maaari mo itong ipagpatuloy sa susunod na pag-login.");
                    playing = false;
                }
                else if (choice == "6")
                {
                    fileHandler.DeleteSavedGame(player.Username);
                    Display.Warning("Sumuko ka na. Nabura ang laro mo.");
                    playing = false;
                }
                else
                {
                    Display.Error("Maling pagpili. Subukan ulit.");
                }

                // save after every action, so nothing is lost even if the window is closed
                if (playing)
                {
                    SaveProgress();
                }

                // wait so the user can read the result
                if (choice != "5" && choice != "6")
                {
                    InputHelper.Pause();
                }
            }
        }

        // INVESTIGATE A PLACE (adds a clue to the notebook)
        private void Investigate()
        {
            string[] placeOptions = new string[currentCase.Locations.Count];
            for (int i = 0; i < currentCase.Locations.Count; i++)
            {
                placeOptions[i] = (i + 1) + ". " + currentCase.Locations[i];
            }

            Display.Menu("SAAN KA MAG-IIMBESTIGA?", placeOptions);

            Display.Prompt("Ilagay ang numero: ");
            int pick;
            if (!int.TryParse(Console.ReadLine(), out pick) || pick < 1 || pick > currentCase.Locations.Count)
            {
                Display.Error("Maling lugar.");
                return;
            }

            int index = pick - 1;

            // check if this place is already in the notebook
            if (notebook.HasPlace(currentCase.Locations[index]))
            {
                Display.Warning("Naimbestigahan mo na ang lugar na ito. Nasa notebook mo na ang pahiwatig.");
                return;
            }

            Display.Loading("Nag-iimbestiga ka sa " + currentCase.Locations[index]);
            Console.WriteLine();
            Console.WriteLine("NAKITA MO: " + currentCase.Locations[index]);
            Console.WriteLine(currentCase.Clues[index]);
            Console.WriteLine();

            notebook.Add(currentCase.Locations[index], currentCase.Clues[index]);
        }

        // number of tries is 3
        private int MaxTries()
        {
            int maxTries = 3;

            if (currentCase.Suspects.Count - 1 < maxTries)
            {
                maxTries = currentCase.Suspects.Count - 1;
            }

            return maxTries;
        }

        // ACCUSE A SUSPECT (returns true if the case is finished: solved or out of tries)
        private bool Accuse()
        {
            if (notebook.Count() < 3)
            {
                Display.Error("Kulang pa ang ebidensya! Mag-ipon muna ng hindi bababa sa 3 pahiwatig.");
                return false;
            }

            string[] suspectOptions = new string[currentCase.Suspects.Count];
            for (int i = 0; i < currentCase.Suspects.Count; i++)
            {
                suspectOptions[i] = (i + 1) + ". " + currentCase.Suspects[i];
            }

            Display.Menu("SINO ANG SALARIN?", suspectOptions);

            Display.Prompt("Ilagay ang numero ng suspek: ");
            int pick;
            if (!int.TryParse(Console.ReadLine(), out pick) || pick < 1 || pick > currentCase.Suspects.Count)
            {
                Display.Error("Maling suspek.");
                return false;
            }

            int maxTries = MaxTries();

            if (pick == currentCase.Culprit)
            {
                Display.Solved();
                Display.Success("Ang salarin ay si " + currentCase.Suspects[pick - 1] + "!");
                Display.Success("Binabati kita, " + player.Username + "! Nalutas mo ang kaso!");
                recordManager.AddRecord(player, currentCase.Title, "Nalutas", notebook.Count());
                return true;
            }

            wrongTries++;
            Console.WriteLine();
            Display.Wrong();
            Display.Error("Hindi si " + currentCase.Suspects[pick - 1] + " ang salarin.");
            Console.WriteLine("Natitirang pagkakataon: " + (maxTries - wrongTries));

            if (wrongTries >= maxTries)
            {
                Display.NotSolved();
                Console.WriteLine("Naubos na ang pagkakataon mo. Ang salarin ay si " + currentCase.Suspects[currentCase.Culprit - 1] + ".");
                recordManager.AddRecord(player, currentCase.Title, "Hindi Nalutas", notebook.Count());
                return true;
            }

            return false;
        }
    }
}
