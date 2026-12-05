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

using System.Security.Cryptography;

namespace LeetCode.Algorithms.EncodeAndDecodeTinyUrl;

/// <inheritdoc />
public sealed class EncodeAndDecodeTinyUrlRandom : IEncodeAndDecodeTinyUrl
{
    private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private const int CodeLength = 6;

    private const string ShortUrlHost = "tinyurl.com";

    private static readonly string ShortUrlPrefix = $"{Uri.UriSchemeHttps}{Uri.SchemeDelimiter}{ShortUrlHost}/";

    private readonly Dictionary<string, string> _longUrlToShortUrlDictionary = [];

    private readonly Dictionary<string, string> _shortUrlToLongUrlDictionary = [];

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public string Encode(string longUrl)
    {
        if (_longUrlToShortUrlDictionary.TryGetValue(longUrl, out var existingShortUrl))
        {
            return existingShortUrl;
        }

        string shortUrl;

        do
        {
            shortUrl = CreateShortUrl();
        } while (_shortUrlToLongUrlDictionary.ContainsKey(shortUrl));

        _shortUrlToLongUrlDictionary[shortUrl] = longUrl;
        _longUrlToShortUrlDictionary[longUrl] = shortUrl;

        return shortUrl;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public string Decode(string shortUrl)
    {
        return _shortUrlToLongUrlDictionary[shortUrl];
    }

    /// <summary>
    ///     Creates a shortened URL with a random code of <see cref="CodeLength" /> characters from <see cref="Alphabet" />.
    /// </summary>
    /// <returns>The shortened URL.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static string CreateShortUrl()
    {
        var code = RandomNumberGenerator.GetString(Alphabet, CodeLength);

        return ShortUrlPrefix + code;
    }
}