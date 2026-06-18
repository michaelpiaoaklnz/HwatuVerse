namespace GoStopWeb.Models;

public static class DeckFactory
{
    public static List<Card> CreateDeck(List<string> imageFiles)
    {
        return imageFiles
            .OrderBy(file => ParseMonth(file))
            .ThenBy(file => file)
            .Select((file, index) =>
            {
                var month = ParseMonth(file);

                return new Card
                {
                    Id = index + 1,
                    Month = month,
                    Name = $"Month {month} - {GetCardType(file)}",
                    Type = GetCardType(file),
                    ImageFileName = file,
                    IsGodori = IsGodori(file),
                    IsRainBright = IsRainBright(file),
                    RibbonGroup = GetRibbonGroup(file)
                };
            })
            .ToList();
    }

    private static bool IsGodori(string fileName)
    {
        var month = ParseMonth(fileName);
        var type = GetCardType(fileName);

        return type == CardType.Animal &&
               (month == 2 || month == 4 || month == 8);
    }

    private static bool IsRainBright(string fileName)
    {
        var month = ParseMonth(fileName);
        var type = GetCardType(fileName);

        return type == CardType.Bright && month == 11;
    }

    private static RibbonGroup GetRibbonGroup(string fileName)
    {
        var month = ParseMonth(fileName);
        var type = GetCardType(fileName);

        if (type != CardType.Ribbon)
        {
            return RibbonGroup.None;
        }

        if (month == 1 || month == 2 || month == 3)
        {
            return RibbonGroup.RedPoetry;
        }

        if (month == 6 || month == 9 || month == 10)
        {
            return RibbonGroup.Blue;
        }

        if (month == 4 || month == 5 || month == 7)
        {
            return RibbonGroup.Grass;
        }

        return RibbonGroup.None;
    }

    private static int ParseMonth(string fileName)
    {
        var name = fileName.ToLower();

        if (name.Contains("january")) return 1;
        if (name.Contains("february")) return 2;
        if (name.Contains("march")) return 3;
        if (name.Contains("april")) return 4;
        if (name.Contains("may")) return 5;
        if (name.Contains("june")) return 6;
        if (name.Contains("july")) return 7;
        if (name.Contains("august")) return 8;
        if (name.Contains("september")) return 9;
        if (name.Contains("october")) return 10;
        if (name.Contains("november")) return 11;
        if (name.Contains("december")) return 12;

        return 0;
    }

    private static CardType GetCardType(string fileName)
    {
        var name = fileName.ToLower();
        var month = ParseMonth(fileName);

        // November Rain Bright
        if (name.Contains("november_kasu_3"))
        {
            return CardType.Bright;
        }

        if (name.Contains("hikari"))
        {
            return CardType.Bright;
        }

        // May / September animal cards count as double junk
        if (name.Contains("may_tane") || name.Contains("september_tane"))
        {
            return CardType.DoubleJunk;
        }

        if (name.Contains("tane"))
        {
            return CardType.Animal;
        }

        // December ribbon is NOT counted as ribbon
        if (month == 12 && name.Contains("tanzaku"))
        {
            return CardType.Junk;
        }

        if (name.Contains("tanzaku"))
        {
            return CardType.Ribbon;
        }

        return CardType.Junk;
    }
}