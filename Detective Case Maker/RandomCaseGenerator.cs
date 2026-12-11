using System;
using System.Collections.Generic;

namespace DetectiveCaseMaker
{
    // picks a random story from the story bank and shuffles it,
    // so the suspects and places are in a different order every time
    class RandomCaseGenerator
    {
        private Random rand = new Random();
        private StoryBank storyBank = new StoryBank();
        private int lastIndex = -1; // the last story used, so the same story doesn't come twice in a row

        // picks a random item from the list and removes it, so it can't be picked twice
        private string PickRandom(List<string> pool)
        {
            int index = rand.Next(pool.Count);
            string item = pool[index];
            pool.RemoveAt(index);
            return item;
        }

        // GENERATE A RANDOM CASE
        public Case Generate()
        {
            // pick a random story (not the same as the last one)
            int index = rand.Next(storyBank.Count());
            while (index == lastIndex && storyBank.Count() > 1)
            {
                index = rand.Next(storyBank.Count());
            }
            lastIndex = index;

            Case original = storyBank.GetStory(index);

            // make a copy so the story in the bank is never changed
            Case c = new Case();
            c.Title = original.Title;
            c.Story = original.Story;

            // shuffle the suspects, then find where the culprit moved to
            string culpritName = original.Suspects[original.Culprit - 1];
            List<string> suspectPool = new List<string>(original.Suspects);

            while (suspectPool.Count > 0)
            {
                c.Suspects.Add(PickRandom(suspectPool));
            }

            c.Culprit = c.Suspects.IndexOf(culpritName) + 1;

            // shuffle the places (each place keeps its own clue)
            List<int> order = new List<int>();
            for (int i = 0; i < original.Locations.Count; i++)
            {
                order.Add(i);
            }

            while (order.Count > 0)
            {
                int pick = rand.Next(order.Count);
                int place = order[pick];
                order.RemoveAt(pick);

                c.Locations.Add(original.Locations[place]);
                c.Clues.Add(original.Clues[place]);
            }

            return c;
        }
    }
}
