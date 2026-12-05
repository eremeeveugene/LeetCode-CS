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

using LeetCode.Algorithms.EncodeAndDecodeTinyUrl;

namespace LeetCode.Tests.Algorithms.EncodeAndDecodeTinyUrl;

public abstract class EncodeAndDecodeTinyUrlTestsBase<T> where T : IEncodeAndDecodeTinyUrl, new()
{
    [TestMethod]
    [DataRow(new[] { "https://leetcode.com/problems/design-tinyurl" })]
    [DataRow(new[] { "a" })]
    [DataRow(new[] { "http://tinyurl.com/0" })]
    [DataRow(new[] { "https://example.com" })]
    [DataRow(new[] { "https://example.com/path?query=1&other=2#fragment" })]
    [DataRow(new[] { "https://example.com", "https://example.org" })]
    [DataRow(new[] { "https://example.com", "https://example.com" })]
    [DataRow(new[] { "http://tinyurl.com/1", "http://tinyurl.com/0" })]
    [DataRow(new[] { "ftp://files.example.com/archive.zip" })]
    [DataRow(new[] { "https://a.b/c", "https://a.b/d", "https://a.b/e" })]
    [DataRow(new[] { "https://leetcode.com/problems/two-sum/description/" })]
    [DataRow(new[] { "https://example.com/%20encoded%20space" })]
    [DataRow(new[] { "https://user:password@example.com:8080/" })]
    [DataRow(new[] { "http://127.0.0.1:5000/api/v1/items/42" })]
    [DataRow(new[] { "https://x.com", "https://y.com", "https://x.com", "https://z.com" })]
    [DataRow(new[] { "https://example.com/UPPER/lower/MiXeD" })]
    [DataRow(new[] { "https://example.com/a-b_c.d~e" })]
    [DataRow(new[] { "mailto:someone@example.com", "tel:+1-555-0100" })]
    [DataRow(
        new[]
        {
            "https://one.com",
            "https://two.com",
            "https://three.com",
            "https://four.com",
            "https://five.com",
            "https://six.com",
            "https://seven.com",
            "https://eight.com",
            "https://nine.com",
            "https://ten.com",
            "https://eleven.com"
        })]
    [DataRow(new[] { "https://example.com/search?q=encode+and+decode&page=10" })]
    public void EncodeAndDecode_WithLongUrls_ReturnsOriginalLongUrls(string[] longUrls)
    {
        // Arrange
        string[] expectedResult = [.. longUrls];

        var solution = new T();

        var n = longUrls.Length;

        var shortUrls = new string[n];

        for (var i = 0; i < n; i++)
        {
            var longUrl = longUrls[i];

            shortUrls[i] = solution.Encode(longUrl);
        }

        // Act
        var actualResult = new string[n];

        for (var i = 0; i < n; i++)
        {
            var shortUrl = shortUrls[i];

            actualResult[i] = solution.Decode(shortUrl);
        }

        // Assert
        Assert.AreSequenceEqual(expectedResult, actualResult);
    }
}