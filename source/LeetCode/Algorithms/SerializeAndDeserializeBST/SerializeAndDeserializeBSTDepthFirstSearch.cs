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

using LeetCode.Core.Models;
using System.Text;

namespace LeetCode.Algorithms.SerializeAndDeserializeBST;

/// <inheritdoc />
public sealed class SerializeAndDeserializeBSTDepthFirstSearch : ISerializeAndDeserializeBST
{
    private const char FirstDigit = '0';

    private const char Separator = ',';

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public string Serialize(TreeNode? root)
    {
        var resultStringBuilder = new StringBuilder();

        AppendPreorder(root, resultStringBuilder);

        return resultStringBuilder.ToString();
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public TreeNode? Deserialize(string data)
    {
        var values = GetValues(data);

        var index = 0;

        return Build(values, ref index, int.MinValue, int.MaxValue);
    }

    /// <summary>
    ///     Appends the values of the subtree rooted at <paramref name="node" /> in preorder, each followed by a separator.
    /// </summary>
    /// <param name="node">The root of the subtree to append.</param>
    /// <param name="resultStringBuilder">The builder that receives the values.</param>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    private static void AppendPreorder(TreeNode? node, StringBuilder resultStringBuilder)
    {
        if (node == null)
        {
            return;
        }

        resultStringBuilder.Append(node.val);
        resultStringBuilder.Append(Separator);

        AppendPreorder(node.left, resultStringBuilder);
        AppendPreorder(node.right, resultStringBuilder);
    }

    /// <summary>
    ///     Builds the subtree whose values lie within the given bounds from the preorder values starting at
    ///     <paramref name="index" />.
    /// </summary>
    /// <param name="values">The preorder values of the tree.</param>
    /// <param name="index">The index of the next value to consume.</param>
    /// <param name="lowerBound">The smallest value allowed in the subtree.</param>
    /// <param name="upperBound">The largest value allowed in the subtree.</param>
    /// <returns>The root of the subtree, or <c>null</c> if the next value is outside the bounds.</returns>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    private static TreeNode? Build(List<int> values, ref int index, int lowerBound, int upperBound)
    {
        if (index == values.Count)
        {
            return null;
        }

        var value = values[index];

        if (value < lowerBound || value > upperBound)
        {
            return null;
        }

        index++;

        var left = Build(values, ref index, lowerBound, value);
        var right = Build(values, ref index, value, upperBound);

        return new TreeNode(value, left, right);
    }

    /// <summary>
    ///     Parses the separator-terminated values of <paramref name="data" />.
    /// </summary>
    /// <param name="data">The string representation of the tree.</param>
    /// <returns>The parsed values in their original order.</returns>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    private static List<int> GetValues(string data)
    {
        var values = new List<int>();

        var value = 0;

        for (var i = 0; i < data.Length; i++)
        {
            var c = data[i];

            if (c == Separator)
            {
                values.Add(value);

                value = 0;

                continue;
            }

            var digit = GetDigit(c);

            value = (value * 10) + digit;
        }

        return values;
    }

    /// <summary>
    ///     Gets the numeric value of a digit character.
    /// </summary>
    /// <param name="c">The digit character.</param>
    /// <returns>The value of the digit.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetDigit(char c)
    {
        return c - FirstDigit;
    }
}