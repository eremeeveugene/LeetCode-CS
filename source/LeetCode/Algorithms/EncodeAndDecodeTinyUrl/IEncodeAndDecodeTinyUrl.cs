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

/// <summary>
///     https://leetcode.com/problems/encode-and-decode-tinyurl/description/
/// </summary>
public interface IEncodeAndDecodeTinyUrl
{
    /// <summary>
    ///     Encodes a URL to a shortened URL.
    /// </summary>
    /// <param name="longUrl">The original URL to shorten.</param>
    /// <returns>The shortened URL.</returns>
    string Encode(string longUrl);

    /// <summary>
    ///     Decodes a shortened URL to its original URL.
    /// </summary>
    /// <param name="shortUrl">The shortened URL previously returned by <see cref="Encode" />.</param>
    /// <returns>The original URL.</returns>
    string Decode(string shortUrl);
}