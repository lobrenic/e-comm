using e_comm.Models;
using e_comm.Rules;

namespace e_comm.Tests
{
    public class OrderStatusRulesTests
    {
        private static readonly HashSet<(OrderStatus From, OrderStatus To)> Allowed = new()
        {
            (OrderStatus.New, OrderStatus.Paid),
            (OrderStatus.New, OrderStatus.Cancelled),
            (OrderStatus.Paid, OrderStatus.Shipped),
            (OrderStatus.Paid, OrderStatus.Cancelled),
            (OrderStatus.Shipped, OrderStatus.Delivered)
        };

        private static readonly HashSet<(OrderStatus From, OrderStatus To)> AdminAllowed = new()
        {
            (OrderStatus.Paid, OrderStatus.Shipped),
            (OrderStatus.Shipped, OrderStatus.Delivered)
        };

        [Fact]
        public void CanTransition_AllowsExactlyTheDocumentedTransitions()
        {
            foreach (var from in Enum.GetValues<OrderStatus>())
            {
                foreach (var to in Enum.GetValues<OrderStatus>())
                {
                    var expected = Allowed.Contains((from, to));
                    var actual = OrderStatusRules.CanTransition(from, to);

                    Assert.True(expected == actual, $"{from} -> {to}: expected {expected}, got {actual}");
                }
            }
        }

        [Fact]
        public void AdminCanTransition_AllowsOnlyShippingAndDelivery()
        {
            foreach (var from in Enum.GetValues<OrderStatus>())
            {
                foreach (var to in Enum.GetValues<OrderStatus>())
                {
                    var expected = AdminAllowed.Contains((from, to));
                    var actual = OrderStatusRules.AdminCanTransition(from, to);

                    Assert.True(expected == actual, $"{from} -> {to}: expected {expected}, got {actual}");
                }
            }
        }
    }
}