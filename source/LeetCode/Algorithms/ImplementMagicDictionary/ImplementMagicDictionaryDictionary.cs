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

using System.Runtime.InteropServices;

namespace LeetCode.Algorithms.ImplementMagicDictionary;

/// <inheritdoc />
/// <remarks>
///     Maps every pattern made by replacing one letter of a word with a wildcard to the replaced letter, or to an
///     ambiguous marker when several words share the pattern. Patterns are built in a stack buffer and looked up by span,
///     so only new patterns allocate strings.
/// </remarks>
public sealed class ImplementMagicDictionaryDictionary : IImplementMagicDictionary
{
    private const char AmbiguousLetter = '\0';
    private const int MaximumWordLength = 100;
    private const char Wildcard = '*';

    private readonly Dictionary<string, char> _patternToLetterDictionary = [];

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n * m^2), where n is the number of words and m is the maximum word length
    ///     Space complexity - O(n * m^2), where n is the number of words and m is the maximum word length
    /// </remarks>
    public void BuildDict(string[] dictionary)
    {
        var n = dictionary.Length;
        var patternToLetterLookup = _patternToLetterDictionary.GetAlternateLookup<ReadOnlySpan<char>>();

        Span<char> buffer = stackalloc char[MaximumWordLength];

        for (var i = 0; i < n; i++)
        {
            var word = dictionary[i];
            var m = word.Length;
            var letters = buffer[..m];

            word.CopyTo(letters);

            for (var j = 0; j < m; j++)
            {
                var letter = letters[j];

                letters[j] = Wildcard;

                ref var patternLetter = ref CollectionsMarshal.GetValueRefOrAddDefault(patternToLetterLookup, letters, out var isPatternFound);

                letters[j] = letter;

                patternLetter = isPatternFound ? AmbiguousLetter : letter;
            }
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(m^2), where m is the length of searchWord
    ///     Space complexity - O(m), where m is the length of searchWord
    /// </remarks>
    public bool Search(string searchWord)
    {
        var m = searchWord.Length;
        var patternToLetterLookup = _patternToLetterDictionary.GetAlternateLookup<ReadOnlySpan<char>>();

        Span<char> letters = stackalloc char[m];

        searchWord.CopyTo(letters);

        for (var i = 0; i < m; i++)
        {
            var letter = letters[i];

            letters[i] = Wildcard;

            var isPatternFound = patternToLetterLookup.TryGetValue(letters, out var patternLetter);

            letters[i] = letter;

            if (!isPatternFound)
            {
                continue;
            }

            if (patternLetter == letter)
            {
                continue;
            }

            return true;
        }

        return false;
    }
}