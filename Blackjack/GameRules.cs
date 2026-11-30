namespace Blackjack
{
    /// <summary>
    /// Fixed rules of Blackjack. These are not tunable settings.
    /// </summary>
    internal static class GameRules
    {
        /// <summary>
        /// Represents the minimum hand value at which the dealer must stand.
        /// </summary>
        public const int DealerStandsOn = 17;
        /// <summary>
        /// Represents the score needed for a Blackjack.
        /// </summary>
        public const int BlackjackScore = 21;
        /// <summary>
        /// The numerator of the blackjack payout ratio.
        /// </summary>
        public const int BlackjackPayoutNumerator = 3;
        /// <summary>
        /// The denominator of the blackjack payout ratio.
        /// </summary>
        public const int BlackjackPayoutDenominator = 2;
        /// <summary>
        /// Defines the payout multiplier for a normal win (stake returned plus winnings).
        /// </summary>
        public const int NormalPayout = 2;
        /// <summary>
        /// Defines the value assigned to a face card.
        /// </summary>
        public const int FaceCardPoints = 10;
        /// <summary>
        /// Defines the value of an ace when it is treated as high.
        /// </summary>
        public const int AcePointsHigh = 11;
        /// <summary>
        /// Defines the value of an ace when it is treated as low.
        /// </summary>
        public const int AcePointsLow = 1;
        /// <summary>
        /// The maximum score before a bust.
        /// </summary>
        public const int MaxScore = 21;
    }
}
