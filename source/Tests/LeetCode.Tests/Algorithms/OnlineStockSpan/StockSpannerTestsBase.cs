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

using LeetCode.Algorithms.OnlineStockSpan;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.OnlineStockSpan;

public abstract class StockSpannerTestsBase<T> where T : IStockSpanner, new()
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void StockSpanner_WithPrices_ReturnsSpans(IScenario<IStockSpanner> scenario)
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

    private static IEnumerable<IScenario<IStockSpanner>[]> GetScenarios()
    {
        yield return
        [
            new Scenario<IStockSpanner>(
                [
                    new NextOperation(100),
                    new NextOperation(80),
                    new NextOperation(60),
                    new NextOperation(70),
                    new NextOperation(60),
                    new NextOperation(75),
                    new NextOperation(85)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(1),
                    new NextOperation.Result(4),
                    new NextOperation.Result(6)
                ])
        ];

        yield return [new Scenario<IStockSpanner>([new NextOperation(5)], [new NextOperation.Result(1)])];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(1), new NextOperation(2), new NextOperation(3), new NextOperation(4), new NextOperation(5)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(4),
                    new NextOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(5), new NextOperation(4), new NextOperation(3), new NextOperation(2), new NextOperation(1)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(7), new NextOperation(7), new NextOperation(7), new NextOperation(7)],
                [new NextOperation.Result(1), new NextOperation.Result(2), new NextOperation.Result(3), new NextOperation.Result(4)])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(31), new NextOperation(41), new NextOperation(48), new NextOperation(59), new NextOperation(79)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(4),
                    new NextOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [
                    new NextOperation(28),
                    new NextOperation(14),
                    new NextOperation(28),
                    new NextOperation(35),
                    new NextOperation(46),
                    new NextOperation(53),
                    new NextOperation(66),
                    new NextOperation(80),
                    new NextOperation(87),
                    new NextOperation(88)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(3),
                    new NextOperation.Result(4),
                    new NextOperation.Result(5),
                    new NextOperation.Result(6),
                    new NextOperation.Result(7),
                    new NextOperation.Result(8),
                    new NextOperation.Result(9),
                    new NextOperation.Result(10)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(10), new NextOperation(20), new NextOperation(10), new NextOperation(20)],
                [new NextOperation.Result(1), new NextOperation.Result(2), new NextOperation.Result(1), new NextOperation.Result(4)])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(3), new NextOperation(1), new NextOperation(2), new NextOperation(5)],
                [new NextOperation.Result(1), new NextOperation.Result(1), new NextOperation.Result(2), new NextOperation.Result(4)])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [
                    new NextOperation(9),
                    new NextOperation(10),
                    new NextOperation(11),
                    new NextOperation(1),
                    new NextOperation(2),
                    new NextOperation(3),
                    new NextOperation(12)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(7)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(100000), new NextOperation(1), new NextOperation(100000)],
                [new NextOperation.Result(1), new NextOperation.Result(1), new NextOperation.Result(3)])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(2), new NextOperation(1), new NextOperation(2), new NextOperation(1), new NextOperation(2)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(3),
                    new NextOperation.Result(1),
                    new NextOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(6), new NextOperation(5), new NextOperation(4), new NextOperation(5), new NextOperation(6)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(3),
                    new NextOperation.Result(5)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [
                    new NextOperation(50),
                    new NextOperation(40),
                    new NextOperation(30),
                    new NextOperation(20),
                    new NextOperation(10),
                    new NextOperation(60)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(1), new NextOperation(1), new NextOperation(2), new NextOperation(2), new NextOperation(1)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(4),
                    new NextOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(8), new NextOperation(3), new NextOperation(6), new NextOperation(2), new NextOperation(7)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(1),
                    new NextOperation.Result(4)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(4), new NextOperation(9), new NextOperation(2), new NextOperation(9), new NextOperation(4)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(1),
                    new NextOperation.Result(4),
                    new NextOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [
                    new NextOperation(20),
                    new NextOperation(10),
                    new NextOperation(15),
                    new NextOperation(12),
                    new NextOperation(18),
                    new NextOperation(25)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(1),
                    new NextOperation.Result(4),
                    new NextOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [
                    new NextOperation(1), new NextOperation(3), new NextOperation(2), new NextOperation(4), new NextOperation(3), new NextOperation(5)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(1),
                    new NextOperation.Result(4),
                    new NextOperation.Result(1),
                    new NextOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(10), new NextOperation(10), new NextOperation(9), new NextOperation(10)],
                [new NextOperation.Result(1), new NextOperation.Result(2), new NextOperation.Result(1), new NextOperation.Result(4)])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [
                    new NextOperation(5), new NextOperation(3), new NextOperation(5), new NextOperation(3), new NextOperation(5), new NextOperation(3)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(3),
                    new NextOperation.Result(1),
                    new NextOperation.Result(5),
                    new NextOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(1), new NextOperation(100000), new NextOperation(1), new NextOperation(100000), new NextOperation(1)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(1),
                    new NextOperation.Result(4),
                    new NextOperation.Result(1)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [
                    new NextOperation(60),
                    new NextOperation(70),
                    new NextOperation(80),
                    new NextOperation(75),
                    new NextOperation(65),
                    new NextOperation(90)
                ],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(3),
                    new NextOperation.Result(1),
                    new NextOperation.Result(1),
                    new NextOperation.Result(6)
                ])
        ];

        yield return
        [
            new Scenario<IStockSpanner>(
                [new NextOperation(2), new NextOperation(2), new NextOperation(1), new NextOperation(1), new NextOperation(2)],
                [
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(1),
                    new NextOperation.Result(2),
                    new NextOperation.Result(5)
                ])
        ];
    }

    private sealed class NextOperation : IOperation<IStockSpanner>
    {
        private readonly int _price;

        public NextOperation(int price)
        {
            _price = price;
        }

        public IOperationResult Execute(IStockSpanner stockSpanner)
        {
            var span = stockSpanner.Next(_price);

            return new Result(span);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private readonly int _span;

            public Result(int span)
            {
                _span = span;
            }

            public bool Equals(Result? other)
            {
                return other is not null && _span == other._span;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_span);
            }
        }
    }
}