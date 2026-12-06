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

using LeetCode.Algorithms.RangeFrequencyQueries;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.RangeFrequencyQueries;

public abstract class RangeFrequencyQueriesTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void RangeFrequencyQueries_WithMixedOperations_ProcessesOperationsAccordingToSpecification(RangeFrequencyQueriesScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = CreateSolution(scenario.Arr);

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

    protected abstract IRangeFrequencyQueries CreateSolution(int[] arr);

    private static IEnumerable<RangeFrequencyQueriesScenario[]> GetScenarios()
    {
        yield return
        [
            new RangeFrequencyQueriesScenario(
                [12, 33, 4, 56, 22, 2, 34, 33, 22, 12, 34, 56],
                [new QueryOperation(1, 2, 4), new QueryOperation(0, 11, 33)],
                [new QueryOperation.Result(1), new QueryOperation.Result(2)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [12, 33, 4, 56, 22, 2, 34, 33, 22, 12, 34, 56],
                [
                    new QueryOperation(0, 11, 12),
                    new QueryOperation(0, 8, 12),
                    new QueryOperation(3, 11, 56),
                    new QueryOperation(4, 10, 56),
                    new QueryOperation(0, 11, 100),
                    new QueryOperation(5, 5, 2),
                    new QueryOperation(6, 10, 34),
                    new QueryOperation(7, 10, 34)
                ],
                [
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(1)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [1],
                [new QueryOperation(0, 0, 1), new QueryOperation(0, 0, 2)],
                [new QueryOperation.Result(1), new QueryOperation.Result(0)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [5, 5, 5, 5, 5],
                [new QueryOperation(0, 4, 5), new QueryOperation(1, 3, 5), new QueryOperation(2, 2, 5), new QueryOperation(0, 4, 4)],
                [new QueryOperation.Result(5), new QueryOperation.Result(3), new QueryOperation.Result(1), new QueryOperation.Result(0)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [1, 2, 3, 4, 5],
                [new QueryOperation(0, 4, 3), new QueryOperation(0, 1, 3), new QueryOperation(3, 4, 3), new QueryOperation(2, 2, 3)],
                [new QueryOperation.Result(1), new QueryOperation.Result(0), new QueryOperation.Result(0), new QueryOperation.Result(1)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [1, 2, 1, 2, 1, 2],
                [
                    new QueryOperation(0, 5, 1),
                    new QueryOperation(0, 5, 2),
                    new QueryOperation(1, 4, 1),
                    new QueryOperation(1, 4, 2),
                    new QueryOperation(5, 5, 1),
                    new QueryOperation(5, 5, 2)
                ],
                [
                    new QueryOperation.Result(3),
                    new QueryOperation.Result(3),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [10000, 1, 10000],
                [new QueryOperation(0, 2, 10000), new QueryOperation(1, 1, 10000), new QueryOperation(0, 1, 1)],
                [new QueryOperation.Result(2), new QueryOperation.Result(0), new QueryOperation.Result(1)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [3, 1, 3, 3, 2, 3],
                [
                    new QueryOperation(0, 0, 3),
                    new QueryOperation(1, 1, 3),
                    new QueryOperation(1, 4, 3),
                    new QueryOperation(4, 5, 3),
                    new QueryOperation(0, 5, 3),
                    new QueryOperation(0, 5, 2),
                    new QueryOperation(0, 3, 2)
                ],
                [
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(4),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [7, 8, 9],
                [new QueryOperation(0, 2, 6), new QueryOperation(0, 2, 10), new QueryOperation(1, 2, 8)],
                [new QueryOperation.Result(0), new QueryOperation.Result(0), new QueryOperation.Result(1)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [4, 4, 4, 1, 1],
                [
                    new QueryOperation(3, 4, 4),
                    new QueryOperation(0, 2, 1),
                    new QueryOperation(2, 3, 4),
                    new QueryOperation(2, 3, 1),
                    new QueryOperation(0, 4, 1)
                ],
                [
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(2)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [2, 2, 3, 3, 3, 2],
                [
                    new QueryOperation(0, 1, 2),
                    new QueryOperation(1, 5, 2),
                    new QueryOperation(2, 4, 2),
                    new QueryOperation(2, 4, 3),
                    new QueryOperation(0, 5, 3),
                    new QueryOperation(5, 5, 3)
                ],
                [
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(3),
                    new QueryOperation.Result(3),
                    new QueryOperation.Result(0)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [1, 1, 2, 2, 3, 3, 4, 4],
                [
                    new QueryOperation(0, 7, 4),
                    new QueryOperation(6, 6, 4),
                    new QueryOperation(5, 6, 3),
                    new QueryOperation(5, 6, 4),
                    new QueryOperation(0, 3, 3),
                    new QueryOperation(2, 5, 2)
                ],
                [
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(2)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [9, 8, 7, 6, 5, 4, 3, 2, 1],
                [
                    new QueryOperation(0, 8, 1),
                    new QueryOperation(0, 7, 1),
                    new QueryOperation(0, 0, 9),
                    new QueryOperation(1, 8, 9),
                    new QueryOperation(4, 4, 5)
                ],
                [
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [6, 6],
                [new QueryOperation(0, 0, 6), new QueryOperation(1, 1, 6), new QueryOperation(0, 1, 6)],
                [new QueryOperation.Result(1), new QueryOperation.Result(1), new QueryOperation.Result(2)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [1, 3, 1, 3, 1, 3, 1],
                [
                    new QueryOperation(0, 6, 1),
                    new QueryOperation(1, 5, 1),
                    new QueryOperation(1, 5, 3),
                    new QueryOperation(2, 2, 3),
                    new QueryOperation(6, 6, 1),
                    new QueryOperation(3, 6, 3)
                ],
                [
                    new QueryOperation.Result(4),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(3),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(2)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [5, 1, 5],
                [new QueryOperation(0, 2, 5), new QueryOperation(0, 2, 5), new QueryOperation(0, 2, 1)],
                [new QueryOperation.Result(2), new QueryOperation.Result(2), new QueryOperation.Result(1)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [1, 2, 3, 4, 5, 6, 7, 8, 9, 10],
                [
                    new QueryOperation(0, 9, 10),
                    new QueryOperation(0, 8, 10),
                    new QueryOperation(4, 6, 5),
                    new QueryOperation(4, 6, 4),
                    new QueryOperation(9, 9, 10)
                ],
                [
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [8, 8, 8, 8, 8, 8, 8, 8, 8, 8],
                [new QueryOperation(0, 9, 8), new QueryOperation(3, 6, 8), new QueryOperation(9, 9, 8), new QueryOperation(0, 9, 7)],
                [new QueryOperation.Result(10), new QueryOperation.Result(4), new QueryOperation.Result(1), new QueryOperation.Result(0)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [4, 2, 4, 2, 2, 4, 2],
                [
                    new QueryOperation(0, 6, 2),
                    new QueryOperation(0, 6, 4),
                    new QueryOperation(2, 5, 2),
                    new QueryOperation(2, 5, 4),
                    new QueryOperation(3, 4, 4),
                    new QueryOperation(6, 6, 2)
                ],
                [
                    new QueryOperation.Result(4),
                    new QueryOperation.Result(3),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [1, 2, 3],
                [
                    new QueryOperation(0, 0, 1),
                    new QueryOperation(1, 1, 2),
                    new QueryOperation(2, 2, 3),
                    new QueryOperation(0, 0, 2),
                    new QueryOperation(1, 1, 3),
                    new QueryOperation(2, 2, 1)
                ],
                [
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(0)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [10, 20, 10, 30, 10, 20, 40],
                [
                    new QueryOperation(0, 6, 10),
                    new QueryOperation(3, 6, 10),
                    new QueryOperation(0, 6, 20),
                    new QueryOperation(2, 4, 20),
                    new QueryOperation(3, 3, 30),
                    new QueryOperation(0, 5, 40),
                    new QueryOperation(6, 6, 40)
                ],
                [
                    new QueryOperation.Result(3),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [1, 1, 1, 2, 1, 1],
                [
                    new QueryOperation(2, 4, 1),
                    new QueryOperation(3, 3, 1),
                    new QueryOperation(3, 3, 2),
                    new QueryOperation(0, 5, 1),
                    new QueryOperation(4, 5, 2)
                ],
                [
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(5),
                    new QueryOperation.Result(0)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [3, 3, 3, 3, 3, 7, 3],
                [new QueryOperation(0, 4, 7), new QueryOperation(5, 6, 7), new QueryOperation(5, 6, 3), new QueryOperation(0, 6, 3)],
                [new QueryOperation.Result(0), new QueryOperation.Result(1), new QueryOperation.Result(1), new QueryOperation.Result(6)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                CreateFilledArray(3, 64),
                [new QueryOperation(0, 63, 3), new QueryOperation(63, 63, 3), new QueryOperation(0, 62, 3)],
                [new QueryOperation.Result(64), new QueryOperation.Result(1), new QueryOperation.Result(63)])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [.. CreateFilledArray(4, 64), .. CreateFilledArray(6, 64)],
                [
                    new QueryOperation(0, 127, 6),
                    new QueryOperation(64, 64, 6),
                    new QueryOperation(63, 64, 4),
                    new QueryOperation(63, 64, 6),
                    new QueryOperation(0, 127, 4)
                ],
                [
                    new QueryOperation.Result(64),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(64)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [.. CreateFilledArray(1, 64), .. CreateFilledArray(2, 64), .. CreateFilledArray(1, 64)],
                [
                    new QueryOperation(0, 191, 1),
                    new QueryOperation(0, 191, 2),
                    new QueryOperation(64, 127, 1),
                    new QueryOperation(63, 128, 1),
                    new QueryOperation(60, 130, 2),
                    new QueryOperation(100, 191, 1),
                    new QueryOperation(0, 63, 2),
                    new QueryOperation(130, 191, 2)
                ],
                [
                    new QueryOperation.Result(128),
                    new QueryOperation.Result(64),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(64),
                    new QueryOperation.Result(64),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(0)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [.. CreateFilledArray(5, 100), 7],
                [
                    new QueryOperation(0, 100, 7),
                    new QueryOperation(0, 99, 7),
                    new QueryOperation(100, 100, 7),
                    new QueryOperation(0, 100, 5),
                    new QueryOperation(50, 100, 5),
                    new QueryOperation(99, 100, 5)
                ],
                [
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(100),
                    new QueryOperation.Result(50),
                    new QueryOperation.Result(1)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [.. CreateFilledArray(1, 200), 9, .. CreateFilledArray(1, 200), 9, .. CreateFilledArray(1, 200)],
                [
                    new QueryOperation(0, 601, 9),
                    new QueryOperation(0, 200, 9),
                    new QueryOperation(0, 199, 9),
                    new QueryOperation(201, 400, 9),
                    new QueryOperation(201, 401, 9),
                    new QueryOperation(402, 601, 9),
                    new QueryOperation(0, 601, 1),
                    new QueryOperation(200, 401, 1)
                ],
                [
                    new QueryOperation.Result(2),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(600),
                    new QueryOperation.Result(200)
                ])
        ];

        yield return
        [
            new RangeFrequencyQueriesScenario(
                [.. CreateFilledArray(1, 4096), .. CreateFilledArray(2, 4096), .. CreateFilledArray(1, 100)],
                [
                    new QueryOperation(0, 8291, 1),
                    new QueryOperation(0, 8291, 2),
                    new QueryOperation(4096, 8191, 1),
                    new QueryOperation(4000, 8200, 1),
                    new QueryOperation(4000, 8200, 2),
                    new QueryOperation(8192, 8291, 2),
                    new QueryOperation(8192, 8291, 1),
                    new QueryOperation(4095, 4096, 1),
                    new QueryOperation(4095, 4096, 2)
                ],
                [
                    new QueryOperation.Result(4196),
                    new QueryOperation.Result(4096),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(105),
                    new QueryOperation.Result(4096),
                    new QueryOperation.Result(0),
                    new QueryOperation.Result(100),
                    new QueryOperation.Result(1),
                    new QueryOperation.Result(1)
                ])
        ];
    }

    private static int[] CreateFilledArray(int value, int length)
    {
        var result = new int[length];

        Array.Fill(result, value);

        return result;
    }

    public sealed class RangeFrequencyQueriesScenario : IScenario<IRangeFrequencyQueries>
    {
        public RangeFrequencyQueriesScenario(int[] arr, IOperation<IRangeFrequencyQueries>[] operations, IOperationResult[] operationResults)
        {
            Arr = arr;
            Operations = operations;
            OperationResults = operationResults;
        }

        public int[] Arr { get; }

        public IOperation<IRangeFrequencyQueries>[] Operations { get; }
        public IOperationResult[] OperationResults { get; }
    }

    private sealed class QueryOperation : IOperation<IRangeFrequencyQueries>
    {
        private readonly int _left;
        private readonly int _right;
        private readonly int _value;

        public QueryOperation(int left, int right, int value)
        {
            _left = left;
            _right = right;
            _value = value;
        }

        public IOperationResult Execute(IRangeFrequencyQueries rangeFrequencyQueries)
        {
            var frequency = rangeFrequencyQueries.Query(_left, _right, _value);

            return new Result(frequency);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _frequency;

            public Result(int frequency)
            {
                _frequency = frequency;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _frequency == other._frequency;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_frequency);
            }

            public override string ToString()
            {
                return $"{nameof(QueryOperation)}({_frequency})";
            }
        }
    }
}