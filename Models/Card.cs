namespace GoStopWeb.Models;

public class Card
{
    public int Id { get; set; }

    public int Month { get; set; }

    public string Name { get; set; } = string.Empty;

    public CardType Type { get; set; }

    public string ImageFileName { get; set; } = string.Empty;

    public bool IsGodori { get; set; }
public bool IsRainBright { get; set; }
public RibbonGroup RibbonGroup { get; set; } = RibbonGroup.None;
}