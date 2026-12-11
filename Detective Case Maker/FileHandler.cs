using System;
using System.Collections.Generic;
using System.IO;

namespace DetectiveCaseMaker
{
    // saves and loads the cases and the records using .txt files
    class FileHandler
    {
        private string dataFolder = "Data";
        private string caseFile;
        private string recordFile;
        private string userFile;
        private string saveFile;

        public FileHandler()
        {
            // make the Data folder if it doesn't exist yet
            Directory.CreateDirectory(dataFolder);
            caseFile = Path.Combine(dataFolder, "cases.txt");
            recordFile = Path.Combine(dataFolder, "records.txt");
            userFile = Path.Combine(dataFolder, "users.txt");
            saveFile = Path.Combine(dataFolder, "saves.txt");
        }

        // SAVE CASES TO FILE
        public void SaveCases(List<Case> cases)
        {
            StreamWriter writer = new StreamWriter(caseFile);

            for (int i = 0; i < cases.Count; i++)
            {
                Case c = cases[i];

                writer.WriteLine("CASE " + c.Id);
                writer.WriteLine("Title: " + c.Title);
                writer.WriteLine("Story: " + c.Story);
                writer.WriteLine("Culprit: " + c.Culprit);

                for (int j = 0; j < c.Suspects.Count; j++)
                {
                    writer.WriteLine("Suspect: " + c.Suspects[j]);
                }

                for (int j = 0; j < c.Locations.Count; j++)
                {
                    writer.WriteLine("Place: " + c.Locations[j]);
                    writer.WriteLine("Clue: " + c.Clues[j]);
                }

                writer.WriteLine("END");
                writer.WriteLine();
            }

            writer.Close();
        }

        // LOAD CASES FROM THE FILE
        public List<Case> LoadCases()
        {
            List<Case> loaded = new List<Case>();

            if (!File.Exists(caseFile))
            {
                return loaded;
            }

            StreamReader reader = new StreamReader(caseFile);
            string line;
            Case c = null;

            while ((line = reader.ReadLine()) != null)
            {
                if (line.StartsWith("CASE "))
                {
                    // The start of a new case
                    c = new Case();
                    int id;
                    int.TryParse(line.Substring(5), out id);
                    c.Id = id;
                }
                else if (c != null && line.StartsWith("Title: "))
                {
                    c.Title = line.Substring(7);
                }
                else if (c != null && line.StartsWith("Story: "))
                {
                    c.Story = line.Substring(7);
                }
                else if (c != null && line.StartsWith("Culprit: "))
                {
                    int culprit;
                    int.TryParse(line.Substring(9), out culprit);
                    c.Culprit = culprit;
                }
                else if (c != null && line.StartsWith("Suspect: "))
                {
                    c.Suspects.Add(line.Substring(9));
                }
                else if (c != null && line.StartsWith("Place: "))
                {
                    c.Locations.Add(line.Substring(7));
                }
                else if (c != null && line.StartsWith("Clue: "))
                {
                    c.Clues.Add(line.Substring(6));
                }
                else if (c != null && line == "END")
                {
                    // only add the case if it is complete
                    if (c.Suspects.Count > 0 && c.Locations.Count > 0 && c.Locations.Count == c.Clues.Count)
                    {
                        loaded.Add(c);
                    }

                    c = null;
                }
            }

            reader.Close();
            return loaded;
        }

        // UNFINISHED GAMES

        // SAVE ALL THE UNFINISHED GAMES TO THE FILE
        private void SaveSavedGames(List<SavedGame> games)
        {
            StreamWriter writer = new StreamWriter(saveFile);

            for (int i = 0; i < games.Count; i++)
            {
                SavedGame g = games[i];
                Case c = g.GameCase;

                writer.WriteLine("SAVE");
                writer.WriteLine("Username: " + g.Username);
                writer.WriteLine("Title: " + c.Title);
                writer.WriteLine("Story: " + c.Story);
                writer.WriteLine("Culprit: " + c.Culprit);

                for (int j = 0; j < c.Suspects.Count; j++)
                {
                    writer.WriteLine("Suspect: " + c.Suspects[j]);
                }

                for (int j = 0; j < c.Locations.Count; j++)
                {
                    writer.WriteLine("Place: " + c.Locations[j]);
                    writer.WriteLine("Clue: " + c.Clues[j]);
                }

                for (int j = 0; j < g.ClueIds.Count; j++)
                {
                    writer.WriteLine("Found: " + g.ClueIds[j] + "|" + g.ClueLocations[j] + "|" + g.ClueNotes[j]);
                }

                writer.WriteLine("NextClueId: " + g.NextClueId);
                writer.WriteLine("WrongTries: " + g.WrongTries);
                writer.WriteLine("END");
                writer.WriteLine();
            }

            writer.Close();
        }

