// --------------------------------------------------------------------------------
// Copyright (C) 2027 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

using LeetCode.Algorithms.MaximumReachableLevel;

namespace LeetCode.Tests.Algorithms.MaximumReachableLevel;

[TestClass]
public sealed class MaximumReachableLevelSimulationTests : MaximumReachableLevelTestsBase
{
    protected override IMaximumReachableLevel GetSolution()
    {
        return new MaximumReachableLevelSimulation();
    }
}