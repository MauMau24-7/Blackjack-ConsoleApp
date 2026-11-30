using System.Diagnostics;

namespace Blackjack
{
    /// <summary>
    /// Represents a single playing card.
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
        /// <exception cref="UnreachableException">Thrown when the rank is unknown.</exception>
        public int Points => Rank switch
        {
            >= Rank.Two and <= Rank.Ten => (int)Rank,
            Rank.Jack or Rank.Queen or Rank.King => GameRules.FaceCardPoints,
            Rank.Ace => GameRules.AcePointsHigh,
            _ => throw new UnreachableException("Cannot calculate points for an undefined rank."),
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
        /// Gets the suit as a text symbol.
        /// </summary>
        /// <returns>The text symbol corresponding to the suit.</returns>
        /// <exception cref="UnreachableException">Thrown when the suit value is unknown.</exception>
        public string GetSuitAsText()
        {
            switch (Suit)
            {
                case Suit.Clubs: return "♣";
                case Suit.Spades: return "♠";
                case Suit.Hearts: return "♥";
                case Suit.Diamonds: return "♦";
                default: throw new UnreachableException("Unknown Suit");
            }
        }

        /// <summary>
        /// Gets the Rank as a text character.
        /// </summary>
        /// <returns>The text character corresponding to the rank.</returns>
        /// <exception cref="UnreachableException">Thrown when the rank value is unknown.</exception>
        public string GetRankAsText()
        {
            switch (Rank)
            {
                case >= Rank.Two and <= Rank.Ten:
                    return ((int)Rank).ToString();
                case Rank.Jack: return "J";
                case Rank.Queen: return "Q";
                case Rank.King: return "K";
                case Rank.Ace: return "A";
                default: throw new UnreachableException("Unknown Rank");
            }
        }

        /// <summary>
        /// Returns the card as a printable string, e.g. "♥ A".
        /// </summary>
        /// <returns>The suit symbol followed by the rank.</returns>
        public string ToText()
        {
            return $"{GetSuitAsText()} {GetRankAsText()}";
        }
    }
}
