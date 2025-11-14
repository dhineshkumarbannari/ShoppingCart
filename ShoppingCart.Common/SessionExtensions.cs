using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ShoppingCart.Common
{
    public static class SessionExtensions
    {
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.Set(key, Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value)));
        }

        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var isSuccess = session.TryGetValue(key, out byte[] json);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);

        }
    }
}
