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

using LeetCode.Algorithms.FlattenNestedListIterator;
using LeetCode.Core.Models;

namespace LeetCode.Tests.Algorithms.FlattenNestedListIterator;

[TestClass]
public sealed class NestedIteratorQueueTests : NestedIteratorTestsBase
{
    protected override INestedIterator GetSolution(IList<NestedInteger> nestedList)
    {
        return new NestedIteratorQueue(nestedList);
    }
}