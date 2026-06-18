namespace GoStopWeb.Models;

public class ScoreReceipt
{
    public int BrightCount { get; set; }
    public int AnimalCount { get; set; }
    public int RibbonCount { get; set; }
    public int JunkCount { get; set; }

    public int BrightScore { get; set; }
    public int AnimalScore { get; set; }
    public int RibbonScore { get; set; }
    public int JunkScore { get; set; }

public int TotalScore =>
    BrightScore +
    AnimalScore +
    RibbonScore +
    JunkScore +
    GodoriScore +
    RedRibbonScore +
    BlueRibbonScore +
    GrassRibbonScore;

    public int GodoriCount { get; set; }
    public int RedRibbonCount { get; set; }
    public int BlueRibbonCount { get; set; }
    public int GrassRibbonCount { get; set; }

    public int GodoriScore { get; set; }
    public int RedRibbonScore { get; set; }
    public int BlueRibbonScore { get; set; }
    public int GrassRibbonScore { get; set; }

    public bool HasRainBright { get; set; }
}