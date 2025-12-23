namespace q1
{
    public static class DictionaryExtension
    {
        public static void AddRange<TKey, TValue>(this IDictionary<TKey, TValue> target, IDictionary<TKey, TValue> data)
        {
            if (data == null || data.Count == 0)
                return;

            foreach (var item in data)
            {
                if (target.ContainsKey(item.Key))
                {
                    target[item.Key] = item.Value;
                }
                else
                {
                    target.Add(item.Key, item.Value);
                }
            }
        }
    }
}
