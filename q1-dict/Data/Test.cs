using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace q1
{
    internal class Test
    {
        private void AddRangePoolVerified(Dictionary<int, List<OrderItem>> target, Dictionary<int, List<OrderItem>> data)
        {
            if (data == null || data.Count == 0)
                return;

            foreach (var item in data)
            {
                if (target.ContainsKey(item.Key))
                {
                    var existing = target[item.Key].ToList();
                    existing.AddRange(item.Value.ToList());
                    target[item.Key] = existing;
                }
                else
                {
                    target.Add(item.Key, item.Value);
                }
            }
        }
    }
}
