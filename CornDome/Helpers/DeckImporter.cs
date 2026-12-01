using CornDome.Models.Cards;

namespace CornDome.Helpers
{
    public class DeckImportResult
    {
        public string DeckString { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new();
    }

    public static class DeckImporter
    {

        public static DeckImportResult Import(string input, IEnumerable<Card> cards)
        {
            var result = new DeckImportResult();

            var cardList = cards.ToList();

            string hero = string.Empty;
            var landscapes = new List<string>();
            var deckCards = new List<string>();

            string section = string.Empty;

            foreach (var rawLine in input.Split('\n'))
            {
                string line = rawLine.Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (line.Equals("Hero", StringComparison.OrdinalIgnoreCase) ||
                    line.Equals("Landscapes", StringComparison.OrdinalIgnoreCase) ||
                    line.Equals("Creatures", StringComparison.OrdinalIgnoreCase) ||
                    line.Equals("Spells", StringComparison.OrdinalIgnoreCase) ||
                    line.Equals("Buildings", StringComparison.OrdinalIgnoreCase) ||
                    line.Equals("Teamworks", StringComparison.OrdinalIgnoreCase))
                {
                    section = line.ToLowerInvariant();
                    continue;
                }

                if (section == "hero")
                {
                    var card = cardList.FirstOrDefault(x =>
                        x.Name.Equals(line, StringComparison.OrdinalIgnoreCase));

                    if (card == null)
                        result.Errors.Add($"Hero not found: {line}");
                    else
                        hero = card.Id.ToString();

                    continue;
                }

                var parts = line.Split(" - ", 2);

                if (parts.Length != 2 || !int.TryParse(parts[0], out int quantity))
                {
                    result.Errors.Add($"Invalid line: {line}");
                    continue;
                }

                if (quantity <= 0)
                {
                    result.Errors.Add($"Invalid quantity: {line}");
                    continue;
                }

                string name = parts[1].Trim();

                // All sections now use the same card lookup.
                var matchingCard = cardList.FirstOrDefault(x =>
                    x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (matchingCard == null)
                {
                    result.Errors.Add($"Card not found: {name}");
                    continue;
                }

                if (section == "landscapes")
                {
                    landscapes.Add($"{matchingCard.Id}:{quantity}");
                }
                else
                {
                    deckCards.Add($"{matchingCard.Id}:{quantity}");
                }
            }

            result.DeckString = $"{hero};{string.Join(",", landscapes)};{string.Join(",", deckCards)}";

            return result;
        }

    }
}
