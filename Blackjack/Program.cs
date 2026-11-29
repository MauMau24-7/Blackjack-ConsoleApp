using Blackjack;

/*
||===========================================================||
||      ________            ______                           ||
||     |___  ___||  _____   ||    \\    _____    ,-,,        ||
||         | ||    ||  ||   ||     ||  ||  ||    '-''        ||
||         | ||    ||  ||   ||     ||  ||  ||    ,-,,        ||
||         |__|    |____|   |_____//   |____|    '-''        ||
||===========================================================||

    -----------------------------------------------------------------------------------------------
    - Game rules
    |
    |-> Add Double Down (double the bet, draw exactly one card, hand is done)
    |-> Allow splitting cards with the same point value (e.g. King + Jack) as option in Settings.cs
    -----------------------------------------------------------------------------------------------
    - Chips
    |
    |-> Show the chips the player currently has (per type) instead of the total value
    |-> Let the player choose which chips to bet (e.g. "3 Black, 2 Green")
    |-> Add a chip value legend for people who don't know the chip colors
    -----------------------------------------------------------------------------------------------
    - Settings
    |
    -----------------------------------------------------------------------------------------------
    - Display
    |
    -----------------------------------------------------------------------------------------------
    - Code cleanup
    |
    -----------------------------------------------------------------------------------------------
    - Testing
    |
    |-> Add Xunit tests for Hand
    |   |-> GetPoints()
    |   |-> GetResultAgainst()
    |   |-> IsBlackjack()
    |   |-> AddCard()
    |   |-> RemoveCard()
    |   |-> ClearCards()
    |   |-> CardCount()
    |   |-> GetCard()
    |   |-> ToText()
    |
    |-> Add Xunit tests for ChipStack
    |   |-> AmountToStack()   (total value always equals amount)
    |   |-> GetCount()
    |   |-> GetTotalValue()
    |   |-> Add()             (negative amount throws)
    |   |-> Remove()          (negative throws, too few chips throws)
    |   |-> HasEnoughChips()
    |   |-> RemoveUpTo()      (exact, with change, not enough chips, 0)
    |   |-> AddStack()
    |
    |-> Add Xunit tests for Payout
    |   |-> Calculate()
    |
    |-> Add Xunit tests for Player
    |   |-> Constructor       (start amount, one empty hand)
    |   |-> Bet()             (negative throws, too many chips throws, chips removed)
    |   |-> CollectPayout()   (chips after Win, Push, Loss)
    |
    |-> Add Xunit tests for CardDeck
    |   |-> CreateDeck()      (52 cards, 13 per suit, no duplicates, AmountOfDecks)
    |   |-> Draw()            (last card, deck shrinks, empty deck throws)
    |   |-> Shuffle()         (same count and contents)
    |
    |-> Test edge cases
    |   |-> 0 chips, amount 1, only large chips
    |   |-> Split with too few chips (extract CanSplit rule from Game first)
    -----------------------------------------------------------------------------------------------
    - Optional features
    |
    |-> Insurance and Surrender
    |-> Let the player choose the starting chips
    |-> Save and load the chip balance between sessions
    -----------------------------------------------------------------------------------------------
    - Project
    |
    |-> Commit the current state to Git
    |-> Write a short README (rules, how to run, features)
    -----------------------------------------------------------------------------------------------

*/


// Needed so the suit symbols (♣ ♠ ♥ ♦) display correctly in the console.
Console.OutputEncoding = System.Text.Encoding.UTF8;

Settings.AskStartupOptions();
Game game = new Game();
game.Run();

Console.Clear();
Console.WriteLine("Thank you for playing!\n\n");
