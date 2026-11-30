namespace Blackjack.Tests
{
    public class HandTests
    {
        [Fact]
        public void GetPoints_NoAces_ReturnsSum()
        {
            Hand hand = new Hand();
            hand.AddCard(new Card(Suit.Hearts, Rank.Five));
            hand.AddCard(new Card(Suit.Spades, Rank.Nine));

            Assert.Equal(14, hand.GetPoints());
        }

        [Fact]
        public void GetPoints_AceFitsUnder21_CountsAceAsEleven()
        {
            Hand hand = new Hand();
            hand.AddCard(new Card(Suit.Hearts, Rank.Ace));
            hand.AddCard(new Card(Suit.Spades, Rank.Five));

            Assert.Equal(16, hand.GetPoints());     // 11 + 5
        }

        [Fact]
        public void GetPoints_AceWouldBust_CountsAceAsOne()
        {
            Hand hand = new Hand();
            hand.AddCard(new Card(Suit.Hearts, Rank.Ace));
            hand.AddCard(new Card(Suit.Spades, Rank.Five));
            hand.AddCard(new Card(Suit.Clubs, Rank.King));

            Assert.Equal(16, hand.GetPoints());     // 1 + 5 + 10, not 26
        }

        [Fact]
        public void GetPoints_TwoAces_OnlyOneAceIsDowngraded()
        {
            Hand hand = new Hand();
            hand.AddCard(new Card(Suit.Hearts, Rank.Ace));
            hand.AddCard(new Card(Suit.Spades, Rank.Ace));

            Assert.Equal(12, hand.GetPoints());     // 11 + 1 = 12
        }

        [Fact]
        public void AddCard_EmptyHand_CardIsInHand()
        {
            Hand hand = new Hand();
            Card card = new Card(Suit.Hearts, Rank.Ace);

            hand.AddCard(card);

            Assert.Same(card, hand.GetCard(0));
        }

        [Fact]
        public void AddCard_HandWithOneCard_KeepsBothCardsInOrder()
        {
            Hand hand = new Hand();
            Card card1 = new Card(Suit.Hearts, Rank.Ace);
            Card card2 = new Card(Suit.Spades, Rank.King);

            hand.AddCard(card1);
            hand.AddCard(card2);

            Assert.Same(card1, hand.GetCard(0));
            Assert.Same(card2, hand.GetCard(1));
        }

        [Fact]
        public void RemoveCard_CardInHand_CardIsRemoved()
        {
            Hand hand = new Hand();
            Card card = new Card(Suit.Hearts, Rank.Ace);
            hand.AddCard(card);

            hand.RemoveCard(card);

            Assert.True(0 == hand.CardCount());
        }

        [Fact]
        public void RemoveCard_HandWithTwoCards_KeepsTheOtherCard()
        {
            Hand hand = new Hand();
            Card card1 = new Card(Suit.Hearts, Rank.Ace);
            Card card2 = new Card(Suit.Spades, Rank.King);
            hand.AddCard(card1);
            hand.AddCard(card2);

            hand.RemoveCard(card1);

            Assert.Same(card2, hand.GetCard(0));
        }

        [Fact]
        public void RemoveCard_CardNotInHand_DoesNothing()
        {
            Hand hand = new Hand();
            Card inHand = new Card(Suit.Hearts, Rank.Ace);
            Card other = new Card(Suit.Spades, Rank.King);
            hand.AddCard(inHand);

            hand.RemoveCard(other);

            Assert.Same(inHand, hand.GetCard(0));
        }

        [Fact]
        public void ClearCards_EmptyHand_DoesNothing()
        {
            Hand hand = new Hand();

            hand.ClearCards();

            Assert.Equal(0, hand.CardCount());
        }

        [Fact]
        public void GetCard_EmptyHand_Throws()
        {
            Hand hand = new Hand();

            Assert.Throws<ArgumentOutOfRangeException>(() => hand.GetCard(0));
        }

        [Fact]
        public void GetResultsAgainst_PlayerBusts_ReturnsBusted()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Two));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Two));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            bool isSplit = false;

            Assert.Equal(HandResult.Busted, playerHand.GetResultAgainst(dealerHand, isSplit));
        }

        [Fact]
        public void GetResultsAgainst_BothHaveBlackjack_ReturnsPush()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Ace));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Ace));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            bool isSplit = false;

            Assert.Equal(HandResult.Push, playerHand.GetResultAgainst(dealerHand, isSplit));
        }

        [Fact]
        public void GetResultsAgainst_OnlyPlayerHasBlackjack_ReturnsBlackjack()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Two));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Ace));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            bool isSplit = false;

            Assert.Equal(HandResult.Blackjack, playerHand.GetResultAgainst(dealerHand, isSplit));
        }

        [Fact]
        public void GetResultsAgainst_OnlyDealerHasBlackjack_ReturnsLoss()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Ace));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Two));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            bool isSplit = false;

            Assert.Equal(HandResult.Loss, playerHand.GetResultAgainst(dealerHand, isSplit));
        }

        [Fact]
        public void GetResultsAgainst_DealerBusts_ReturnsWin()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Two));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            bool isSplit = false;

            Assert.Equal(HandResult.Win, playerHand.GetResultAgainst(dealerHand, isSplit));
        }

        [Fact]
        public void GetResultsAgainst_PlayerHigher_ReturnsWin()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Five));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Jack));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            bool isSplit = false;

            Assert.Equal(HandResult.Win, playerHand.GetResultAgainst(dealerHand, isSplit));
        }

        [Fact]
        public void GetResultsAgainst_DealerHigher_ReturnsLoss()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Jack));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Two));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            bool isSplit = false;

            Assert.Equal(HandResult.Loss, playerHand.GetResultAgainst(dealerHand, isSplit));
        }

        [Fact]
        public void GetResultsAgainst_EqualPoints_ReturnsPush()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Jack));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Queen));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            bool isSplit = false;

            Assert.Equal(HandResult.Push, playerHand.GetResultAgainst(dealerHand, isSplit));
        }

        [Fact]
        public void GetResultsAgainst_SplitHandHasBlackjack_ReturnsWin()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Jack));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Ace));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            bool isSplit = true;

            Assert.Equal(HandResult.Win, playerHand.GetResultAgainst(dealerHand, isSplit));    // Blackjack on a split hand counts as a normal win
        }

        [Fact]
        public void GetResultsAgainst_PlayerBust_ReturnsBustedRegardlessOfDealer()
        {
            Hand dealerHand = new Hand();
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.King));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Jack));
            dealerHand.AddCard(new Card(Suit.Clubs, Rank.Jack));
            Hand playerHand= new Hand();
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            playerHand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            bool isSplit = false;

            Assert.Equal(HandResult.Busted, playerHand.GetResultAgainst(dealerHand, isSplit));    // Player has the first turn, both busting isn't possible
        }

        [Fact]
        public void IsBlackjack_HandWasSplit_ReturnsFalse()
        {
            bool isSplit = true;
            Hand hand = new Hand();
            hand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            hand.AddCard(new Card(Suit.Clubs, Rank.Ace));

            Assert.False(hand.IsBlackjack(isSplit));
        }

        [Fact]
        public void IsBlackjack_HandHas21_ReturnsFalse()
        {
            bool isSplit = false;
            Hand hand = new Hand();
            hand.AddCard(new Card(Suit.Clubs, Rank.Five));
            hand.AddCard(new Card(Suit.Clubs, Rank.Five));
            hand.AddCard(new Card(Suit.Clubs, Rank.Ace));

            Assert.False(hand.IsBlackjack(isSplit));
        }

        [Fact]
        public void IsBlackjack_HandHasBlackjack_ReturnsTrue()
        {
            bool isSplit = false;
            Hand hand = new Hand();
            hand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            hand.AddCard(new Card(Suit.Clubs, Rank.Ace));

            Assert.True(hand.IsBlackjack(isSplit));
        }

        [Fact]
        public void IsBlackjack_HandUnder21_ReturnsFalse()
        {
            bool isSplit = false;
            Hand hand = new Hand();
            hand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            hand.AddCard(new Card(Suit.Clubs, Rank.Two));

            Assert.False(hand.IsBlackjack(isSplit));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(10)]
        [InlineData(50)]
        [InlineData(100)]
        public void CardCount_HandIsEmpty_ReturnsCardAmount(int cardAmount)
        {
            Hand hand = new Hand();

            for (int i = 0; i < cardAmount; i++)
            {
                hand.AddCard(new Card(Suit.Clubs, Rank.Ten));
            }

            Assert.Equal(cardAmount, hand.CardCount());
        }
    }
}