        // LOAD ALL THE UNFINISHED GAMES FROM THE FILE
        private List<SavedGame> LoadSavedGames()
        {
            List<SavedGame> loaded = new List<SavedGame>();

            if (!File.Exists(saveFile))
            {
                return loaded;
            }

            StreamReader reader = new StreamReader(saveFile);
            string line;
            SavedGame g = null;

            while ((line = reader.ReadLine()) != null)
            {
                if (line == "SAVE")
                {
                    g = new SavedGame();
                }
                else if (g != null && line.StartsWith("Username: "))
                {
                    g.Username = line.Substring(10);
                }
                else if (g != null && line.StartsWith("Title: "))
                {
                    g.GameCase.Title = line.Substring(7);
                }
                else if (g != null && line.StartsWith("Story: "))
                {
                    g.GameCase.Story = line.Substring(7);
                }
                else if (g != null && line.StartsWith("Culprit: "))
                {
                    int culprit;
                    int.TryParse(line.Substring(9), out culprit);
                    g.GameCase.Culprit = culprit;
                }
                else if (g != null && line.StartsWith("Suspect: "))
                {
                    g.GameCase.Suspects.Add(line.Substring(9));
                }
                else if (g != null && line.StartsWith("Place: "))
                {
                    g.GameCase.Locations.Add(line.Substring(7));
                }
                else if (g != null && line.StartsWith("Clue: "))
                {
                    g.GameCase.Clues.Add(line.Substring(6));
                }
                else if (g != null && line.StartsWith("Found: "))
                {
                    // the clue found: id | place | note
                    string[] parts = line.Substring(7).Split(new char[] { '|' }, 3);

                    if (parts.Length == 3)
                    {
                        int clueId;
                        int.TryParse(parts[0], out clueId);
                        g.ClueIds.Add(clueId);
                        g.ClueLocations.Add(parts[1]);
                        g.ClueNotes.Add(parts[2]);
                    }
                }
                else if (g != null && line.StartsWith("NextClueId: "))
                {
                    int nextId;
                    int.TryParse(line.Substring(12), out nextId);
                    g.NextClueId = nextId;
                }
                else if (g != null && line.StartsWith("WrongTries: "))
                {
                    int tries;
                    int.TryParse(line.Substring(12), out tries);
                    g.WrongTries = tries;
                }
                else if (g != null && line == "END")
                {
                    // only keep the game if it is complete
                    Case c = g.GameCase;

                    if (g.Username != null && c.Suspects.Count > 0 && c.Locations.Count > 0 && c.Locations.Count == c.Clues.Count)
                    {
                        loaded.Add(g);
                    }

                    g = null;
                }
            }

            reader.Close();
            return loaded;
        }

        // finds the unfinished game of a user
        public SavedGame FindSavedGame(string username)
        {
            List<SavedGame> games = LoadSavedGames();

            for (int i = 0; i < games.Count; i++)
            {
                if (games[i].Username.ToLower() == username.ToLower())
                {
                    return games[i];
                }
            }

            return null;
        }

        // saves the unfinished game of a user (it will replace the old one)
        public void StoreSavedGame(SavedGame game)
        {
            List<SavedGame> games = LoadSavedGames();

            for (int i = games.Count - 1; i >= 0; i--)
            {
                if (games[i].Username.ToLower() == game.Username.ToLower())
                {
                    games.RemoveAt(i);
                }
            }

            games.Add(game);
            SaveSavedGames(games);
        }

        // deletes the unfinished game of a user
        public void DeleteSavedGame(string username)
        {
            List<SavedGame> games = LoadSavedGames();

            for (int i = games.Count - 1; i >= 0; i--)
            {
                if (games[i].Username.ToLower() == username.ToLower())
                {
                    games.RemoveAt(i);
                }
            }

            SaveSavedGames(games);
        }

        // SAVE USERS TO FILE (the password is saved as a hash, not plain text)
        public void SaveUsers(List<User> users)
        {
            StreamWriter writer = new StreamWriter(userFile);

            for (int i = 0; i < users.Count; i++)
            {
                writer.WriteLine("USER");
                writer.WriteLine("Username: " + users[i].Username);
                writer.WriteLine("Password: " + users[i].PasswordHash);
                writer.WriteLine("Role: " + users[i].GetRole());
                writer.WriteLine("END");
                writer.WriteLine();
            }

            writer.Close();
        }

        // LOAD USERS FROM THE FILE
        public List<User> LoadUsers()
        {
            List<User> loaded = new List<User>();

            if (!File.Exists(userFile))
            {
                return loaded;
            }

            StreamReader reader = new StreamReader(userFile);
            string line;
            string username = "";
            string password = "";
            string role = "";

            while ((line = reader.ReadLine()) != null)
            {
                if (line == "USER")
                {
                    username = "";
                    password = "";
                    role = "";
                }
                else if (line.StartsWith("Username: "))
                {
                    username = line.Substring(10);
                }
                else if (line.StartsWith("Password: "))
                {
                    password = line.Substring(10);
                }
                else if (line.StartsWith("Role: "))
                {
                    role = line.Substring(6);
                }
                else if (line == "END")
                {
                    if (username != "" && password != "")
                    {
                        // make an Admin or a Player depending on the role
                        User user;
                        if (role == "Admin")
                        {
                            user = new Admin();
                        }
                        else
                        {
                            user = new Player();
                        }

                        user.Username = username;
                        user.PasswordHash = password;
                        loaded.Add(user);
                    }
                }
            }

            reader.Close();
            return loaded;
        }

        // SAVE RECORDS TO FILE
        public void SaveRecords(List<CaseRecord> records)
        {
            StreamWriter writer = new StreamWriter(recordFile);

            for (int i = 0; i < records.Count; i++)
            {
                CaseRecord r = records[i];
                writer.WriteLine(r.DetectiveName + "|" + r.CaseTitle + "|" + r.Result + "|" + r.ClueCount + "|" + r.Date);
            }

            writer.Close();
        }

        // LOAD RECORDS FROM FILE
        public List<CaseRecord> LoadRecords()
        {
            List<CaseRecord> loaded = new List<CaseRecord>();

            if (!File.Exists(recordFile))
            {
                return loaded;
            }

            StreamReader reader = new StreamReader(recordFile);
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split('|');

                if (parts.Length == 5)
                {
                    CaseRecord r = new CaseRecord();
                    r.DetectiveName = parts[0];
                    r.CaseTitle = parts[1];
                    r.Result = parts[2];
                    int clueCount;
                    int.TryParse(parts[3], out clueCount);
                    r.ClueCount = clueCount;
                    r.Date = parts[4];
                    loaded.Add(r);
                }
            }

            reader.Close();
            return loaded;
        }
    }
}
