namespace GoStopWeb.Models;

public class GameState
{
    public List<Card> Deck { get; set; } = new();
    public List<Card> ComputerHand { get; set; } = new();
    public List<Card> PlayerHand { get; set; } = new();
    public List<Card> FieldCards { get; set; } = new();
    public List<Card> PlayerCaptured { get; set; } = new();
    public List<Card> ComputerCaptured { get; set; } = new();

    public Card? LastPlayedCard { get; set; }
    public List<Card> LastMatchedCards { get; set; } = new();

    public string CurrentTurn { get; set; } = "Player";
}