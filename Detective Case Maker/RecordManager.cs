using System;
using System.Collections.Generic;

namespace DetectiveCaseMaker
{
    // keeps the history of played cases and shows each user's progress
    class RecordManager
    {
        private List<CaseRecord> records;
        private FileHandler fileHandler;

        public RecordManager(FileHandler fileHandler)
        {
            this.fileHandler = fileHandler;
            records = fileHandler.LoadRecords();
        }

        // ADD A RECORD
        public void AddRecord(User user, string caseTitle, string result, int clueCount)
        {
            CaseRecord r = new CaseRecord();
            r.DetectiveName = user.Username;
            r.CaseTitle = caseTitle;
            r.Result = result;
            r.ClueCount = clueCount;
            r.Date = DateTime.Now.ToString("yyyy-MM-dd");

            records.Add(r);
            fileHandler.SaveRecords(records);
        }

        // gives a rank based on how many cases the user solved
        private string GetRank(int solved)
        {
            if (solved >= 10)
            {
                return "Master Detective";
            }
            else if (solved >= 6)
            {
                return "Senior Detective";
            }
            else if (solved >= 3)
            {
                return "Detective";
            }

            return "Baguhang Detective";
        }

        // VIEW HISTORY AND PROGRESS
        // (the admin sees everyone's history, a player sees only their own)
        public void ViewHistory(User user)
        {
            // collect the records to show
            List<CaseRecord> mine = new List<CaseRecord>();

            for (int i = 0; i < records.Count; i++)
            {
                if (user.IsAdmin() || records[i].DetectiveName.ToLower() == user.Username.ToLower())
                {
                    mine.Add(records[i]);
                }
            }

            Console.WriteLine();

            if (user.IsAdmin())
            {
                Display.Header("KASAYSAYAN NG LAHAT NG MANLALARO");
            }
            else
            {
                Display.Header("AKING KASAYSAYAN AT PROGRESO");
            }

            if (mine.Count == 0)
            {
                Display.Warning("Wala pang nalaro. Maglaro ng kaso para magsimula ang kasaysayan!");
                return;
            }

            // count the progress
            int solved = 0;
            int failed = 0;
            int totalClues = 0;
            List<string> solvedTitles = new List<string>();

            for (int i = 0; i < mine.Count; i++)
            {
                if (mine[i].Result == "Nalutas" || mine[i].Result == "Solved")
                {
                    solved++;

                    if (!solvedTitles.Contains(mine[i].CaseTitle))
                    {
                        solvedTitles.Add(mine[i].CaseTitle);
                    }
                }
                else
                {
                    failed++;
                }

                totalClues = totalClues + mine[i].ClueCount;
            }

            int successRate = solved * 100 / mine.Count;
            int averageClues = totalClues / mine.Count;

            List<string> stats = new List<string>();
            stats.Add("Bilang ng nalaro: " + mine.Count);
            stats.Add("Nalutas: " + solved + " | Hindi Nalutas: " + failed);
            stats.Add("Tagumpay: " + successRate + "%");
            stats.Add("Bilang ng iba't ibang kasong nalutas: " + solvedTitles.Count);
            stats.Add("Karaniwang bilang ng pahiwatig kada laro: " + averageClues);

            if (!user.IsAdmin())
            {
                stats.Add("Ranggo: " + GetRank(solved));
            }

            Display.Box("PROGRESO", stats.ToArray(), ConsoleColor.Green);

            // show the games, newest first
            Console.WriteLine();
            Display.SubHeader("KASAYSAYAN NG MGA LARO (pinakabago muna)");

            for (int i = mine.Count - 1; i >= 0; i--)
            {
                CaseRecord r = mine[i];

                // green for solved games, red for the others
                ConsoleColor color = ConsoleColor.Red;
                if (r.Result == "Nalutas" || r.Result == "Solved")
                {
                    color = ConsoleColor.Green;
                }

                if (user.IsAdmin())
                {
                    Display.Block(r.Date + " | " + r.DetectiveName + " | " + r.CaseTitle + " | " + r.Result + " | Pahiwatig: " + r.ClueCount, color);
                }
                else
                {
                    Display.Block(r.Date + " | " + r.CaseTitle + " | " + r.Result + " | Pahiwatig: " + r.ClueCount, color);
                }
            }
        }
    }
}
