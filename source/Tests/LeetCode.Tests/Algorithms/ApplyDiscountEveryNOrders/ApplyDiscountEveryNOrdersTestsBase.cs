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

using LeetCode.Algorithms.ApplyDiscountEveryNOrders;
using LeetCode.Tests.Base.Scenarios;

namespace LeetCode.Tests.Algorithms.ApplyDiscountEveryNOrders;

public abstract class ApplyDiscountEveryNOrdersTestsBase
{
    [TestMethod]
    [DynamicData(nameof(GetScenarios))]
    public void ApplyDiscountEveryNOrders_WithMixedOperations_ProcessesOperationsAccordingToSpecification(CashierScenario scenario)
    {
        // Arrange
        var expectedResult = scenario.OperationResults;

        var solution = GetSolution(scenario.N, scenario.Discount, scenario.Products, scenario.Prices);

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

    protected abstract IApplyDiscountEveryNOrders GetSolution(int n, int discount, int[] products, int[] prices);

    private static IEnumerable<CashierScenario[]> GetScenarios()
    {
        yield return
        [
            new CashierScenario(
                3,
                50,
                [1, 2, 3, 4, 5, 6, 7],
                [100, 200, 300, 400, 300, 200, 100],
                [
                    new GetBillOperation([1, 2], [1, 2]),
                    new GetBillOperation([3, 7], [10, 10]),
                    new GetBillOperation([1, 2, 3, 4, 5, 6, 7], [1, 1, 1, 1, 1, 1, 1]),
                    new GetBillOperation([4], [10]),
                    new GetBillOperation([7, 3], [10, 10]),
                    new GetBillOperation([7, 5, 3, 1, 6, 4, 2], [10, 10, 10, 9, 9, 9, 7]),
                    new GetBillOperation([2, 3, 5], [5, 3, 2])
                ],
                [
                    new GetBillOperation.Result(500.0),
                    new GetBillOperation.Result(4000.0),
                    new GetBillOperation.Result(800.0),
                    new GetBillOperation.Result(4000.0),
                    new GetBillOperation.Result(4000.0),
                    new GetBillOperation.Result(7350.0),
                    new GetBillOperation.Result(2500.0)
                ])
        ];

        yield return
        [
            new CashierScenario(
                1,
                0,
                [1],
                [10],
                [new GetBillOperation([1], [1]), new GetBillOperation([1], [5])],
                [new GetBillOperation.Result(10.0), new GetBillOperation.Result(50.0)])
        ];

        yield return
        [
            new CashierScenario(
                1,
                100,
                [1, 2],
                [5, 7],
                [new GetBillOperation([1, 2], [1, 1]), new GetBillOperation([2], [3])],
                [new GetBillOperation.Result(0.0), new GetBillOperation.Result(0.0)])
        ];

        yield return [new CashierScenario(1, 10, [1], [1000], [new GetBillOperation([1], [1000])], [new GetBillOperation.Result(900000.0)])];

        yield return
        [
            new CashierScenario(
                2,
                25,
                [1, 2],
                [40, 60],
                [
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([2], [2]),
                    new GetBillOperation([1, 2], [1, 1]),
                    new GetBillOperation([1], [3])
                ],
                [
                    new GetBillOperation.Result(40.0),
                    new GetBillOperation.Result(90.0),
                    new GetBillOperation.Result(100.0),
                    new GetBillOperation.Result(90.0)
                ])
        ];

        yield return
        [
            new CashierScenario(
                5,
                20,
                [3],
                [50],
                [
                    new GetBillOperation([3], [1]),
                    new GetBillOperation([3], [1]),
                    new GetBillOperation([3], [1]),
                    new GetBillOperation([3], [1]),
                    new GetBillOperation([3], [2])
                ],
                [
                    new GetBillOperation.Result(50.0),
                    new GetBillOperation.Result(50.0),
                    new GetBillOperation.Result(50.0),
                    new GetBillOperation.Result(50.0),
                    new GetBillOperation.Result(80.0)
                ])
        ];

        yield return
        [
            new CashierScenario(
                4,
                30,
                [10, 20, 30],
                [7, 11, 13],
                [new GetBillOperation([10], [1]), new GetBillOperation([20, 30], [2, 3]), new GetBillOperation([10, 20, 30], [1, 1, 1])],
                [new GetBillOperation.Result(7.0), new GetBillOperation.Result(61.0), new GetBillOperation.Result(31.0)])
        ];

        yield return
        [
            new CashierScenario(
                3,
                33,
                [1],
                [1],
                [
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [100])
                ],
                [
                    new GetBillOperation.Result(1.0),
                    new GetBillOperation.Result(1.0),
                    new GetBillOperation.Result(0.67),
                    new GetBillOperation.Result(1.0),
                    new GetBillOperation.Result(1.0),
                    new GetBillOperation.Result(67.0)
                ])
        ];

        yield return
        [
            new CashierScenario(
                2,
                1,
                [200],
                [1000],
                [new GetBillOperation([200], [1000]), new GetBillOperation([200], [1000])],
                [new GetBillOperation.Result(1000000.0), new GetBillOperation.Result(990000.0)])
        ];

        yield return
        [
            new CashierScenario(
                10000,
                50,
                [1],
                [1],
                [new GetBillOperation([1], [1]), new GetBillOperation([1], [1]), new GetBillOperation([1], [1])],
                [new GetBillOperation.Result(1.0), new GetBillOperation.Result(1.0), new GetBillOperation.Result(1.0)])
        ];

        yield return
        [
            new CashierScenario(
                1,
                15,
                [5, 6],
                [3, 7],
                [new GetBillOperation([5, 6], [3, 4]), new GetBillOperation([6], [1])],
                [new GetBillOperation.Result(31.45), new GetBillOperation.Result(5.95)])
        ];

        yield return
        [
            new CashierScenario(
                2,
                99,
                [1, 2, 3],
                [1, 2, 3],
                [
                    new GetBillOperation([3], [1]),
                    new GetBillOperation([1, 2, 3], [1, 1, 1]),
                    new GetBillOperation([2], [5]),
                    new GetBillOperation([3], [3])
                ],
                [
                    new GetBillOperation.Result(3.0),
                    new GetBillOperation.Result(0.06),
                    new GetBillOperation.Result(10.0),
                    new GetBillOperation.Result(0.09)
                ])
        ];

        yield return
        [
            new CashierScenario(
                2,
                40,
                [9, 4, 7],
                [5, 10, 15],
                [new GetBillOperation([7, 9], [2, 4]), new GetBillOperation([4, 7, 9], [1, 1, 1])],
                [new GetBillOperation.Result(50.0), new GetBillOperation.Result(18.0)])
        ];

        yield return
        [
            new CashierScenario(
                3,
                0,
                [1, 2],
                [3, 4],
                [new GetBillOperation([1], [1]), new GetBillOperation([2], [1]), new GetBillOperation([1, 2], [2, 2])],
                [new GetBillOperation.Result(3.0), new GetBillOperation.Result(4.0), new GetBillOperation.Result(14.0)])
        ];

        yield return
        [
            new CashierScenario(
                3,
                100,
                [1],
                [100],
                [
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([1], [1])
                ],
                [
                    new GetBillOperation.Result(100.0),
                    new GetBillOperation.Result(100.0),
                    new GetBillOperation.Result(0.0),
                    new GetBillOperation.Result(100.0),
                    new GetBillOperation.Result(100.0),
                    new GetBillOperation.Result(0.0)
                ])
        ];

        yield return
        [
            new CashierScenario(
                4,
                75,
                [1, 2, 3, 4],
                [1000, 999, 998, 997],
                [new GetBillOperation([1], [1]), new GetBillOperation([2], [1]), new GetBillOperation([3], [1]), new GetBillOperation([4], [1])],
                [
                    new GetBillOperation.Result(1000.0),
                    new GetBillOperation.Result(999.0),
                    new GetBillOperation.Result(998.0),
                    new GetBillOperation.Result(249.25)
                ])
        ];

        yield return
        [
            new CashierScenario(
                2,
                50,
                [150, 200],
                [1000, 1000],
                [new GetBillOperation([150, 200], [1000, 1000]), new GetBillOperation([150, 200], [1000, 1000])],
                [new GetBillOperation.Result(2000000.0), new GetBillOperation.Result(1000000.0)])
        ];

        yield return
        [
            new CashierScenario(
                1,
                37,
                [8],
                [3],
                [new GetBillOperation([8], [1]), new GetBillOperation([8], [7])],
                [new GetBillOperation.Result(1.89), new GetBillOperation.Result(13.23)])
        ];

        yield return
        [
            new CashierScenario(
                3,
                10,
                [1, 2, 3],
                [11, 22, 33],
                [
                    new GetBillOperation([1, 2, 3], [1, 2, 3]),
                    new GetBillOperation([2], [10]),
                    new GetBillOperation([3, 1], [1, 1]),
                    new GetBillOperation([1], [1]),
                    new GetBillOperation([2], [1]),
                    new GetBillOperation([3], [1])
                ],
                [
                    new GetBillOperation.Result(154.0),
                    new GetBillOperation.Result(220.0),
                    new GetBillOperation.Result(39.6),
                    new GetBillOperation.Result(11.0),
                    new GetBillOperation.Result(22.0),
                    new GetBillOperation.Result(29.7)
                ])
        ];

        yield return
        [
            new CashierScenario(
                2,
                5,
                [100],
                [123],
                [
                    new GetBillOperation([100], [1]),
                    new GetBillOperation([100], [1]),
                    new GetBillOperation([100], [2]),
                    new GetBillOperation([100], [2])
                ],
                [
                    new GetBillOperation.Result(123.0),
                    new GetBillOperation.Result(116.85),
                    new GetBillOperation.Result(246.0),
                    new GetBillOperation.Result(233.7)
                ])
        ];

        yield return
        [
            new CashierScenario(
                6,
                60,
                [1, 2],
                [2, 5],
                [
                    new GetBillOperation([1, 2], [1, 1]),
                    new GetBillOperation([1, 2], [1, 1]),
                    new GetBillOperation([1, 2], [1, 1]),
                    new GetBillOperation([1, 2], [1, 1]),
                    new GetBillOperation([1, 2], [1, 1]),
                    new GetBillOperation([1, 2], [1, 1]),
                    new GetBillOperation([1, 2], [1, 1])
                ],
                [
                    new GetBillOperation.Result(7.0),
                    new GetBillOperation.Result(7.0),
                    new GetBillOperation.Result(7.0),
                    new GetBillOperation.Result(7.0),
                    new GetBillOperation.Result(7.0),
                    new GetBillOperation.Result(2.8),
                    new GetBillOperation.Result(7.0)
                ])
        ];

        yield return
        [
            new CashierScenario(
                1,
                50,
                [1],
                [3],
                [new GetBillOperation([1], [1]), new GetBillOperation([1], [3])],
                [new GetBillOperation.Result(1.5), new GetBillOperation.Result(4.5)])
        ];
    }

