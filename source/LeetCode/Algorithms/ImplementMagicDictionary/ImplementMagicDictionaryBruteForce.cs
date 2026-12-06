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

namespace LeetCode.Algorithms.ImplementMagicDictionary;

/// <inheritdoc />
/// <remarks>
///     Groups the words by length and compares the search word with every word of the same length.
/// </remarks>
public sealed class ImplementMagicDictionaryBruteForce : IImplementMagicDictionary
{
    private const int MaximumWordLength = 100;

    private readonly List<string>?[] _wordsByLength = new List<string>?[MaximumWordLength + 1];

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n), where n is the number of words
    ///     Space complexity - O(n), where n is the number of words
    /// </remarks>
    public void BuildDict(string[] dictionary)
    {
        var n = dictionary.Length;

        for (var i = 0; i < n; i++)
        {
            var word = dictionary[i];
            var words = _wordsByLength[word.Length] ??= [];

            words.Add(word);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n * m), where n is the number of words and m is the length of searchWord
    ///     Space complexity - O(1)
    /// </remarks>
    public bool Search(string searchWord)
    {
        var m = searchWord.Length;
        var words = _wordsByLength[m];

        if (words == null)
        {
            return false;
        }

        for (var i = 0; i < words.Count; i++)
        {
            var word = words[i];
            var differencesCount = 0;

            for (var j = 0; j < m && differencesCount < 2; j++)
            {
                var searchLetter = searchWord[j];
                var letter = word[j];

                if (searchLetter == letter)
                {
                    continue;
                }

                differencesCount++;
            }

            if (differencesCount == 1)
            {
                return true;
            }
        }

        return false;
    }
}