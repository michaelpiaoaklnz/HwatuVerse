using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GoStopWeb.Models;
using GoStopWeb.Extensions;
using GoStopWeb.Services;

namespace GoStopWeb.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private GameState CreateNewGame()
    {
        var cardsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cards");

        var imageFiles = Directory.GetFiles(cardsPath, "*.svg")
            .Select(Path.GetFileName)
            .Where(file => file != null)
            .Cast<string>()
            .OrderBy(file => file)
            .ToList();

        var deck = DeckFactory.CreateDeck(imageFiles)
            .OrderBy(_ => Guid.NewGuid())
            .ToList();

        var game = new GameState
        {
            ComputerHand = deck.Take(10).ToList(),
            PlayerHand = deck.Skip(10).Take(10).ToList(),
            FieldCards = deck.Skip(20).Take(8).ToList(),
            Deck = deck.Skip(28).ToList()
        };

        return game;
    }

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult NewGame()
    {
        var game = CreateNewGame();
        HttpContext.Session.SetObject("GameState", game);

        return RedirectToAction("Game");
    }

    public IActionResult Game()
    {
        var game = HttpContext.Session.GetObject<GameState>("GameState");

        if (game == null)
        {
            game = CreateNewGame();
            HttpContext.Session.SetObject("GameState", game);
        }

        ViewBag.ComputerHand = game.ComputerHand;
        ViewBag.PlayerHand = game.PlayerHand;
        ViewBag.FieldCards = game.FieldCards;
        ViewBag.PlayerCaptured = game.PlayerCaptured;
        ViewBag.LastPlayedCard = game.LastPlayedCard;
        ViewBag.DeckCount = game.Deck.Count;
        ViewBag.LastMatchedCards = game.LastMatchedCards;

        ViewBag.ComputerCaptured = game.ComputerCaptured;
        ViewBag.CurrentTurn = game.CurrentTurn;

        ViewBag.PlayerScore = ScoringService.Calculate(game.PlayerCaptured);
        ViewBag.ComputerScore = ScoringService.Calculate(game.ComputerCaptured);


        return View();
    }

    public IActionResult PlayCard(int cardId)
    {
        var game = HttpContext.Session.GetObject<GameState>("GameState");

        if (game == null)
        {
            return RedirectToAction("Game");
        }

        game.LastMatchedCards.Clear();

        var selectedCard = game.PlayerHand.FirstOrDefault(c => c.Id == cardId);

        if (selectedCard == null)
        {
            return RedirectToAction("Game");
        }

        game.PlayerHand.Remove(selectedCard);

        var matchedCard = game.FieldCards.FirstOrDefault(c => c.Month == selectedCard.Month);

        if (matchedCard != null)
        {
            game.FieldCards.Remove(matchedCard);

            game.LastMatchedCards.Add(matchedCard);
            game.LastMatchedCards.Add(selectedCard);

            game.PlayerCaptured.Add(matchedCard);
            game.PlayerCaptured.Add(selectedCard);

            TempData["Message"] = $"Matched month {selectedCard.Month}!";
        }
        else
        {
            game.FieldCards.Add(selectedCard);

            TempData["Message"] = "No match. Card placed on field.";
        }

        DrawFromDeck(game, game.PlayerCaptured);

        game.CurrentTurn = "Computer";

        HttpContext.Session.SetObject("GameState", game);

        return RedirectToAction("Game");
    }

private void DrawFromDeck(GameState game, List<Card> capturedCards)
{
    if (!game.Deck.Any())
    {
        return;
    }

    var drawnCard = game.Deck.First();
    game.Deck.Remove(drawnCard);

    var matchedCard = game.FieldCards
        .FirstOrDefault(c => c.Month == drawnCard.Month);

    if (matchedCard != null)
    {
        game.FieldCards.Remove(matchedCard);

        capturedCards.Add(matchedCard);
        capturedCards.Add(drawnCard);

        TempData["Message"] = $"Draw matched month {drawnCard.Month}!";
    }
    else
    {
        game.FieldCards.Add(drawnCard);
    }
}

    public IActionResult ComputerPlay()
    {
        var game = HttpContext.Session.GetObject<GameState>("GameState");

        if (game == null)
        {
            return RedirectToAction("Game");
        }

        if (game.CurrentTurn != "Computer")
        {
            return RedirectToAction("Game");
        }

        var selectedCard = game.ComputerHand.FirstOrDefault(card => game.FieldCards.Any(field => field.Month == card.Month))
    ?? game.ComputerHand.FirstOrDefault();

        if (selectedCard == null)
        {
            return RedirectToAction("Game");
        }

        game.ComputerHand.Remove(selectedCard);

        var matchedCard = game.FieldCards.FirstOrDefault(c => c.Month == selectedCard.Month);

        if (matchedCard != null)
        {
            game.FieldCards.Remove(matchedCard);

            game.ComputerCaptured.Add(matchedCard);
            game.ComputerCaptured.Add(selectedCard);

            TempData["Message"] = $"Computer matched month {selectedCard.Month}!";
        }
        else
        {
            game.FieldCards.Add(selectedCard);

            TempData["Message"] = "Computer placed a card on field.";
        }

        DrawFromDeck(game, game.ComputerCaptured);

        game.CurrentTurn = "Player";

        HttpContext.Session.SetObject("GameState", game);

        return RedirectToAction("Game");
    }
}
