using System;
using System.Collections.Generic;

namespace DetectiveCaseMaker
{
    // manages all the cases: create, view, search, delete
    class CaseManager
    {
        private List<Case> cases = new List<Case>();
        private int nextCaseId = 1;
        private FileHandler fileHandler;

        public CaseManager(FileHandler fileHandler)
        {
            this.fileHandler = fileHandler;
            cases = fileHandler.LoadCases();

            // to make sure new IDs and don't repeat old ones
            for (int i = 0; i < cases.Count; i++)
            {
                if (cases[i].Id >= nextCaseId)
                {
                    nextCaseId = cases[i].Id + 1;
                }
            }

            // if there are no saved cases yet, add the example case
            if (cases.Count == 0)
            {
                AddExampleCase();
            }
        }

        // how many cases are saved
        public int Count()
        {
            return cases.Count;
        }

        // find a case by its ID
        public Case FindCase(int id)
        {
            for (int i = 0; i < cases.Count; i++)
            {
                if (cases[i].Id == id)
                {
                    return cases[i];
                }
            }

            return null;
        }

        // ADD A CASE (gives it a new ID and saves it to the file)
        public void AddCase(Case c)
        {
            c.Id = nextCaseId;
            nextCaseId++;
            cases.Add(c);
            fileHandler.SaveCases(cases);
        }

        // CREATE A NEW CASE (the user types the title, story, suspects, and clues)
        public void CreateCase()
        {
            Case c = new Case();

            Console.WriteLine();
            Display.SubHeader("GUMAWA NG BAGONG KASO");
            c.Title = InputHelper.ReadText("Pamagat ng kaso: ");
            c.Story = InputHelper.ReadText("Kwento (ano ang nangyari?): ");

            // suspects
            Console.WriteLine();
            Console.WriteLine("Magdagdag ng mga suspek (hindi bababa sa 2, hanggang 8). Pindutin ang Enter sa walang laman na linya kapag tapos na.");
            while (c.Suspects.Count < 8)
            {
                Console.Write("Suspek " + (c.Suspects.Count + 1) + ": ");
                string s = InputHelper.Clean(Console.ReadLine());

                if (s == "")
                {
                    if (c.Suspects.Count >= 2)
                    {
                        break;
                    }
                    Display.Error("Kailangan ng hindi bababa sa 2 suspek.");
                }
                else
                {
                    c.Suspects.Add(s);
                }
            }

            // who is the culprit?
            string[] suspectOptions = new string[c.Suspects.Count];
            for (int i = 0; i < c.Suspects.Count; i++)
            {
                suspectOptions[i] = (i + 1) + ". " + c.Suspects[i];
            }

            Display.Menu("MGA SUSPEK", suspectOptions);

            int culprit = 0;
            while (culprit < 1 || culprit > c.Suspects.Count)
            {
                Display.Prompt("Sino ang salarin? Ilagay ang numero: ");
                int.TryParse(Console.ReadLine(), out culprit);
            }
            c.Culprit = culprit;

            // locations and clues
            Console.WriteLine();
            Console.WriteLine("Magdagdag ng mga lugar na iimbestigahan (hindi bababa sa 3, hanggang 8). May isang pahiwatig ang bawat lugar.");
            Console.WriteLine("Pindutin ang Enter sa walang laman na pangalan ng lugar kapag tapos na.");
            while (c.Locations.Count < 8)
            {
                Console.Write("Lugar " + (c.Locations.Count + 1) + ": ");
                string place = InputHelper.Clean(Console.ReadLine());

                if (place == "")
                {
                    if (c.Locations.Count >= 3)
                    {
                        break;
                    }
                    Display.Error("Kailangan ng hindi bababa sa 3 lugar.");
                }
                else
                {
                    string clue = InputHelper.ReadText("Pahiwatig na makikita roon: ");
                    c.Locations.Add(place);
                    c.Clues.Add(clue);
                }
            }

            AddCase(c);

            Console.WriteLine();
            Display.Success("Na-save ang kaso! ID ng Kaso: " + c.Id);
        }

