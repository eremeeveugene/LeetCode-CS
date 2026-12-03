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

using LeetCode.Algorithms.StockPriceFluctuation;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.StockPriceFluctuation;

public abstract class StockPriceFluctuationTestsBase<T> where T : IStockPriceFluctuation, new()
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void StockPriceFluctuation_WithMixedOperations_ProcessesOperationsAccordingToSpecification(IScenario<IStockPriceFluctuation> scenario)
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

    private static IEnumerable<IScenario<IStockPriceFluctuation>[]> GetScenarios()
    {
        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 10),
                    new UpdateOperation(2, 5),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new UpdateOperation(1, 3),
                    new MaximumOperation(),
                    new UpdateOperation(4, 2),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(5),
                    new PriceOperation.Result(10),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(5),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(2)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [new UpdateOperation(1, 7), new CurrentOperation(), new MaximumOperation(), new MinimumOperation()],
                [VoidOperationResult.Instance, new PriceOperation.Result(7), new PriceOperation.Result(7), new PriceOperation.Result(7)])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [new UpdateOperation(5, 10), new UpdateOperation(3, 20), new CurrentOperation(), new MaximumOperation(), new MinimumOperation()],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(10),
                    new PriceOperation.Result(20),
                    new PriceOperation.Result(10)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 4),
                    new UpdateOperation(2, 8),
                    new UpdateOperation(2, 1),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(1),
                    new PriceOperation.Result(4),
                    new PriceOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(3, 5),
                    new UpdateOperation(3, 9),
                    new UpdateOperation(3, 2),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(2),
                    new PriceOperation.Result(2),
                    new PriceOperation.Result(2)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 5),
                    new UpdateOperation(2, 5),
                    new UpdateOperation(3, 5),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new UpdateOperation(2, 1),
                    new MinimumOperation(),
                    new MaximumOperation(),
                    new CurrentOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(5),
                    new PriceOperation.Result(5),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(1),
                    new PriceOperation.Result(5),
                    new PriceOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [new UpdateOperation(1, 6), new UpdateOperation(1, 6), new CurrentOperation(), new MaximumOperation(), new MinimumOperation()],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(6),
                    new PriceOperation.Result(6),
                    new PriceOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1000000000, 1000000000),
                    new UpdateOperation(1, 1),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(1000000000),
                    new PriceOperation.Result(1000000000),
                    new PriceOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 100),
                    new UpdateOperation(2, 50),
                    new UpdateOperation(3, 75),
                    new MaximumOperation(),
                    new UpdateOperation(1, 10),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new CurrentOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(100),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(75),
                    new PriceOperation.Result(10),
                    new PriceOperation.Result(75)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 1),
                    new UpdateOperation(2, 50),
                    new UpdateOperation(3, 30),
                    new MinimumOperation(),
                    new UpdateOperation(1, 40),
                    new MinimumOperation(),
                    new MaximumOperation(),
                    new CurrentOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(1),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(30),
                    new PriceOperation.Result(50),
                    new PriceOperation.Result(30)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 1),
                    new UpdateOperation(2, 2),
                    new UpdateOperation(3, 3),
                    new UpdateOperation(4, 4),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(4),
                    new PriceOperation.Result(4),
                    new PriceOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(4, 1),
                    new UpdateOperation(3, 2),
                    new UpdateOperation(2, 3),
                    new UpdateOperation(1, 4),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(1),
                    new PriceOperation.Result(4),
                    new PriceOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 10),
                    new CurrentOperation(),
                    new UpdateOperation(2, 20),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new UpdateOperation(3, 15),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(10),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(20),
                    new PriceOperation.Result(20),
                    new PriceOperation.Result(10),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(15),
                    new PriceOperation.Result(20),
                    new PriceOperation.Result(10)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(10, 3),
                    new UpdateOperation(5, 8),
                    new UpdateOperation(5, 1),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(3),
                    new PriceOperation.Result(3),
                    new PriceOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 7),
                    new UpdateOperation(2, 7),
                    new UpdateOperation(1, 3),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new UpdateOperation(2, 2),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new CurrentOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(7),
                    new PriceOperation.Result(3),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(3),
                    new PriceOperation.Result(2),
                    new PriceOperation.Result(2)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 5),
                    new UpdateOperation(2, 9),
                    new UpdateOperation(3, 1),
                    new UpdateOperation(1, 4),
                    new UpdateOperation(2, 4),
                    new UpdateOperation(3, 4),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new CurrentOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(4),
                    new PriceOperation.Result(4),
                    new PriceOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 10),
                    new UpdateOperation(2, 20),
                    new UpdateOperation(2, 30),
                    new MaximumOperation(),
                    new UpdateOperation(2, 5),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new CurrentOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(30),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(10),
                    new PriceOperation.Result(5),
                    new PriceOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(100, 50),
                    new UpdateOperation(1, 60),
                    new UpdateOperation(50, 40),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new UpdateOperation(200, 45),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(50),
                    new PriceOperation.Result(60),
                    new PriceOperation.Result(40),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(45),
                    new PriceOperation.Result(60),
                    new PriceOperation.Result(40)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(38, 2308),
                    new MaximumOperation(),
                    new UpdateOperation(47, 7876),
                    new MaximumOperation(),
                    new MaximumOperation(),
                    new UpdateOperation(58, 1866),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new CurrentOperation(),
                    new UpdateOperation(47, 1000),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(2308),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(7876),
                    new PriceOperation.Result(7876),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(7876),
                    new PriceOperation.Result(1866),
                    new PriceOperation.Result(1866),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(2308),
                    new PriceOperation.Result(1000)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 2),
                    new UpdateOperation(2, 2),
                    new UpdateOperation(3, 8),
                    new UpdateOperation(1, 9),
                    new MinimumOperation(),
                    new MaximumOperation(),
                    new UpdateOperation(2, 10),
                    new MinimumOperation(),
                    new MaximumOperation(),
                    new CurrentOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(2),
                    new PriceOperation.Result(9),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(8),
                    new PriceOperation.Result(10),
                    new PriceOperation.Result(8)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(1, 500),
                    new UpdateOperation(2, 400),
                    new UpdateOperation(3, 300),
                    new CurrentOperation(),
                    new UpdateOperation(4, 600),
                    new CurrentOperation(),
                    new MaximumOperation(),
                    new MinimumOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(300),
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(600),
                    new PriceOperation.Result(600),
                    new PriceOperation.Result(300)
                ])
        ];

        yield return
        [
            new Scenario<IStockPriceFluctuation>(
                [
                    new UpdateOperation(7, 1),
                    new UpdateOperation(7, 1000000000),
                    new UpdateOperation(6, 1),
                    new MaximumOperation(),
                    new MinimumOperation(),
                    new CurrentOperation()
                ],
                [
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    VoidOperationResult.Instance,
                    new PriceOperation.Result(1000000000),
                    new PriceOperation.Result(1),
                    new PriceOperation.Result(1000000000)
                ])
        ];
    }

    private sealed class UpdateOperation : IOperation<IStockPriceFluctuation>
    {
        private readonly int _price;
        private readonly int _timestamp;

        public UpdateOperation(int timestamp, int price)
        {
            _timestamp = timestamp;
            _price = price;
        }

        public IOperationResult Execute(IStockPriceFluctuation stockPriceFluctuation)
        {
            stockPriceFluctuation.Update(_timestamp, _price);

            return VoidOperationResult.Instance;
        }
    }

    private abstract class PriceOperation : IOperation<IStockPriceFluctuation>
    {
        public abstract IOperationResult Execute(IStockPriceFluctuation stockPriceFluctuation);

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _price;

            public Result(int price)
            {
                _price = price;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _price == other._price;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_price);
            }
        }
    }

    private sealed class CurrentOperation : PriceOperation
    {
        public override IOperationResult Execute(IStockPriceFluctuation stockPriceFluctuation)
        {
            var price = stockPriceFluctuation.Current();

            return new Result(price);
        }
    }

    private sealed class MaximumOperation : PriceOperation
    {
        public override IOperationResult Execute(IStockPriceFluctuation stockPriceFluctuation)
        {
            var price = stockPriceFluctuation.Maximum();

            return new Result(price);
        }
    }

    private sealed class MinimumOperation : PriceOperation
    {
        public override IOperationResult Execute(IStockPriceFluctuation stockPriceFluctuation)
        {
            var price = stockPriceFluctuation.Minimum();

            return new Result(price);
        }
    }
}