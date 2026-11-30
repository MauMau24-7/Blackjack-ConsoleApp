namespace Blackjack.Tests
{
    public class CardTests
    {
        [Fact]
        public void Points_Ace_ReturnsAceValueHigh()
        {
            Card card = new Card(Suit.Hearts, Rank.Ace);

            Assert.Equal(GameRules.AcePointsHigh, card.Points);
        }

        [Theory]
        [InlineData((int)Rank.Two, 2)]
        [InlineData((int)Rank.Seven, 7)]
        [InlineData((int)Rank.Ten, 10)]
        public void Points_NumberCard_ReturnsRankNumber(int rank, int expected)
        {
            Card card = new Card(Suit.Clubs, (Rank)rank);

            Assert.Equal(expected, card.Points);
        }

        [Theory]
        [InlineData((int)Rank.Jack)]
        [InlineData((int)Rank.Queen)]
        [InlineData((int)Rank.King)]
        public void Points_FaceCard_ReturnsFaceValue(int rank)
        {
            Card card = new Card(Suit.Clubs, (Rank)rank);

            Assert.Equal(GameRules.FaceCardPoints, card.Points);
        }

        [Fact]
        public void Constructor_UndefinedRank_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Card(Suit.Clubs, (Rank)99));
        }

        [Fact]
        public void Constructor_UndefinedSuit_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Card((Suit)99, Rank.Two));
        }

        [Theory]
        [InlineData((int)Rank.Ace, true)]
        [InlineData((int)Rank.King, false)]
        [InlineData((int)Rank.Two, false)]
        public void IsAce_ByRank_ReturnsExpected(int rank, bool expected)
        {
            Card card = new Card(Suit.Clubs, (Rank)rank);

            Assert.Equal(expected, card.IsAce);
        }

        [Theory]
        [InlineData((int)Rank.Ace, "A")]
        [InlineData((int)Rank.King, "K")]
        [InlineData((int)Rank.Queen, "Q")]
        [InlineData((int)Rank.Jack, "J")]
        [InlineData((int)Rank.Ten, "10")]
        [InlineData((int)Rank.Two, "2")]
        public void GetRankAsText_ByRank_ReturnsExpected(int rank, string expected)
        {
            Card card = new Card(Suit.Clubs, (Rank)rank);

            Assert.Equal(expected, card.GetRankAsText());
        }

        [Fact]
        public void Points_AllDefinedRanks_DoNotThrow()
        {
            foreach (Rank rank in Enum.GetValues<Rank>())
            {
                Card card = new Card(Suit.Hearts, rank);

                Assert.True(card.Points > 0);
            }
        }

        [Fact]
        public void GetRankAsText_AllDefinedRanks_DoNotThrow()
        {
            foreach (Rank rank in Enum.GetValues<Rank>())
            {
                Card card = new Card(Suit.Hearts, rank);

                Assert.False(string.IsNullOrEmpty(card.GetRankAsText()));
            }
        }

        [Fact]
        public void GetSuitAsText_AllDefinedSuits_DoNotThrow()
        {
            foreach (Suit suit in Enum.GetValues<Suit>())
            {
                Card card = new Card(suit, Rank.Ace);

                Assert.False(string.IsNullOrEmpty(card.GetSuitAsText()));
            }
        }

        [Theory]
        [InlineData((int)Suit.Clubs, "♣")]
        [InlineData((int)Suit.Spades, "♠")]
        [InlineData((int)Suit.Hearts, "♥")]
        [InlineData((int)Suit.Diamonds, "♦")]
        public void GetSuitAsText_BySuit_ReturnsExpected(int suit, string expected)
        {
            Card card = new Card((Suit)suit, Rank.Two);

            Assert.Equal(expected, card.GetSuitAsText());
        }

        [Theory]
        [InlineData((int)Suit.Clubs, (int)Rank.Ace, "♣ A")]
        [InlineData((int)Suit.Spades, (int)Rank.King, "♠ K")]
        [InlineData((int)Suit.Hearts, (int)Rank.Ten, "♥ 10")]
        [InlineData((int)Suit.Diamonds, (int)Rank.Two, "♦ 2")]
        public void ToText_ByCard_ReturnsExpected(int suit, int rank, string expected)
        {
            Card card = new Card((Suit)suit, (Rank)rank);

            Assert.Equal(expected, card.ToText());
        }
    }
}
