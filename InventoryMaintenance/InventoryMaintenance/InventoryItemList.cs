namespace InventoryMaintenance
{
    public class InventoryItemList
    {
        private List<InventoryItem> items;

        public InventoryItemList()
        {
            items = new List<InventoryItem>();
        }

        public delegate void ChangeHandler(InventoryItemList itemList);

        public event ChangeHandler Changed = null!;

        //public void ChangeEvent (InventoryItemList itemList)
        //{ 
        //    if (itemList.Changed != null)
        //        itemList.Changed(this);
        //}



        public static InventoryItemList operator +(InventoryItemList itemList, InventoryItem item)
        {
            itemList.Add(item);
            return itemList;
        }

        public static InventoryItemList operator -(InventoryItemList itemList, InventoryItem item)
        {
            itemList.Remove(item);
            return itemList;
        }

        public int Count => items.Count;

        public InventoryItem this[int index]
        {
            get {
                if (index < 0 || index >= items.Count)
                    throw new ArgumentOutOfRangeException(index.ToString());
                return items[index];            
                }
            set => items[index] = value;
        }

        public void Add(InventoryItem item) => items.Add(item);

        public void Add(int itemNo, string description, decimal price)
        {
            InventoryItem i = new(itemNo, description, price);
            items.Add(i);
        }

        public void Remove(InventoryItem item) => items.Remove(item);

        public void Fill() => items = InventoryDB.GetItems();

        public void Save() => InventoryDB.SaveItems(items);
    }
}
