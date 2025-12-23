namespace q1
{
    internal class Program
    {
        private List<Order> _orders = new();
        static void Main(string[] args)
        {            
            var program = new Program();
            
            program.InitData();

            //program.PrintData();

            var _inputItemCodes = new List<string>
            {
                "1_1001", "1_1002","1_1003",
                "2_1004", "2_1005","2_1008","2_1009",
                "3_1001", "3_1002","3_1003",
                "4_1001","4_1003",
                "5_1001","5_1002",
                "6_1001", "6_1002","6_1003","6_1004","6_1005",
                "7_1009",
                "8_1001","8_1008","8_1009",
                "9_1009","9_1008","9_1002","9_1003",               
                "1_1005", "1_1006", "1_1008",
            };
            Console.WriteLine($"Input | Total items: {_inputItemCodes.Distinct().Count()}");

            var enrichedData = program.EnrichOrderFromItemCodes(_inputItemCodes);

            var enrichedItemCodes = enrichedData.SelectMany(x=>x.Value).Select(x=>x.ItemCode).ToList();

            Console.WriteLine($"Output| Total items: {enrichedItemCodes.Distinct().Count()} - Total orders: {enrichedData.Count}");
        }

        private Dictionary<int, List<OrderItem>> EnrichOrderFromItemCodes(List<string> itemCodes)
        {
            var result = new Dictionary<int, List<OrderItem>>();

            var batchSize = 10;
            if (itemCodes.Count <= batchSize)
            {
                return FindItemsOrder(itemCodes);
            }
            else
            {
                var totalPage = itemCodes.Count / batchSize + 1;
                for (int page = 1; page <= totalPage; page++)
                {
                    var pageItemCodes = itemCodes.Skip((page - 1) * batchSize).Take(batchSize).ToList();
                    var pageEnrichedItems = FindItemsOrder(pageItemCodes);
                    result.AddRange(pageEnrichedItems);
                }
            }

            return result;
        }

        private Dictionary<int, List<OrderItem>> FindItemsOrder(List<string> itemCodes)
        {
            var allItems = _orders.SelectMany(o => o.Items).ToList();

            var matchedItems = allItems.Where(x=>itemCodes.Contains(x.ItemCode)).ToList();

            return matchedItems
                    .GroupBy(i => i.OrderId)
                    .ToDictionary(g => g.Key, g => g.ToList());
        }        
        
        //Init 100 Orders
        //Each Order has 100 items
        private void InitData()
        {
            for (int i = 1; i <= 100; i++)
            {
                var order = new Order();
                order.OrderId = i;                

                var items = new List<OrderItem>();
                for (int j = 1; j <= 10; j++)
                {
                    var itemId = j + 1000;
                    items.Add(new OrderItem()
                    {
                        ItemId = itemId,
                        OrderId = order.OrderId,
                        ItemCode = $"{order.OrderId}_{itemId}",
                        ItemName = $"Name_{order.OrderId}_{itemId}"
                    });
                    order.Items = items;
                }

                _orders.Add(order);
            }
        }

        private void PrintData()
        {
            foreach (var order in _orders)
            {
                Console.WriteLine($"OrderId: {order.OrderId}");

                foreach (var item in order.Items)
                {
                    Console.WriteLine($"    Item code: {item.ItemCode}");
                }
            }
        }
    }

    internal class Order
    {
        public int OrderId { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }

    internal class OrderItem
    {
        public int ItemId { get; set; }
        public int OrderId { get; set; }
        public string ItemCode { get; set; } = "";
        public string ItemName { get; set; } = "";
    }
}