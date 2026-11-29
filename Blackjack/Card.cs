using System.Security.Cryptography.X509Certificates;

namespace Blackjack
{
    /// <summary>
    /// Represents a single playing card and contains the static helper methods
    /// for working with decks and hands (shuffling, drawing, scoring).
    /// </summary>
    internal class Card
    {
        /// <summary>
        /// The card's suit.
        /// </summary>
        public Suit Suit { get; }

        /// <summary>
        /// The card's rank.
        /// </summary>
        public Rank Rank { get; }
        /// <summary>
        /// Gets the point value of the card.
        /// </summary>
        public int Points => Rank switch
        {
            >= Rank.Two and <= Rank.Ten => (int)Rank,
            Rank.Jack or Rank.Queen or Rank.King => Settings.FaceValue,
            Rank.Ace => Settings.AceValueHigh,
            _ => throw new ArgumentOutOfRangeException(nameof(Rank), Rank, "Cannot calculate points for an undefined rank."),
        };
        /// <summary>
        /// Gets a value indicating whether the card is an ace.
        /// </summary>
        public bool IsAce => Rank == Rank.Ace;

        /// <summary>
        /// Initializes a new card with the specified suit and rank.
        /// </summary>
        /// <param name="suit">The suit of the card.</param>
        /// <param name="rank">The rank of the card.</param>
        public Card(Suit suit, Rank rank)
        {
            if (!Enum.IsDefined(suit))
                throw new ArgumentOutOfRangeException(nameof(suit), suit, "Suit is not a defined member.");
            if (!Enum.IsDefined(rank))
                throw new ArgumentOutOfRangeException(nameof(rank), rank, "Rank is not a defined member.");

            Suit = suit;
            Rank = rank;
        }

        /// <summary>
        /// Converts the suit number into its display symbol.
        /// </summary>
        /// <returns>The suit symbol, or "Unknown" if the suit is out of range.</returns>
        public string GetSuitAsText()
        {
            switch (Suit)
            {
                case Suit.Clubs: return "♣";
                case Suit.Spades: return "♠";
                case Suit.Hearts: return "♥";
                case Suit.Diamonds: return "♦";
                default: return "Unknown";
            }
        }

        /// <summary>
        /// Converts the card value into its display text (e.g. 11 becomes "J").
        /// </summary>
        /// <returns>The value as text, or "Unknown" if the value is out of range.</returns>
        public string GetValueAsText()
        {
            switch (Rank)
            {
                case >= Rank.Two and <= Rank.Ten:
                    return ((int)Rank).ToString();
                case Rank.Jack:
                    return "J";
                case Rank.Queen:
                    return "Q";
                case Rank.King:
                    return "K";
                case Rank.Ace:
                    return "A";
                default:
                    return "Unknown";
            }
        }

        /// <summary>
        /// Returns the card as a printable string, e.g. "♥ A".
        /// </summary>
        /// <returns>The suit symbol followed by the value.</returns>
        public string ToText()
        {
            return $"{GetSuitAsText()} {GetValueAsText()}";
        }
    }
}
