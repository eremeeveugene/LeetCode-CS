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

using LeetCode.Algorithms.FindConsecutiveIntegersFromDataStream;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.FindConsecutiveIntegersFromDataStream;

public abstract class DataStreamTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void DataStream_WithValueAndK_ReturnsWhetherLastKIntegersEqualValue(DataStreamScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = GetSolution(scenario.Value, scenario.K);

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

    protected abstract IDataStream GetSolution(int value, int k);

    private static IEnumerable<DataStreamScenario[]> GetScenarios()
    {
        yield return
        [
            new DataStreamScenario(
                4,
                3,
                [new ConsecOperation(4), new ConsecOperation(4), new ConsecOperation(4), new ConsecOperation(3)],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(false)
                ])
        ];

        yield return [new DataStreamScenario(1, 1, [new ConsecOperation(1)], [new ConsecOperation.Result(true)])];

        yield return [new DataStreamScenario(1, 1, [new ConsecOperation(2)], [new ConsecOperation.Result(false)])];

        yield return [new DataStreamScenario(1, 2, [new ConsecOperation(1)], [new ConsecOperation.Result(false)])];

        yield return
        [
            new DataStreamScenario(
                5,
                1,
                [new ConsecOperation(5), new ConsecOperation(5), new ConsecOperation(5)],
                [new ConsecOperation.Result(true), new ConsecOperation.Result(true), new ConsecOperation.Result(true)])
        ];

        yield return
        [
            new DataStreamScenario(
                5,
                1,
                [new ConsecOperation(5), new ConsecOperation(6), new ConsecOperation(5), new ConsecOperation(6)],
                [
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(false)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                7,
                2,
                [new ConsecOperation(7), new ConsecOperation(7)],
                [new ConsecOperation.Result(false), new ConsecOperation.Result(true)])
        ];

        yield return
        [
            new DataStreamScenario(
                7,
                2,
                [new ConsecOperation(7), new ConsecOperation(8), new ConsecOperation(7)],
                [new ConsecOperation.Result(false), new ConsecOperation.Result(false), new ConsecOperation.Result(false)])
        ];

        yield return
        [
            new DataStreamScenario(
                7,
                2,
                [new ConsecOperation(7), new ConsecOperation(8), new ConsecOperation(7), new ConsecOperation(7)],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                4,
                3,
                [
                    new ConsecOperation(4),
                    new ConsecOperation(4),
                    new ConsecOperation(4),
                    new ConsecOperation(3),
                    new ConsecOperation(4),
                    new ConsecOperation(4)
                ],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                4,
                3,
                [
                    new ConsecOperation(4),
                    new ConsecOperation(4),
                    new ConsecOperation(4),
                    new ConsecOperation(3),
                    new ConsecOperation(4),
                    new ConsecOperation(4),
                    new ConsecOperation(4)
                ],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                4,
                3,
                [new ConsecOperation(4), new ConsecOperation(4), new ConsecOperation(4), new ConsecOperation(4), new ConsecOperation(4)],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(true)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                4,
                3,
                [new ConsecOperation(1), new ConsecOperation(2), new ConsecOperation(3)],
                [new ConsecOperation.Result(false), new ConsecOperation.Result(false), new ConsecOperation.Result(false)])
        ];

        yield return
        [
            new DataStreamScenario(
                4,
                3,
                [new ConsecOperation(3), new ConsecOperation(3), new ConsecOperation(3)],
                [new ConsecOperation.Result(false), new ConsecOperation.Result(false), new ConsecOperation.Result(false)])
        ];

        yield return
        [
            new DataStreamScenario(
                4,
                3,
                [
                    new ConsecOperation(4),
                    new ConsecOperation(4),
                    new ConsecOperation(3),
                    new ConsecOperation(4),
                    new ConsecOperation(4),
                    new ConsecOperation(3)
                ],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                9,
                2,
                [
                    new ConsecOperation(1),
                    new ConsecOperation(9),
                    new ConsecOperation(9),
                    new ConsecOperation(1),
                    new ConsecOperation(9),
                    new ConsecOperation(9)
                ],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                2,
                4,
                [
                    new ConsecOperation(2),
                    new ConsecOperation(2),
                    new ConsecOperation(2),
                    new ConsecOperation(1),
                    new ConsecOperation(2),
                    new ConsecOperation(2),
                    new ConsecOperation(2),
                    new ConsecOperation(2)
                ],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                2,
                5,
                [
                    new ConsecOperation(2),
                    new ConsecOperation(2),
                    new ConsecOperation(2),
                    new ConsecOperation(2),
                    new ConsecOperation(2),
                    new ConsecOperation(2)
                ],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(true)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                3,
                2,
                [
                    new ConsecOperation(3),
                    new ConsecOperation(3),
                    new ConsecOperation(3),
                    new ConsecOperation(1),
                    new ConsecOperation(1),
                    new ConsecOperation(3),
                    new ConsecOperation(3)
                ],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                10,
                3,
                [
                    new ConsecOperation(1),
                    new ConsecOperation(10),
                    new ConsecOperation(10),
                    new ConsecOperation(10),
                    new ConsecOperation(100),
                    new ConsecOperation(10)
                ],
                [
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(true),
                    new ConsecOperation.Result(false),
                    new ConsecOperation.Result(false)
                ])
        ];

        yield return
        [
            new DataStreamScenario(
                1_000_000_000,
                2,
                [new ConsecOperation(1_000_000_000), new ConsecOperation(1_000_000_000), new ConsecOperation(999_999_999)],
                [new ConsecOperation.Result(false), new ConsecOperation.Result(true), new ConsecOperation.Result(false)])
        ];

        yield return
        [
            new DataStreamScenario(
                1,
                2,
                [new ConsecOperation(1_000_000_000), new ConsecOperation(1), new ConsecOperation(1)],
                [new ConsecOperation.Result(false), new ConsecOperation.Result(false), new ConsecOperation.Result(true)])
        ];

        yield return
        [
            new DataStreamScenario(
                6,
                100_000,
                [new ConsecOperation(6), new ConsecOperation(6), new ConsecOperation(6)],
                [new ConsecOperation.Result(false), new ConsecOperation.Result(false), new ConsecOperation.Result(false)])
        ];

        yield return
        [
            new DataStreamScenario(
                1_000_000_000,
                1,
                [new ConsecOperation(999_999_999), new ConsecOperation(1_000_000_000), new ConsecOperation(1)],
                [new ConsecOperation.Result(false), new ConsecOperation.Result(true), new ConsecOperation.Result(false)])
        ];
    }

    public sealed class DataStreamScenario : IScenario<IDataStream>
    {
        public DataStreamScenario(int value, int k, IOperation<IDataStream>[] operations, IOperationResult[] operationResults)
        {
            Value = value;
            K = k;
            Operations = operations;
            OperationResults = operationResults;
        }

        public int Value { get; }

        public int K { get; }

        public IOperation<IDataStream>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    private sealed class ConsecOperation : IOperation<IDataStream>
    {
        private readonly int _num;

        public ConsecOperation(int num)
        {
            _num = num;
        }

        public IOperationResult Execute(IDataStream dataStream)
        {
            var isConsecutive = dataStream.Consec(_num);

            return new Result(isConsecutive);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly bool _isConsecutive;

            public Result(bool isConsecutive)
            {
                _isConsecutive = isConsecutive;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _isConsecutive == other._isConsecutive;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_isConsecutive);
            }
        }
    }
}