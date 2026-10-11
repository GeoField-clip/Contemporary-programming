namespace InventoryMaintenance
{
    internal static class Program
    {
        [STAThread]
        // George Feldmann
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmInventoryMaint());
        }
    }
}