using e_comm.Models;

namespace e_comm.Rules
{
    public static class OrderStatusRules
    {
        private static readonly Dictionary<OrderStatus, OrderStatus[]> _allowed = new()
        {
            [OrderStatus.New] = new[] { OrderStatus.Paid, OrderStatus.Cancelled },
            [OrderStatus.Paid] = new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
            [OrderStatus.Shipped] = new[] { OrderStatus.Delivered },
            [OrderStatus.Delivered] = Array.Empty<OrderStatus>(),
            [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
        };

        private static readonly OrderStatus[] _adminStatuses =
        {
            OrderStatus.Shipped,
            OrderStatus.Delivered
        };

        public static IReadOnlyList<OrderStatus> GetAllowed(OrderStatus from){
            return _allowed[from];
        }

        public static bool CanTransition(OrderStatus from,OrderStatus to)
        {
            return _allowed[from].Contains(to);
        }

        public static IReadOnlyList<OrderStatus> GetAdminAllowed(OrderStatus from)
        {
            return _allowed[from].Where(s => _adminStatuses.Contains(s)).ToList();
        }

        public static bool AdminCanTransition(OrderStatus from, OrderStatus to)
        {
            return GetAdminAllowed(from).Contains(to);
        }

    }
}
