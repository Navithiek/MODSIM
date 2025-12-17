using System;

class CardDrawSimulator
{
    static void Main()
    {
        // Each tuple represents a card rarity and its draw probability (in percent)
        var probabilities = new (string Rarity, double Probability)[]
        {
            ("Legendary", 0.01),
            ("Ancient", 1.99),
            ("Rare", 30),
            ("Uncommon", 18),
            ("Common", 50)
        };

        // Ask the user which rarity should stop the simulation
        Console.Write("Enter the rarity to stop at (Legendary, Ancient, Rare, Uncommon, Common): ");
        string targetRarity = Console.ReadLine();

        // Random object used for all card draws
        Random rand = new Random();

        // Counts how many 10x draw batches were executed
        int batchCount = 0;

        // Controls when the loop should stop
        bool foundTarget = false;

        Console.WriteLine("\nStarting 10x draws...\n");

        // Keep drawing 10 cards at a time until the target rarity appears
        while (!foundTarget)
        {
            batchCount++;
            Console.WriteLine($"========== 10x Draw Batch #{batchCount} ==========");

            // Perform 10 individual draws in one batch
            for (int i = 1; i <= 10; i++)
            {
                // Draw a single card based on probabilities
                string drawnCard = DrawCard(probabilities, rand);

                // Display draw number and the drawn rarity
                Console.WriteLine($"Draw {i,2}: {drawnCard,-10}");

                // Check if the drawn card matches the target rarity
                if (drawnCard.Equals(targetRarity, StringComparison.OrdinalIgnoreCase))
                {
                    foundTarget = true;
                }
            }

            Console.WriteLine();
        }

        // Final summary once the target rarity is found
        Console.WriteLine("========================================");
        Console.WriteLine($"Target rarity \"{targetRarity}\" obtained.");
        Console.WriteLine($"Total 10x draws executed: {batchCount}");
    }

    // Determines which rarity is drawn using weighted probability
    static string DrawCard((string Rarity, double Probability)[] probabilities, Random rand)
    {
        // Random value between 0.0 and 100.0
        double roll = rand.NextDouble() * 100;

        double cumulative = 0;

        // Walk through each rarity until roll fits into its range
        foreach (var p in probabilities)
        {
            cumulative += p.Probability;
            if (roll < cumulative)
                return p.Rarity;
        }

        // Safety fallback (should not occur if probabilities sum to 100)
        return "Common";
    }
}
