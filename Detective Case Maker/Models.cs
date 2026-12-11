using System.Collections.Generic;

namespace DetectiveCaseMaker
{
    // one detective case (title, story, suspects, places to investigate, and clues)
    class Case
    {
        public int Id;
        public string Title;
        public string Story;
        public int Culprit; // number of the culprit in the suspects list (starts at 1)
        public List<string> Suspects = new List<string>();
        public List<string> Locations = new List<string>();
        public List<string> Clues = new List<string>();
    }

    // one record of a played case (who played, which case, and the result)
    class CaseRecord
    {
        public string DetectiveName;
        public string CaseTitle;
        public string Result;   // "Nalutas" o "Hindi Nalutas"
        public int ClueCount;
        public string Date;
    }

    // a person who can log in (abstract: it is either an Admin or a Player)
    abstract class User
    {
        public string Username;
        public string PasswordHash; // the password is never saved as plain text

        // each kind of user says what its role is
        public abstract string GetRole();

        public bool IsAdmin()
        {
            return GetRole() == "Admin";
        }
    }

    // the admin: can manage cases, records, and users
    class Admin : User
    {
        public override string GetRole()
        {
            return "Admin";
        }
    }

    // a regular player: can play cases and see their own history
    class Player : User
    {
        public override string GetRole()
        {
            return "Player";
        }
    }

    // an unfinished game that was saved, so the player can continue it later
    class SavedGame
    {
        public string Username;
        public Case GameCase = new Case();                    // the case that is being played
        public List<int> ClueIds = new List<int>();           // the clues in the notebook
        public List<string> ClueLocations = new List<string>();
        public List<string> ClueNotes = new List<string>();
        public int NextClueId = 1;
        public int WrongTries = 0;                            // how many wrong accusations so far
    }
}
