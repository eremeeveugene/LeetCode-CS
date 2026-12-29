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

using LeetCode.Algorithms.RangeSumQuery2DImmutable;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.RangeSumQuery2DImmutable;

public abstract class RangeSumQuery2DImmutableTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void RangeSumQuery2DImmutable_WithMatrixAndRegionQueries_ReturnsRegionSums(RangeSumQuery2DScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = GetSolution(scenario.Matrix);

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

    protected abstract IRangeSumQuery2DImmutable GetSolution(int[][] matrix);

    private static IEnumerable<RangeSumQuery2DScenario[]> GetScenarios()
    {
        yield return
        [
            new RangeSumQuery2DScenario(
                [[3, 0, 1, 4, 2], [5, 6, 3, 2, 1], [1, 2, 0, 1, 5], [4, 1, 0, 1, 7], [1, 0, 3, 0, 5]],
                [new SumRegionOperation(2, 1, 4, 3), new SumRegionOperation(1, 1, 2, 2), new SumRegionOperation(1, 2, 2, 4)],
                [new SumRegionOperation.Result(8), new SumRegionOperation.Result(11), new SumRegionOperation.Result(12)])
        ];

        yield return [new RangeSumQuery2DScenario([[5]], [new SumRegionOperation(0, 0, 0, 0)], [new SumRegionOperation.Result(5)])];

        yield return [new RangeSumQuery2DScenario([[0]], [new SumRegionOperation(0, 0, 0, 0)], [new SumRegionOperation.Result(0)])];

        yield return [new RangeSumQuery2DScenario([[-10_000]], [new SumRegionOperation(0, 0, 0, 0)], [new SumRegionOperation.Result(-10_000)])];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[10_000]],
                [new SumRegionOperation(0, 0, 0, 0), new SumRegionOperation(0, 0, 0, 0)],
                [new SumRegionOperation.Result(10_000), new SumRegionOperation.Result(10_000)])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, 2, 3, 4, 5]],
                [new SumRegionOperation(0, 0, 0, 4), new SumRegionOperation(0, 1, 0, 3), new SumRegionOperation(0, 4, 0, 4)],
                [new SumRegionOperation.Result(15), new SumRegionOperation.Result(9), new SumRegionOperation.Result(5)])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1], [2], [3], [4], [5]],
                [new SumRegionOperation(0, 0, 4, 0), new SumRegionOperation(1, 0, 3, 0), new SumRegionOperation(4, 0, 4, 0)],
                [new SumRegionOperation.Result(15), new SumRegionOperation.Result(9), new SumRegionOperation.Result(5)])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, 2], [3, 4]],
                [
                    new SumRegionOperation(0, 0, 0, 0),
                    new SumRegionOperation(0, 1, 0, 1),
                    new SumRegionOperation(1, 0, 1, 0),
                    new SumRegionOperation(1, 1, 1, 1),
                    new SumRegionOperation(0, 0, 1, 1)
                ],
                [
                    new SumRegionOperation.Result(1),
                    new SumRegionOperation.Result(2),
                    new SumRegionOperation.Result(3),
                    new SumRegionOperation.Result(4),
                    new SumRegionOperation.Result(10)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, 2], [3, 4]],
                [
                    new SumRegionOperation(0, 0, 0, 1),
                    new SumRegionOperation(1, 0, 1, 1),
                    new SumRegionOperation(0, 0, 1, 0),
                    new SumRegionOperation(0, 1, 1, 1)
                ],
                [
                    new SumRegionOperation.Result(3),
                    new SumRegionOperation.Result(7),
                    new SumRegionOperation.Result(4),
                    new SumRegionOperation.Result(6)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[-1, -2], [-3, -4]],
                [new SumRegionOperation(0, 0, 1, 1), new SumRegionOperation(0, 1, 1, 1), new SumRegionOperation(1, 0, 1, 1)],
                [new SumRegionOperation.Result(-10), new SumRegionOperation.Result(-6), new SumRegionOperation.Result(-7)])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, -1], [-1, 1]],
                [new SumRegionOperation(0, 0, 1, 1), new SumRegionOperation(0, 0, 0, 1), new SumRegionOperation(1, 1, 1, 1)],
                [new SumRegionOperation.Result(0), new SumRegionOperation.Result(0), new SumRegionOperation.Result(1)])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, 2, 3], [4, 5, 6], [7, 8, 9]],
                [
                    new SumRegionOperation(0, 0, 2, 2),
                    new SumRegionOperation(1, 1, 2, 2),
                    new SumRegionOperation(0, 0, 1, 1),
                    new SumRegionOperation(1, 1, 1, 1)
                ],
                [
                    new SumRegionOperation.Result(45),
                    new SumRegionOperation.Result(28),
                    new SumRegionOperation.Result(12),
                    new SumRegionOperation.Result(5)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, 2, 3], [4, 5, 6], [7, 8, 9]],
                [
                    new SumRegionOperation(0, 1, 2, 1),
                    new SumRegionOperation(1, 0, 1, 2),
                    new SumRegionOperation(0, 1, 1, 2),
                    new SumRegionOperation(1, 0, 2, 1)
                ],
                [
                    new SumRegionOperation.Result(15),
                    new SumRegionOperation.Result(15),
                    new SumRegionOperation.Result(16),
                    new SumRegionOperation.Result(24)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[0, 0, 0], [0, 0, 0], [0, 0, 0]],
                [new SumRegionOperation(0, 0, 2, 2), new SumRegionOperation(1, 1, 2, 2)],
                [new SumRegionOperation.Result(0), new SumRegionOperation.Result(0)])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, 1, 1, 1], [1, 1, 1, 1], [1, 1, 1, 1]],
                [
                    new SumRegionOperation(0, 0, 2, 3),
                    new SumRegionOperation(1, 1, 2, 2),
                    new SumRegionOperation(0, 3, 2, 3),
                    new SumRegionOperation(2, 0, 2, 3)
                ],
                [
                    new SumRegionOperation.Result(12),
                    new SumRegionOperation.Result(4),
                    new SumRegionOperation.Result(3),
                    new SumRegionOperation.Result(4)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, 2, 3, 4], [5, 6, 7, 8]],
                [
                    new SumRegionOperation(0, 0, 1, 3),
                    new SumRegionOperation(0, 1, 1, 2),
                    new SumRegionOperation(1, 2, 1, 3),
                    new SumRegionOperation(0, 3, 1, 3)
                ],
                [
                    new SumRegionOperation.Result(36),
                    new SumRegionOperation.Result(18),
                    new SumRegionOperation.Result(15),
                    new SumRegionOperation.Result(12)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[1, 2], [3, 4], [5, 6], [7, 8]],
                [
                    new SumRegionOperation(0, 0, 3, 1),
                    new SumRegionOperation(1, 0, 2, 1),
                    new SumRegionOperation(2, 1, 3, 1),
                    new SumRegionOperation(3, 0, 3, 1)
                ],
                [
                    new SumRegionOperation.Result(36),
                    new SumRegionOperation.Result(18),
                    new SumRegionOperation.Result(14),
                    new SumRegionOperation.Result(15)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[10_000, 10_000], [10_000, 10_000]],
                [new SumRegionOperation(0, 0, 1, 1), new SumRegionOperation(0, 0, 1, 0), new SumRegionOperation(1, 1, 1, 1)],
                [new SumRegionOperation.Result(40_000), new SumRegionOperation.Result(20_000), new SumRegionOperation.Result(10_000)])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[-10_000, -10_000, -10_000], [-10_000, -10_000, -10_000]],
                [new SumRegionOperation(0, 0, 1, 2), new SumRegionOperation(0, 1, 1, 2), new SumRegionOperation(1, 0, 1, 0)],
                [new SumRegionOperation.Result(-60_000), new SumRegionOperation.Result(-40_000), new SumRegionOperation.Result(-10_000)])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[10_000, -10_000], [-10_000, 10_000]],
                [
                    new SumRegionOperation(0, 0, 1, 1),
                    new SumRegionOperation(0, 0, 0, 0),
                    new SumRegionOperation(1, 0, 1, 0),
                    new SumRegionOperation(1, 0, 1, 1)
                ],
                [
                    new SumRegionOperation.Result(0),
                    new SumRegionOperation.Result(10_000),
                    new SumRegionOperation.Result(-10_000),
                    new SumRegionOperation.Result(0)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[10, -5, 20], [-15, 30, -25], [35, -40, 45]],
                [
                    new SumRegionOperation(0, 0, 2, 2),
                    new SumRegionOperation(1, 1, 2, 2),
                    new SumRegionOperation(0, 0, 1, 1),
                    new SumRegionOperation(0, 2, 2, 2),
                    new SumRegionOperation(2, 0, 2, 1)
                ],
                [
                    new SumRegionOperation.Result(55),
                    new SumRegionOperation.Result(10),
                    new SumRegionOperation.Result(20),
                    new SumRegionOperation.Result(40),
                    new SumRegionOperation.Result(-5)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[0, 0, 0, 0], [0, 7, 0, 0], [0, 0, 0, -7], [0, 0, 0, 0]],
                [
                    new SumRegionOperation(0, 0, 3, 3),
                    new SumRegionOperation(0, 0, 1, 1),
                    new SumRegionOperation(2, 2, 3, 3),
                    new SumRegionOperation(0, 0, 0, 3),
                    new SumRegionOperation(1, 1, 2, 3)
                ],
                [
                    new SumRegionOperation.Result(0),
                    new SumRegionOperation.Result(7),
                    new SumRegionOperation.Result(-7),
                    new SumRegionOperation.Result(0),
                    new SumRegionOperation.Result(0)
                ])
        ];

        yield return
        [
            new RangeSumQuery2DScenario(
                [[2, 4, 6, 8], [1, 3, 5, 7], [9, 8, 7, 6], [5, 4, 3, 2]],
                [
                    new SumRegionOperation(0, 0, 3, 3),
                    new SumRegionOperation(1, 1, 2, 2),
                    new SumRegionOperation(0, 2, 3, 3),
                    new SumRegionOperation(2, 0, 3, 1),
                    new SumRegionOperation(3, 3, 3, 3)
                ],
                [
                    new SumRegionOperation.Result(80),
                    new SumRegionOperation.Result(23),
                    new SumRegionOperation.Result(44),
                    new SumRegionOperation.Result(26),
                    new SumRegionOperation.Result(2)
                ])
        ];
    }

    public sealed class RangeSumQuery2DScenario : IScenario<IRangeSumQuery2DImmutable>
    {
        public RangeSumQuery2DScenario(int[][] matrix, IOperation<IRangeSumQuery2DImmutable>[] operations, IOperationResult[] operationResults)
        {
            Matrix = matrix;
            Operations = operations;
            OperationResults = operationResults;
        }

        public int[][] Matrix { get; }

        public IOperation<IRangeSumQuery2DImmutable>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    private sealed class SumRegionOperation : IOperation<IRangeSumQuery2DImmutable>
    {
        private readonly int _col1;
        private readonly int _col2;
        private readonly int _row1;
        private readonly int _row2;

        public SumRegionOperation(int row1, int col1, int row2, int col2)
        {
            _row1 = row1;
            _col1 = col1;
            _row2 = row2;
            _col2 = col2;
        }

        public IOperationResult Execute(IRangeSumQuery2DImmutable rangeSumQuery2DImmutable)
        {
            var sum = rangeSumQuery2DImmutable.SumRegion(_row1, _col1, _row2, _col2);

            return new Result(sum);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _sum;

            public Result(int sum)
            {
                _sum = sum;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _sum == other._sum;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_sum);
            }
        }
    }
}