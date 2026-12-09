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

using System.Text;

namespace LeetCode.Algorithms.DecryptTheMessage;

/// <inheritdoc />
public sealed class DecryptTheMessageStringBuilder : IDecryptTheMessage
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
        var tokens = s.Split(Space);

        var decryptedMessageBuilder = new StringBuilder(s.Length);

        var firstToken = tokens[0];

        AppendDecryptedToken(decryptedMessageBuilder, firstToken);

        for (var i = 1; i < tokens.Length; i++)
        {
            var token = tokens[i];

            decryptedMessageBuilder.Append(Space);

            AppendDecryptedToken(decryptedMessageBuilder, token);
        }

        return decryptedMessageBuilder.ToString();
    }

    /// <summary>
    ///     Appends the decrypted word of <paramref name="token" /> to <paramref name="decryptedMessageBuilder" />.
    /// </summary>
    /// <param name="decryptedMessageBuilder">The builder that accumulates the decrypted message.</param>
    /// <param name="token">The encrypted token, a word followed by '#' and its key.</param>
    /// <remarks>
    ///     Time complexity - O(t), where t is the length of the token
    ///     Space complexity - O(1)
    /// </remarks>
    private static void AppendDecryptedToken(StringBuilder decryptedMessageBuilder, string token)
    {
        var keySeparatorIndex = token.IndexOf(KeySeparator);

        var shift = GetShift(token, keySeparatorIndex);

        for (var i = 0; i < keySeparatorIndex; i++)
        {
            var letter = token[i];

            var letterIndex = GetIndex(letter);

            var decryptedIndex = (letterIndex - shift + AlphabetLength) % AlphabetLength;

            var decryptedLetter = (char)(FirstLetter + decryptedIndex);

            decryptedMessageBuilder.Append(decryptedLetter);
        }
    }

    /// <summary>
    ///     Reads the key that follows the '#' in <paramref name="token" /> and reduces it modulo the alphabet length.
    /// </summary>
    /// <param name="token">The encrypted token, a word followed by '#' and its key.</param>
    /// <param name="keySeparatorIndex">The index of the '#' in <paramref name="token" />.</param>
    /// <returns>The backward shift, in the range [0, 25].</returns>
    /// <remarks>
    ///     Time complexity - O(t), where t is the length of the token
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetShift(string token, int keySeparatorIndex)
    {
        var shift = 0;

        for (var i = keySeparatorIndex + 1; i < token.Length; i++)
        {
            var digit = GetDigit(token[i]);

            shift = ((shift * DecimalBase) + digit) % AlphabetLength;
        }

        return shift;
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