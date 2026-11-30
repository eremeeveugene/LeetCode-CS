// --------------------------------------------------------------------------------
// Copyright (C) 2026 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

namespace LeetCode.Algorithms.XOfAKindInADeckOfCards;

/// <inheritdoc />
public sealed class XOfAKindInADeckOfCardsDictionary : XOfAKindInADeckOfCardsBase
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n * log n)
    ///     Space complexity - O(n)
    /// </remarks>
    public override bool HasGroupsSizeX(int[] deck)
    {
        var n = deck.Length;

        var cardToCountDictionary = new Dictionary<int, int>();

        for (var i = 0; i < n; i++)
        {
            var card = deck[i];

            if (!cardToCountDictionary.TryAdd(card, 1))
            {
                cardToCountDictionary[card]++;
            }
        }

        var cardCounts = new int[cardToCountDictionary.Count];

        cardToCountDictionary.Values.CopyTo(cardCounts, 0);

        var gcd = 0;

        for (var i = 0; i < cardCounts.Length; i++)
        {
            var cardCount = cardCounts[i];

            gcd = GetGcd(gcd, cardCount);
        }

        return gcd >= 2;
    }
}