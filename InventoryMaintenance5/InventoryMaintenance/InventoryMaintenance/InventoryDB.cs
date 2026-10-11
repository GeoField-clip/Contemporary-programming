namespace InventoryMaintenance
{
	public static class InventoryDB
	{
		private const string Path = @"..\..\..\InventoryItems.txt";
        private const string Delimiter = "|";

        // George Feldmann
        public static List<InventoryItem> GetItems()
		{
			using StreamReader textIn =
				new StreamReader(
				new FileStream(Path, FileMode.OpenOrCreate, FileAccess.Read));

			List<InventoryItem> items = new();

			while (textIn.Peek() != -1)
			{
				string row = textIn.ReadLine() ?? "";
				string[] columns = row.Split(Delimiter);

				if (columns.Length == 3)
				{
					InventoryItem item = new()
					{
						ItemNo = Convert.ToInt32(columns[0]),
						Description = columns[1],
						Price = Convert.ToDecimal(columns[2])
					};
					items.Add(item);
				}
			}

			return items;
		}

		// George Feldmann
		public static void SaveItems(List<InventoryItem> items)
		{
			using StreamWriter textOut =
				new StreamWriter(
				new FileStream(Path, FileMode.Create, FileAccess.Write));

			foreach (InventoryItem item in items)
			{
				textOut.Write(item.ItemNo + Delimiter);
				textOut.Write(item.Description + Delimiter);
				textOut.WriteLine(item.Price);
			}
		}
	}
}