    public sealed class CashierScenario : IScenario<IApplyDiscountEveryNOrders>
    {
        public CashierScenario(
            int n,
            int discount,
            int[] products,
            int[] prices,
            IOperation<IApplyDiscountEveryNOrders>[] operations,
            IOperationResult[] operationResults)
        {
            N = n;
            Discount = discount;
            Products = products;
            Prices = prices;
            Operations = operations;
            OperationResults = operationResults;
        }

        public int N { get; }

        public int Discount { get; }

        public int[] Products { get; }

        public int[] Prices { get; }

        public IOperation<IApplyDiscountEveryNOrders>[] Operations { get; }

        public IOperationResult[] OperationResults { get; }
    }

    private sealed class GetBillOperation : IOperation<IApplyDiscountEveryNOrders>
    {
        private readonly int[] _amount;
        private readonly int[] _product;

        public GetBillOperation(int[] product, int[] amount)
        {
            _product = product;
            _amount = amount;
        }

        public IOperationResult Execute(IApplyDiscountEveryNOrders applyDiscountEveryNOrders)
        {
            var bill = applyDiscountEveryNOrders.GetBill(_product, _amount);

            return new Result(bill);
        }

        public sealed class Result
            : IOperationResult,
                IEquatable<Result>
        {
            private const double Tolerance = 1e-5;
            private readonly double _bill;

            public Result(double bill)
            {
                _bill = bill;
            }

            public bool Equals(Result? other)
            {
                return other is not null && Math.Abs(_bill - other._bill) < Tolerance;
            }

            public override bool Equals(object? obj)
            {
                return obj is Result other && Equals(other);
            }

            public override int GetHashCode()
            {
                return Math.Round(_bill, 5).GetHashCode();
            }
        }
    }
}