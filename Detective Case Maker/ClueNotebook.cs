using System;
using System.Collections.Generic;

namespace DetectiveCaseMaker
{
    // the detective's notebook: keeps the clues found in one game
    class ClueNotebook
    {
        private List<int> clueIds = new List<int>();
        private List<string> clueLocations = new List<string>();
        private List<string> clueNotes = new List<string>();
        private int nextClueId = 1;

        // copies the notebook into a saved game
        public void ExportTo(SavedGame game)
        {
            game.ClueIds = new List<int>(clueIds);
            game.ClueLocations = new List<string>(clueLocations);
            game.ClueNotes = new List<string>(clueNotes);
            game.NextClueId = nextClueId;
        }

        // fills the notebook with the clues of a saved game
        public void ImportFrom(SavedGame game)
        {
            clueIds = new List<int>(game.ClueIds);
            clueLocations = new List<string>(game.ClueLocations);
            clueNotes = new List<string>(game.ClueNotes);
            nextClueId = game.NextClueId;
        }

        // how many clues are in the notebook
        public int Count()
        {
            return clueIds.Count;
        }

        // checks if the clue from this place is already in the notebook
        public bool HasPlace(string place)
        {
            for (int i = 0; i < clueLocations.Count; i++)
            {
                if (clueLocations[i] == place)
                {
                    return true;
                }
            }

            return false;
        }

        // ADD A CLUE
        public void Add(string place, string clue)
        {
            clueIds.Add(nextClueId);
            clueLocations.Add(place);
            clueNotes.Add(clue);
            Display.Success("(Naidagdag sa notebook mo. ID ng Pahiwatig: " + nextClueId + ")");
            nextClueId++;
        }

        // VIEW ALL CLUES
        public void View()
        {
            if (clueIds.Count == 0)
            {
                Display.Warning("Walang laman ang notebook mo. Mag-imbestiga muna!");
                return;
            }

            Display.Header("NOTEBOOK NG MGA PAHIWATIG");

            for (int i = 0; i < clueIds.Count; i++)
            {
                Display.Box("Pahiwatig #" + clueIds[i] + " - " + clueLocations[i], new string[] { clueNotes[i] }, ConsoleColor.Yellow);
            }
        }

        // SEARCH CLUE (by ID or keyword)
        public void Search()
        {
            Display.Prompt("Ilagay ang ID ng pahiwatig o salitang hahanapin: ");
            string keyword = Console.ReadLine().ToLower();

            bool found = false;

            for (int i = 0; i < clueIds.Count; i++)
            {
                if (clueIds[i].ToString() == keyword || clueNotes[i].ToLower().Contains(keyword) || clueLocations[i].ToLower().Contains(keyword))
                {
                    Display.Box("Pahiwatig #" + clueIds[i] + " - " + clueLocations[i], new string[] { clueNotes[i] }, ConsoleColor.Yellow);
                    found = true;
                }
            }

            if (!found)
            {
                Display.Warning("Walang nahanap na pahiwatig.");
            }
        }

        // DELETE CLUE
        public void Delete()
        {
            if (clueIds.Count == 0)
            {
                Display.Warning("Walang pahiwatig na mabubura.");
                return;
            }

            Display.Prompt("Ilagay ang ID ng pahiwatig na buburahin: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Display.Error("Maling ID.");
                return;
            }

            bool found = false;

            for (int i = 0; i < clueIds.Count; i++)
            {
                if (clueIds[i] == id)
                {
                    clueIds.RemoveAt(i);
                    clueLocations.RemoveAt(i);
                    clueNotes.RemoveAt(i);
                    found = true;
                    Display.Success("Nabura na ang pahiwatig. Maaari mo ulit imbestigahan ang lugar na iyon.");
                    break;
                }
            }

            if (!found)
            {
                Display.Error("Hindi nahanap ang pahiwatig.");
            }
        }
    }
}
