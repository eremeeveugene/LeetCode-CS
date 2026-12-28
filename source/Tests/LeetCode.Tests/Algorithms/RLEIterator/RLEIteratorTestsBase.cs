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
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.RLEIterator;

public abstract class RLEIteratorTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void RLEIterator_WithEncoding_ReturnsLastExhaustedElements(RLEIteratorScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = GetSolution(scenario.Encoding);

        // Act
        var operations = scenario.Operations;
        var operationsLength = operations.Length;

        var actualResult = new IOperationResult[operationsLength];

        for (var i = 0; i < operationsLength; i++)
        {
            var operation = operations[i];

            actualResult[i] = operation.Execute(solution);
        }

        // Assert
        Assert.AreSequenceEqual(expectedResult, actualResult);
    }

    protected abstract IRLEIterator GetSolution(int[] encoding);

    private static IEnumerable<RLEIteratorScenario[]> GetScenarios()
    {
        yield return
        [
            new RLEIteratorScenario(
                [3, 8, 0, 9, 2, 5],
                [new NextOperation(2), new NextOperation(1), new NextOperation(1), new NextOperation(2)],
                [new NextOperation.Result(8), new NextOperation.Result(8), new NextOperation.Result(5), new NextOperation.Result(-1)])
        ];

        yield return [new RLEIteratorScenario([1, 1], [new NextOperation(1)], [new NextOperation.Result(1)])];

        yield return [new RLEIteratorScenario([1, 1], [new NextOperation(2)], [new NextOperation.Result(-1)])];

        yield return
        [
            new RLEIteratorScenario(
                [1, 1],
                [new NextOperation(1), new NextOperation(1)],
                [new NextOperation.Result(1), new NextOperation.Result(-1)])
        ];

        yield return [new RLEIteratorScenario([0, 0], [new NextOperation(1)], [new NextOperation.Result(-1)])];

        yield return
        [
            new RLEIteratorScenario(
                [0, 5, 0, 5, 0, 5, 0, 5],
                [new NextOperation(1), new NextOperation(1)],
                [new NextOperation.Result(-1), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [5, 0],
                [new NextOperation(3), new NextOperation(2), new NextOperation(1)],
                [new NextOperation.Result(0), new NextOperation.Result(0), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [3, 8, 2, 5],
                [new NextOperation(5), new NextOperation(1)],
                [new NextOperation.Result(5), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [3, 8, 2, 5],
                [new NextOperation(4), new NextOperation(1), new NextOperation(1)],
                [new NextOperation.Result(5), new NextOperation.Result(5), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [3, 8, 2, 5],
                [new NextOperation(6), new NextOperation(1)],
                [new NextOperation.Result(-1), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [2, 8, 1, 8, 2, 5],
                [new NextOperation(3), new NextOperation(2)],
                [new NextOperation.Result(8), new NextOperation.Result(5)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [0, 1, 0, 2, 0, 3, 5, 4],
                [new NextOperation(1), new NextOperation(2), new NextOperation(3)],
                [new NextOperation.Result(4), new NextOperation.Result(4), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [2, 1, 2, 2, 2, 3],
                [
                    new NextOperation(1),
                    new NextOperation(1),
                    new NextOperation(1),
                    new NextOperation(1),
                    new NextOperation(1),
                    new NextOperation(1),
                    new NextOperation(1)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(3),
                    new NextOperation.Result(-1)
                ])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [1, 1, 1, 2, 1, 3, 1, 4],
                [new NextOperation(2), new NextOperation(2), new NextOperation(1)],
                [new NextOperation.Result(2), new NextOperation.Result(4), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [4, 7, 0, 1],
                [new NextOperation(4), new NextOperation(1)],
                [new NextOperation.Result(7), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [0, 9, 3, 6],
                [new NextOperation(3), new NextOperation(1)],
                [new NextOperation.Result(6), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [10, 1, 20, 2, 30, 3],
                [new NextOperation(5), new NextOperation(10), new NextOperation(15), new NextOperation(30), new NextOperation(1)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(-1)
                ])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [3, 4, 3, 4],
                [new NextOperation(2), new NextOperation(2), new NextOperation(2), new NextOperation(1)],
                [new NextOperation.Result(4), new NextOperation.Result(4), new NextOperation.Result(4), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [2, 1, 0, 2, 0, 3, 2, 4],
                [new NextOperation(2), new NextOperation(1), new NextOperation(1), new NextOperation(1)],
                [new NextOperation.Result(1), new NextOperation.Result(4), new NextOperation.Result(4), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [1, 1_000_000_000],
                [new NextOperation(1), new NextOperation(1_000_000_000)],
                [new NextOperation.Result(1_000_000_000), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [1_000_000_000, 3],
                [new NextOperation(1), new NextOperation(1_000_000_000), new NextOperation(1)],
                [new NextOperation.Result(3), new NextOperation.Result(-1), new NextOperation.Result(-1)])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [1_000_000_000, 7, 1_000_000_000, 8],
                [
                    new NextOperation(999_999_999),
                    new NextOperation(1),
                    new NextOperation(1),
                    new NextOperation(999_999_999),
                    new NextOperation(1)
                ],
                [
                    new NextOperation.Result(7),
                    new NextOperation.Result(7),
                    new NextOperation.Result(8),
                    new NextOperation.Result(8),
                    new NextOperation.Result(-1)
                ])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [1_000_000_000, 1, 1_000_000_000, 2, 1_000_000_000, 3],
                [
                    new NextOperation(1_000_000_000),
                    new NextOperation(1_000_000_000),
                    new NextOperation(999_999_999),
                    new NextOperation(1),
                    new NextOperation(1)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(3),
                    new NextOperation.Result(-1)
                ])
        ];

        yield return
        [
            new RLEIteratorScenario(
                [923_381_016, 843, 898_173_122, 924, 540_599_925, 391, 705_283_400, 275],
                [
                    new NextOperation(612_783_106),
                    new NextOperation(486_444_202),
                    new NextOperation(630_147_341),
                    new NextOperation(845_077_576),
                    new NextOperation(1_000_000_000)
                ],
                [
                    new NextOperation.Result(843),
                    new NextOperation.Result(924),
                    new NextOperation.Result(924),
                    new NextOperation.Result(275),
                    new NextOperation.Result(-1)
                ])
        ];
    }

    public sealed class RLEIteratorScenario : IScenario<IRLEIterator>
    {
        public RLEIteratorScenario(int[] encoding, IOperation<IRLEIterator>[] operations, IOperationResult[] operationResults)
        {
            Encoding = encoding;
            Operations = operations;
            OperationResults = operationResults;
        }

        public int[] Encoding { get; }

        public IOperation<IRLEIterator>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    private sealed class NextOperation : IOperation<IRLEIterator>
    {
        private readonly int _n;

        public NextOperation(int n)
        {
            _n = n;
        }

        public IOperationResult Execute(IRLEIterator rleIterator)
        {
            var element = rleIterator.Next(_n);

            return new Result(element);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _element;

            public Result(int element)
            {
                _element = element;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _element == other._element;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_element);
            }
        }
    }
}