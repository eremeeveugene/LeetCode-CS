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

namespace LeetCode.Algorithms.DecryptTheMessage;

/// <inheritdoc />
public sealed class DecryptTheMessageSpan : IDecryptTheMessage
{
    private const char FirstLetter = 'a';
    private const char LastLetter = 'z';
    private const byte AlphabetLength = LastLetter - FirstLetter + 1;
    private const char FirstDigit = '0';
    private const int DecimalBase = 10;
    private const char KeySeparator = '#';
    private const char Space = ' ';

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public string DecryptMessage(string s)
    {
        var n = s.Length;

        Span<char> decryptedMessage = stackalloc char[n];

        var writeIndex = 0;
        var wordStartIndex = 0;
        var shift = 0;

        for (var i = 0; i < n; i++)
        {
            var c = s[i];

            switch (c)
            {
                case KeySeparator:
                    continue;
                case Space:
                    {
                        var word = decryptedMessage[wordStartIndex..writeIndex];

                        DecryptWord(word, shift);

                        decryptedMessage[writeIndex] = Space;

                        writeIndex++;

                        wordStartIndex = writeIndex;
                        shift = 0;

                        continue;
                    }
            }

            var isDigit = char.IsAsciiDigit(c);

            if (isDigit)
            {
                var digit = GetDigit(c);

                shift = ((shift * DecimalBase) + digit) % AlphabetLength;

                continue;
            }

            decryptedMessage[writeIndex] = c;

            writeIndex++;
        }

        var lastWord = decryptedMessage[wordStartIndex..writeIndex];

        DecryptWord(lastWord, shift);

        return new string(decryptedMessage[..writeIndex]);
    }

    /// <summary>
    ///     Shifts every letter of <paramref name="word" /> backward in place by <paramref name="shift" /> positions.
    /// </summary>
    /// <param name="word">The encrypted word to decrypt in place.</param>
    /// <param name="shift">The backward shift, in the range [0, 25].</param>
    /// <remarks>
    ///     Time complexity - O(w), where w is the length of the word
    ///     Space complexity - O(1)
    /// </remarks>
    private static void DecryptWord(Span<char> word, int shift)
    {
        for (var i = 0; i < word.Length; i++)
        {
            var letter = word[i];

            var letterIndex = GetIndex(letter);

            var decryptedIndex = (letterIndex - shift + AlphabetLength) % AlphabetLength;

            word[i] = (char)(FirstLetter + decryptedIndex);
        }
    }

    /// <summary>
    ///     Gets the zero-based alphabet index of a lowercase English letter.
    /// </summary>
    /// <param name="c">The lowercase English letter.</param>
    /// <returns>The zero-based index of <paramref name="c" /> in the alphabet.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetIndex(char c)
    {
        return c - FirstLetter;
    }

    /// <summary>
    ///     Gets the numeric value of a decimal digit character.
    /// </summary>
    /// <param name="c">The decimal digit character.</param>
    /// <returns>The numeric value of <paramref name="c" />.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetDigit(char c)
    {
        return c - FirstDigit;
    }
}