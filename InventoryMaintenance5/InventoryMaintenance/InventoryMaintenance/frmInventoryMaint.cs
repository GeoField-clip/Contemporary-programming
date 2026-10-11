namespace InventoryMaintenance
{
    public partial class frmInventoryMaint : Form
    {
        // George Feldmann
        public frmInventoryMaint()
        {
            InitializeComponent();
        }

        private List<InventoryItem> items = null!;

        // George Feldmann
        private void frmInventoryMaint_Load(object sender, EventArgs e)
        {
            items = InventoryDB.GetItems();
            LoadComboBox();
            FillItemListBox();
        }

        // George Feldmann
        private void LoadComboBox()
        {
            cboFilterBy.DataSource = new string[] {
                "All", "Under $10", "$10 to $50", "Over $50"
            };
        }

        // George Feldmann
        private void FillItemListBox()
        {
            lstItems.Items.Clear();

            string filter = cboFilterBy.SelectedItem?.ToString() ?? "";
            IEnumerable<InventoryItem> filteredItems = null!;

            if (filter == "Under $10")
            {
                filteredItems = items.Where(item => item.Price < 10m)
                                     .OrderBy(item => item.Description);
            }
            else if (filter == "$10 to $50")
            {
                filteredItems = items.Where(item => item.Price >= 10m && item.Price <= 50m)
                                     .OrderBy(item => item.Description);
            }
            else if (filter == "Over $50")
            {
                filteredItems = items.Where(item => item.Price > 50m)
                                     .OrderBy(item => item.Description);
            }
            else
            {
                filteredItems = items.OrderBy(item => item.Description);
            }

            foreach (InventoryItem item in filteredItems)
            {
                lstItems.Items.Add(item.GetDisplayText());
            }
        }

        // George Feldmann
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmNewItem newItemForm = new();
            InventoryItem item = newItemForm.GetNewItem();
            if (item != null)
            {
                items.Add(item);
                InventoryDB.SaveItems(items);
                FillItemListBox();
            }
        }

        // George Feldmann
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int i = lstItems.SelectedIndex;

            if (i == -1)
            {
                MessageBox.Show("Please select an item to delete.", "No item selected");
            }
            else
            {
                string displayText = lstItems.Items[i].ToString() ?? "";
                InventoryItem item = items.First(item => item.GetDisplayText() == displayText);

                string message = $"Are you sure you want to delete {item.Description}?";
                DialogResult result =
                    MessageBox.Show(message, "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    items.Remove(item);
                    InventoryDB.SaveItems(items);
                    FillItemListBox();
                }
            }
        }

        // George Feldmann
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // George Feldmann
        private void cboFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillItemListBox();
        }
    }
}