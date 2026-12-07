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
public sealed class SerializeAndDeserializeBSTStack : ISerializeAndDeserializeBST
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

        var stack = new Stack<TreeNode?>();

        stack.Push(root);

        while (stack.Count > 0)
        {
            var node = stack.Pop();

            if (node == null)
            {
                continue;
            }

            resultStringBuilder.Append(node.val);
            resultStringBuilder.Append(Separator);

            stack.Push(node.right);
            stack.Push(node.left);
        }

        return resultStringBuilder.ToString();
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public TreeNode? Deserialize(string data)
    {
        TreeNode? root = null;

        var stack = new Stack<TreeNode>();

        var value = 0;

        for (var i = 0; i < data.Length; i++)
        {
            var c = data[i];

            if (c == Separator)
            {
                var node = new TreeNode(value);

                if (root == null)
                {
                    root = node;
                }
                else
                {
                    Attach(stack, node);
                }

                stack.Push(node);

                value = 0;

                continue;
            }

            var digit = GetDigit(c);

            value = (value * 10) + digit;
        }

        return root;
    }

    /// <summary>
    ///     Attaches <paramref name="node" />, the next node in preorder, to its parent among the nodes on the
    ///     <paramref name="stack" />, whose values decrease from bottom to top.
    /// </summary>
    /// <param name="stack">The nodes still waiting for a right child, with the most recent on top.</param>
    /// <param name="node">The node to attach.</param>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    private static void Attach(Stack<TreeNode> stack, TreeNode node)
    {
        TreeNode? parent = null;

        while (stack.Count > 0 && stack.Peek().val < node.val)
        {
            parent = stack.Pop();
        }

        if (parent == null)
        {
            stack.Peek().left = node;

            return;
        }

        parent.right = node;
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