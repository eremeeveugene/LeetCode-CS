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

using LeetCode.Algorithms.FrequencyTracker;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.FrequencyTracker;

public abstract class FrequencyTrackerTestsBase<T> where T : IFrequencyTracker, new()
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void FrequencyTracker_WithMixedOperations_ProcessesOperationsAccordingToSpecification(IScenario<IFrequencyTracker> scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = new T();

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

    private static IEnumerable<IScenario<IFrequencyTracker>[]> GetScenarios()
    {
        yield return
        [
            new Scenario<IFrequencyTracker>(
                [new AddOperation(3), new AddOperation(3), new HasFrequencyOperation(2)],
                [VoidOperationResult.Instance, VoidOperationResult.Instance, new HasFrequencyOperation.Result(true)])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [new AddOperation(1), new DeleteOneOperation(1), new HasFrequencyOperation(1)],
                [VoidOperationResult.Instance, VoidOperationResult.Instance, new HasFrequencyOperation.Result(false)])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [new HasFrequencyOperation(2), new AddOperation(3), new HasFrequencyOperation(1)],
                [new HasFrequencyOperation.Result(false), VoidOperationResult.Instance, new HasFrequencyOperation.Result(true)])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [new DeleteOneOperation(5), new HasFrequencyOperation(1)],
                [VoidOperationResult.Instance, new HasFrequencyOperation.Result(false)])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [new AddOperation(1), new AddOperation(2), new AddOperation(3), new HasFrequencyOperation(1), new HasFrequencyOperation(2)],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(1),
                    new AddOperation(1),
                    new AddOperation(1),
                    new HasFrequencyOperation(3),
                    new HasFrequencyOperation(1),
                    new HasFrequencyOperation(2)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(1),
                    new AddOperation(1),
                    new AddOperation(2),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(1),
                    new DeleteOneOperation(1),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(5),
                    new DeleteOneOperation(5),
                    new DeleteOneOperation(5),
                    new HasFrequencyOperation(1),
                    new AddOperation(5),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(7),
                    new AddOperation(7),
                    new DeleteOneOperation(7),
                    new DeleteOneOperation(7),
                    new HasFrequencyOperation(1),
                    new HasFrequencyOperation(2)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(1),
                    new AddOperation(2),
                    new AddOperation(2),
                    new AddOperation(3),
                    new AddOperation(3),
                    new AddOperation(3),
                    new HasFrequencyOperation(1),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(3),
                    new HasFrequencyOperation(4)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(1),
                    new AddOperation(1),
                    new AddOperation(2),
                    new AddOperation(2),
                    new DeleteOneOperation(1),
                    new HasFrequencyOperation(2),
                    new DeleteOneOperation(2),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(10),
                    new AddOperation(10),
                    new AddOperation(10),
                    new AddOperation(10),
                    new HasFrequencyOperation(4),
                    new DeleteOneOperation(10),
                    new HasFrequencyOperation(4),
                    new HasFrequencyOperation(3),
                    new DeleteOneOperation(10),
                    new DeleteOneOperation(10),
                    new HasFrequencyOperation(1),
                    new DeleteOneOperation(10),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [new HasFrequencyOperation(1), new HasFrequencyOperation(100000)],
                [new HasFrequencyOperation.Result(false), new HasFrequencyOperation.Result(false)])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(100000),
                    new AddOperation(100000),
                    new HasFrequencyOperation(2),
                    new AddOperation(1),
                    new HasFrequencyOperation(1),
                    new HasFrequencyOperation(2),
                    new DeleteOneOperation(100000),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(3),
                    new AddOperation(3),
                    new AddOperation(4),
                    new AddOperation(4),
                    new DeleteOneOperation(3),
                    new DeleteOneOperation(4),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(1),
                    new AddOperation(2),
                    new AddOperation(3),
                    new DeleteOneOperation(2),
                    new HasFrequencyOperation(1),
                    new DeleteOneOperation(1),
                    new DeleteOneOperation(3),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [new AddOperation(2), new DeleteOneOperation(3), new HasFrequencyOperation(1)],
                [VoidOperationResult.Instance, VoidOperationResult.Instance, new HasFrequencyOperation.Result(true)])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(1),
                    new AddOperation(1),
                    new AddOperation(2),
                    new AddOperation(2),
                    new AddOperation(3),
                    new AddOperation(3),
                    new HasFrequencyOperation(2),
                    new DeleteOneOperation(1),
                    new HasFrequencyOperation(2),
                    new DeleteOneOperation(2),
                    new HasFrequencyOperation(2),
                    new DeleteOneOperation(3),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(6),
                    new AddOperation(6),
                    new AddOperation(6),
                    new DeleteOneOperation(6),
                    new AddOperation(6),
                    new HasFrequencyOperation(3),
                    new HasFrequencyOperation(2)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(1),
                    new AddOperation(2),
                    new AddOperation(1),
                    new AddOperation(3),
                    new AddOperation(1),
                    new AddOperation(2),
                    new HasFrequencyOperation(3),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(1),
                    new DeleteOneOperation(1),
                    new HasFrequencyOperation(3),
                    new HasFrequencyOperation(2)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new DeleteOneOperation(1),
                    new DeleteOneOperation(1),
                    new AddOperation(1),
                    new DeleteOneOperation(1),
                    new DeleteOneOperation(1),
                    new HasFrequencyOperation(1),
                    new AddOperation(1),
                    new AddOperation(1),
                    new DeleteOneOperation(1),
                    new HasFrequencyOperation(1),
                    new HasFrequencyOperation(2)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(false)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(4),
                    new AddOperation(5),
                    new AddOperation(4),
                    new AddOperation(5),
                    new DeleteOneOperation(4),
                    new HasFrequencyOperation(1),
                    new HasFrequencyOperation(2),
                    new DeleteOneOperation(5),
                    new HasFrequencyOperation(2),
                    new HasFrequencyOperation(1)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true)
                ])
        ];

        yield return
        [
            new Scenario<IFrequencyTracker>(
                [
                    new AddOperation(9),
                    new AddOperation(9),
                    new AddOperation(9),
                    new AddOperation(9),
                    new AddOperation(9),
                    new HasFrequencyOperation(5),
                    new HasFrequencyOperation(4),
                    new DeleteOneOperation(9),
                    new HasFrequencyOperation(5),
                    new HasFrequencyOperation(4),
                    new AddOperation(8),
                    new AddOperation(8),
                    new AddOperation(8),
                    new AddOperation(8),
                    new HasFrequencyOperation(4),
                    new DeleteOneOperation(9),
                    new HasFrequencyOperation(4),
                    new DeleteOneOperation(8),
                    new HasFrequencyOperation(4),
                    new HasFrequencyOperation(3)
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    new HasFrequencyOperation.Result(false),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(true),
                    VoidOperationResult.Instance,
                    new HasFrequencyOperation.Result(false),
                    new HasFrequencyOperation.Result(true)
                ])
        ];
    }

    private sealed class AddOperation : IOperation<IFrequencyTracker>
    {
        private readonly int _number;

        public AddOperation(int number)
        {
            _number = number;
        }

        public IOperationResult Execute(IFrequencyTracker frequencyTracker)
        {
            frequencyTracker.Add(_number);

            return VoidOperationResult.Instance;
        }
    }

    private sealed class DeleteOneOperation : IOperation<IFrequencyTracker>
    {
        private readonly int _number;

        public DeleteOneOperation(int number)
        {
            _number = number;
        }

        public IOperationResult Execute(IFrequencyTracker frequencyTracker)
        {
            frequencyTracker.DeleteOne(_number);

            return VoidOperationResult.Instance;
        }
    }

    private sealed class HasFrequencyOperation : IOperation<IFrequencyTracker>
    {
        private readonly int _frequency;

        public HasFrequencyOperation(int frequency)
        {
            _frequency = frequency;
        }

        public IOperationResult Execute(IFrequencyTracker frequencyTracker)
        {
            var hasFrequency = frequencyTracker.HasFrequency(_frequency);

            return new Result(hasFrequency);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly bool _hasFrequency;

            public Result(bool hasFrequency)
            {
                _hasFrequency = hasFrequency;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _hasFrequency == other._hasFrequency;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_hasFrequency);
            }
        }
    }
}