        // VIEW ALL CASES
        public void ViewCases()
        {
            if (cases.Count == 0)
            {
                Display.Warning("Wala pang kaso. Gumawa ng isa!");
                return;
            }

            List<string> caseLines = new List<string>();
            for (int i = 0; i < cases.Count; i++)
            {
                caseLines.Add("[" + cases[i].Id + "] " + cases[i].Title);
                caseLines.Add("      Mga Suspek: " + cases[i].Suspects.Count + "  |  Mga Lugar: " + cases[i].Locations.Count);
            }

            Display.Box("MGA KASO", caseLines.ToArray(), ConsoleColor.Cyan);
        }

        // SEARCH CASE (by ID or keyword in the title or story)
        public void SearchCase()
        {
            Display.Prompt("Ilagay ang ID ng kaso o salitang hahanapin: ");
            string keyword = Console.ReadLine().ToLower();

            bool found = false;

            for (int i = 0; i < cases.Count; i++)
            {
                if (cases[i].Id.ToString() == keyword || cases[i].Title.ToLower().Contains(keyword) || cases[i].Story.ToLower().Contains(keyword))
                {
                    Display.Box("KASO [" + cases[i].Id + "]: " + cases[i].Title, new string[] { cases[i].Story }, ConsoleColor.Cyan);
                    found = true;
                }
            }

            if (!found)
            {
                Display.Warning("Walang nahanap na kaso.");
            }
        }

        // DELETE CASE
        public void DeleteCase()
        {
            if (cases.Count == 0)
            {
                Display.Warning("Walang kasong mabubura.");
                return;
            }

            Display.Prompt("Ilagay ang ID ng kasong buburahin: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Display.Error("Maling ID.");
                return;
            }

            bool found = false;

            for (int i = 0; i < cases.Count; i++)
            {
                if (cases[i].Id == id)
                {
                    cases.RemoveAt(i);
                    found = true;
                    Display.Success("Nabura na ang kaso.");
                    break;
                }
            }

            if (found)
            {
                fileHandler.SaveCases(cases);
            }
            else
            {
                Display.Error("Hindi nahanap ang kaso.");
            }
        }

        // the example case, so the game has something to play on the first run
        private void AddExampleCase()
        {
            Case c = new Case();
            c.Title = "[Halimbawa] Ang Nawawalang Lechon";
            c.Story = "Fiesta na bukas sa Barangay San Roque, pero nawala ang lechon! Hanapin kung sino ang kumuha.";

            c.Suspects.Add("Aling Nena (tindera)");
            c.Suspects.Add("Kapitan Ben");
            c.Suspects.Add("Tita Baby (caterer)");
            c.Suspects.Add("Jun-Jun (kapitbahay)");
            c.Suspects.Add("Mang Kiko (tricycle driver)");
            c.Culprit = 5;

            c.Locations.Add("Plaza (likod ng entablado)");
            c.Clues.Add("May bakas ng gulong ng tricycle at tumulong mantika sa lupa sa likod ng entablado.");

            c.Locations.Add("Tindahan ni Aling Nena");
            c.Clues.Add("Bumili si Mang Kiko ng dahon ng saging at tali nang alas-singko ng umaga. Nasa tindahan si Aling Nena buong gabi, may CCTV.");

            c.Locations.Add("Barangay Hall");
            c.Clues.Add("Ayon sa logbook, nasa pulong sa bayan si Kapitan Ben buong gabi.");

            c.Locations.Add("Kusina ni Tita Baby");
            c.Clues.Add("Nagluto si Tita Baby ng pansit buong gabi at may tatlong saksi.");

            c.Locations.Add("Bahay ni Jun-Jun");
            c.Clues.Add("Natutulog si Jun-Jun dahil nilalagnat siya, sabi ng nanay niya.");

            c.Locations.Add("Tricycle Terminal");
            c.Clues.Add("May amoy lechon ang tricycle ni Mang Kiko at may balat ng lechon sa upuan.");

            AddCase(c);
        }
    }
}
