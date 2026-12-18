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

namespace LeetCode.Algorithms.MiddleOfTheLinkedList;

/// <summary>
///     https://leetcode.com/problems/middle-of-the-linked-list/description/
/// </summary>
public interface IMiddleOfTheLinkedList
{
    /// <summary>
    ///     Finds the middle node of the linked list, returning the second middle node when there are two.
    /// </summary>
    /// <param name="head">The head of a singly linked list.</param>
    /// <returns>The middle node of the linked list.</returns>
    ListNode MiddleNode(ListNode head);
}