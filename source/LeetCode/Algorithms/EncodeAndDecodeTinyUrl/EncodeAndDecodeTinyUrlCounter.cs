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

namespace LeetCode.Algorithms.EncodeAndDecodeTinyUrl;

/// <inheritdoc />
public sealed class EncodeAndDecodeTinyUrlCounter : IEncodeAndDecodeTinyUrl
{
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

        var shortUrl = ShortUrlPrefix + _shortUrlToLongUrlDictionary.Count;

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
}