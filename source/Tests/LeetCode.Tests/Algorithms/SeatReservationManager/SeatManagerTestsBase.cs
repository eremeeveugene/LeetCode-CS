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

using LeetCode.Algorithms.SeatReservationManager;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.SeatReservationManager;

public abstract class SeatManagerTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void SeatManager_WithMixedOperations_ProcessesOperationsAccordingToSpecification(SeatManagerScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = GetSolution(scenario.N);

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

    protected abstract ISeatManager GetSolution(int n);

    private static IEnumerable<SeatManagerScenario[]> GetScenarios()
    {
        yield return
        [
            new SeatManagerScenario(
                5,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(5)
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    new ReserveOperation.Result(5),
                    VoidOperationResult.Instance
                ])
        ];

        yield return [new SeatManagerScenario(1, [new ReserveOperation()], [new ReserveOperation.Result(1)])];

        yield return
        [
            new SeatManagerScenario(
                1,
                [new ReserveOperation(), new UnreserveOperation(1), new ReserveOperation()],
                [new ReserveOperation.Result(1), VoidOperationResult.Instance, new ReserveOperation.Result(1)])
        ];

        yield return
        [
            new SeatManagerScenario(
                1,
                [
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new UnreserveOperation(1)
                ],
                [
                    new ReserveOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    VoidOperationResult.Instance
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                2,
                [new ReserveOperation(), new ReserveOperation(), new UnreserveOperation(1), new ReserveOperation()],
                [new ReserveOperation.Result(1), new ReserveOperation.Result(2), VoidOperationResult.Instance, new ReserveOperation.Result(1)])
        ];

        yield return
        [
            new SeatManagerScenario(
                2,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(2),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                3,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(3),
                    new UnreserveOperation(1),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                3,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new UnreserveOperation(3),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(2),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(3)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                3,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                4,
                [
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(3)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                4,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(4),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(4)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                5,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new UnreserveOperation(3),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                5,
                [new ReserveOperation(), new ReserveOperation(), new ReserveOperation(), new ReserveOperation(), new ReserveOperation()],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    new ReserveOperation.Result(5)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                5,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(5),
                    new UnreserveOperation(4),
                    new UnreserveOperation(3),
                    new UnreserveOperation(2),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    new ReserveOperation.Result(5),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    new ReserveOperation.Result(5)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                6,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new UnreserveOperation(4),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(4),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(4),
                    new ReserveOperation.Result(5)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                6,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(3),
                    new UnreserveOperation(6),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    new ReserveOperation.Result(5),
                    new ReserveOperation.Result(6),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(3),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(6)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                7,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                8,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(3),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(2),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(5)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                10,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(10),
                    new UnreserveOperation(1),
                    new UnreserveOperation(5),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    new ReserveOperation.Result(5),
                    new ReserveOperation.Result(6),
                    new ReserveOperation.Result(7),
                    new ReserveOperation.Result(8),
                    new ReserveOperation.Result(9),
                    new ReserveOperation.Result(10),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(5),
                    new ReserveOperation.Result(10)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                10,
                [
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new UnreserveOperation(4),
                    new ReserveOperation(),
                    new UnreserveOperation(5),
                    new UnreserveOperation(2),
                    new ReserveOperation(),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(3),
                    new ReserveOperation.Result(4),
                    new ReserveOperation.Result(5),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(4),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(2),
                    new ReserveOperation.Result(5),
                    new ReserveOperation.Result(6)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                100_000,
                [new ReserveOperation(), new ReserveOperation(), new UnreserveOperation(1), new ReserveOperation(), new ReserveOperation()],
                [
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(3)
                ])
        ];

        yield return
        [
            new SeatManagerScenario(
                100_000,
                [
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new UnreserveOperation(1),
                    new ReserveOperation(),
                    new ReserveOperation()
                ],
                [
                    new ReserveOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    VoidOperationResult.Instance,
                    new ReserveOperation.Result(1),
                    new ReserveOperation.Result(2)
                ])
        ];
    }

    public sealed class SeatManagerScenario : IScenario<ISeatManager>
    {
        public SeatManagerScenario(int n, IOperation<ISeatManager>[] operations, IOperationResult[] operationResults)
        {
            N = n;
            Operations = operations;
            OperationResults = operationResults;
        }

        public int N { get; }

        public IOperation<ISeatManager>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    private sealed class ReserveOperation : IOperation<ISeatManager>
    {
        public IOperationResult Execute(ISeatManager seatManager)
        {
            var seatNumber = seatManager.Reserve();

            return new Result(seatNumber);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _seatNumber;

            public Result(int seatNumber)
            {
                _seatNumber = seatNumber;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _seatNumber == other._seatNumber;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_seatNumber);
            }
        }
    }

    private sealed class UnreserveOperation : IOperation<ISeatManager>
    {
        private readonly int _seatNumber;

        public UnreserveOperation(int seatNumber)
        {
            _seatNumber = seatNumber;
        }

        public IOperationResult Execute(ISeatManager seatManager)
        {
            seatManager.Unreserve(_seatNumber);

            return VoidOperationResult.Instance;
        }
    }
}