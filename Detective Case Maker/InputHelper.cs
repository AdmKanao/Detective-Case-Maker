using System;
using System.Collections.Generic;
using System.Text;

namespace DetectiveCaseMaker
{
    // small helper for reading text typed by the user
    static class InputHelper
    {
        // removes extra spaces, and replaces | because it separates the fields in records.txt
        public static string Clean(string text)
        {
            if (text == null)
            {
                return "";
            }

            text = text.Replace("|", "-");
            return text.Trim();
        }

        // keeps asking until the user types something (not empty)
        public static string ReadText(string message)
        {
            string text = "";

            while (text == "")
            {
                Console.Write(message);
                text = Clean(Console.ReadLine());

                if (text == "")
                {
                    Display.Error("Hindi pwedeng walang laman.");
                }
            }

            return text;
        }

        // waits for a key press so the user can read the messages before the screen is cleared
        public static void Pause()
        {
            Console.WriteLine();
            Display.Hint("Pindutin ang kahit anong key para magpatuloy...");
            Console.ReadKey(true);
        }

        // reads a password and shows * instead of the letters
        public static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key = Console.ReadKey(true);

            while (key.Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password = password + key.KeyChar;
                    Console.Write("*");
                }

                key = Console.ReadKey(true);
            }

            Console.WriteLine();
            return password;
        }
    }

    // makes the console look neat: everything is in the middle of the screen,
    static class Display
    {
        private const int BoxWidth = 64;    // width of the boxes
        private const int BlockWidth = 76;  // width of the text blocks (like the game history)

        // call this once when the program starts
        public static void Setup()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Detective Case Maker";
        }

        //small helpers

        // how wide the console window is
        private static int ScreenWidth()
        {
            try
            {
                int width = Console.WindowWidth;

                if (width < 40)
                {
                    return 80;
                }

                return width;
            }
            catch
            {
                return 100;
            }
        }

        // the spaces to put in front of something so it is in the middle of the screen
        private static string Margin(int width)
        {
            int space = (ScreenWidth() - width) / 2;

            if (space < 0)
            {
                space = 0;
            }

            return new string(' ', space);
        }

        private static string Repeat(string text, int times)
        {
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < times; i++)
            {
                result.Append(text);
            }

            return result.ToString();
        }

        // puts spaces in front of the text to place it in the middle of a given width
        private static string CenterIn(string text, int width)
        {
            int space = width - text.Length;

            if (space <= 0)
            {
                return text;
            }

            return new string(' ', space / 2) + text;
        }

        // writes a text in the middle of the screen
        private static void CenterText(string text)
        {
            Console.WriteLine(Margin(text.Length) + text);
        }

        // cuts a long text into lines that fit inside a box
        private static List<string> Wrap(string text, int width)
        {
            List<string> lines = new List<string>();
            int lead = text.Length - text.TrimStart().Length;
            string indent = new string(' ', lead);
            string[] words = text.Trim().Split(' ');
            string line = indent;
            bool empty = true;
            // true until the first word is added to the line

            for (int i = 0; i < words.Length; i++)
            {
                if (!empty && line.Length + 1 + words[i].Length > width)
                {
                    lines.Add(line);
                    line = indent + words[i];
                }
                else
                {
                    if (!empty)
                    {
                        line = line + " ";
                    }
                    line = line + words[i];
                    empty = false;
                }
            }

            lines.Add(line);
            return lines;
        }

        //box pieces

        // the top of a box with the title inside the border
        private static void TitleBorder(string title, int width)
        {
            int maxTitle = width - 8;
            if (title.Length > maxTitle)
            {
                title = title.Substring(0, maxTitle - 3) + "...";
            }

            int inner = width - 2;
            string text = " " + title + " ";
            int left = (inner - text.Length) / 2;
            int right = inner - text.Length - left;

            Console.WriteLine(Margin(width) + "+" + Repeat("-", left) + text + Repeat("-", right) + "+");
        }

        // a plain border line
        private static void PlainBorder(int width, string fill)
        {
            Console.WriteLine(Margin(width) + "+" + Repeat(fill, width - 2) + "+");
        }

        // one line inside a box: | text |
        private static void Row(string text, int width)
        {
            Console.WriteLine(Margin(width) + "| " + text.PadRight(width - 4) + " |");
        }

        // one menu option: | 1. text |
        private static void MenuRow(string option, int width)
        {
            string number = "";
            string text = option;
            int dot = option.IndexOf(". ");

            if (dot > 0 && dot <= 2)
            {
                number = option.Substring(0, dot + 1);
                text = option.Substring(dot + 2);
            }

            string line = number.PadLeft(3) + " " + text;
            Console.WriteLine(Margin(width) + "| " + line.PadRight(width - 4) + " |");
        }

        //titles, menus, and boxes

        // the title shown on the first screen
        public static void Banner()
        {
            int width = 66;

            Console.WriteLine();
            PlainBorder(width, "=");
            Row(CenterIn("DETECTIVE CASE MAKER", width - 4), width);
            PlainBorder(width, "=");

            Console.WriteLine();
            CenterText(Repeat("\u2500", 10) + "  Gumawa \u2022 Maglaro \u2022 Lutasin  " + Repeat("\u2500", 10));
        }

        // Naka-login: admin
        public static void StatusBar(string text)
        {
            Console.WriteLine();
            CenterText(Repeat("\u2500", 3) + "  " + text + "  " + Repeat("\u2500", 3));
        }

        // a menu
        public static void Menu(string title, string[] options)
        {
            int width = Math.Max(44, title.Length + 12);

            for (int i = 0; i < options.Length; i++)
            {
                if (options[i].Length + 8 > width)
                {
                    width = options[i].Length + 8;
                }
            }

            Console.WriteLine();
            TitleBorder(title, width);

            for (int i = 0; i < options.Length; i++)
            {
                MenuRow(options[i], width);
            }

            PlainBorder(width, "-");
        }

        public static void Box(string title, string[] lines, ConsoleColor color)
        {
            Console.WriteLine();
            TitleBorder(title, BoxWidth);

            for (int i = 0; i < lines.Length; i++)
            {
                List<string> wrapped = Wrap(lines[i], BoxWidth - 4);

                for (int j = 0; j < wrapped.Count; j++)
                {
                    Row(wrapped[j], BoxWidth);
                }
            }

            PlainBorder(BoxWidth, "-");
        }

        public static void Box(string title, string[] lines, ConsoleColor color, bool typed)
        {
            Box(title, lines, color);
        }

        public static void Header(string title)
        {
            int width = Math.Max(40, title.Length + 10);

            Console.WriteLine();
            PlainBorder(width, "=");
            Row(CenterIn(title, width - 4), width);
            PlainBorder(width, "=");
        }

        public static void SubHeader(string title)
        {
            Console.WriteLine();
            CenterText(Repeat("\u2500", 3) + "  " + title + "  " + Repeat("\u2500", 3));
        }

        public static void Block(string text, ConsoleColor color)
        {
            Console.WriteLine(Margin(BlockWidth) + text);
        }

        //messages

        public static void Success(string message)
        {
            CenterText("\u00BB " + message);
        }

        public static void Error(string message)
        {
            CenterText("\u00BB " + message);
        }

        public static void Warning(string message)
        {
            CenterText("\u00BB " + message);
        }

        public static void Info(string message)
        {
            CenterText("\u00BB " + message);
        }

        // a message used for "Press any key..."
        public static void Hint(string message)
        {
            CenterText(message.Trim());
        }

        // the text shown before the user types something
        public static void Prompt(string text)
        {
            Console.Write(Margin(text.Length + 8) + text);
        }

        //loading, case intro, and results
        public static void Loading(string message)
        {
            Console.WriteLine();
            CenterText(message + "...");
        }

        public static void CaseIntro(string title, string story)
        {
            Console.Clear();
            Console.WriteLine(title);
            Console.WriteLine(story);
            Console.WriteLine();
            Console.WriteLine("Pindutin ang kahit anong key para simulan ang imbestigasyon...");
            Console.ReadKey(true);
        }

        // a banner for the result of the game
        private static void ResultBanner(string text)
        {
            Console.WriteLine();
            PlainBorder(BoxWidth, "=");
            Row(CenterIn(text, BoxWidth - 4), BoxWidth);
            PlainBorder(BoxWidth, "=");
        }

        // when the case is solved
        public static void Solved()
        {
            ResultBanner("TAMA!  NALUTAS ANG KASO!");
        }

        // when the suspect is wrong
        public static void Wrong()
        {
            ResultBanner("MALI!");
        }

        // when there are no tries left
        public static void NotSolved()
        {
            ResultBanner("TALO!  HINDI NALUTAS ANG KASO");
        }
    }
}
