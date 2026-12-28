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

using LeetCode.Algorithms.RLEIterator;

namespace LeetCode.Tests.Algorithms.RLEIterator;

[TestClass]
public sealed class RLEIteratorSimulationTests : RLEIteratorTestsBase
{
    protected override IRLEIterator GetSolution(int[] encoding)
    {
        return new RLEIteratorSimulation(encoding);
    }
}