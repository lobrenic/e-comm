using e_comm.Cart;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace e_comm.Extensions
{
    public static class SessionExtensions
    {

        public const string CartKey = "Cart";

        public static void SetObject<T>(this ISession session,string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            session.SetString(key, json);
        }

        public static T? GetObject<T>(this ISession session,string key)
        {
            var json = session.GetString(key);
            if (json == null)
            {
                return default;

            }
            return JsonSerializer.Deserialize<T>(json);
        }

        public static ShoppingCart GetCart(this ISession session)
        {
            return session.GetObject<ShoppingCart>(CartKey) ?? new ShoppingCart();
        }

        public static void SaveCart(this ISession session,ShoppingCart cart)
        {
            session.SetObject(CartKey, cart);
        }
    }
}
