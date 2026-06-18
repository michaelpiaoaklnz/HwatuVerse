using GoStopWeb.Models;

namespace GoStopWeb.Services;

public static class ScoringService
{
    public static ScoreReceipt Calculate(List<Card> capturedCards)
    {
        var receipt = new ScoreReceipt
        {
            BrightCount = capturedCards.Count(c => c.Type == CardType.Bright),
            AnimalCount = capturedCards.Count(c => c.Type == CardType.Animal),
            RibbonCount = capturedCards.Count(c => c.Type == CardType.Ribbon),

            JunkCount = capturedCards.Sum(c =>
                c.Type == CardType.DoubleJunk ? 2 :
                c.Type == CardType.Junk ? 1 : 0),

            GodoriCount = capturedCards.Count(c => c.IsGodori),
            RedRibbonCount = capturedCards.Count(c => c.RibbonGroup == RibbonGroup.RedPoetry),
            BlueRibbonCount = capturedCards.Count(c => c.RibbonGroup == RibbonGroup.Blue),
            GrassRibbonCount = capturedCards.Count(c => c.RibbonGroup == RibbonGroup.Grass),

            HasRainBright = capturedCards.Any(c => c.IsRainBright)
        };

        receipt.BrightScore = receipt.BrightCount switch
        {
            >= 5 => 15,
            4 => 4,
            3 => receipt.HasRainBright ? 2 : 3,
            _ => 0
        };

        receipt.AnimalScore = receipt.AnimalCount >= 5
            ? receipt.AnimalCount - 4
            : 0;

        receipt.RibbonScore = receipt.RibbonCount >= 5
            ? receipt.RibbonCount - 4
            : 0;

        receipt.JunkScore = receipt.JunkCount >= 10
            ? receipt.JunkCount - 9
            : 0;

        receipt.GodoriScore = receipt.GodoriCount == 3 ? 5 : 0;
        receipt.RedRibbonScore = receipt.RedRibbonCount == 3 ? 3 : 0;
        receipt.BlueRibbonScore = receipt.BlueRibbonCount == 3 ? 3 : 0;
        receipt.GrassRibbonScore = receipt.GrassRibbonCount == 3 ? 3 : 0;

        return receipt;
    }
}