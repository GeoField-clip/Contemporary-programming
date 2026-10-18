using System.Text.RegularExpressions;

namespace BookWordCounter;

public sealed class MainForm : Form
{
    private readonly TextBox txtBook1Path = new();
    private readonly TextBox txtBook2Path = new();
    private readonly Button btnBrowseBook1 = new();
    private readonly Button btnBrowseBook2 = new();
    private readonly Button btnSubmit = new();
    private readonly Button btnExit = new();
    private readonly ListBox lstBook1Words = new();
    private readonly ListBox lstBook2Words = new();
    private readonly Label lblStatus = new();

    public MainForm()
    {
        
          

            Text = "Book Word Frequency Analyzer";
        ClientSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 600);
        Font = new Font("Segoe UI", 10F);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 2,
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        Controls.Add(layout);

        layout.Controls.Add(CreateBookSelector("Book 1", txtBook1Path, btnBrowseBook1), 0, 0);
        layout.Controls.Add(CreateBookSelector("Book 2", txtBook2Path, btnBrowseBook2), 1, 0);

        btnBrowseBook1.Click += (_, _) => BrowseForBook(txtBook1Path);
        btnBrowseBook2.Click += (_, _) => BrowseForBook(txtBook2Path);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = false
        };
        btnSubmit.Name = nameof(btnSubmit);
        btnSubmit.Text = "Submit";
        btnSubmit.Width = 100;
        btnSubmit.Click += BtnSubmit_Click;
        btnExit.Name = nameof(btnExit);
        btnExit.Text = "Exit";
        btnExit.Width = 100;
        btnExit.Height = 32;
        btnExit.AutoSize = false;
        btnExit.Margin = new Padding(3, 0, 3, 0);
        btnSubmit.Height = 32;
        btnSubmit.AutoSize = false;
        btnSubmit.Margin = new Padding(3, 0, 3, 0);
        btnExit.Click += (_, _) => Close();
        buttonPanel.Controls.Add(btnSubmit);
        buttonPanel.Controls.Add(btnExit);
        layout.Controls.Add(buttonPanel, 0, 1);
        layout.SetColumnSpan(buttonPanel, 2);

        lstBook1Words.Name = nameof(lstBook1Words);
        lstBook2Words.Name = nameof(lstBook2Words);
        ConfigureListBox(lstBook1Words);
        ConfigureListBox(lstBook2Words);
        layout.Controls.Add(lstBook1Words, 0, 2);
        layout.Controls.Add(lstBook2Words, 1, 2);

        lblStatus.Name = nameof(lblStatus);
        lblStatus.Text = "Select two plain-text books, then click Submit.";
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.AutoEllipsis = true;
        layout.Controls.Add(lblStatus, 0, 3);
        layout.SetColumnSpan(lblStatus, 2);
    }

    private static Control CreateBookSelector(string labelText, TextBox pathBox, Button browseButton)
    {

        var group = new GroupBox
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };

        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        pathBox.Name = labelText == "Book 1"
            ? "txtBook1Path"
            : "txtBook2Path";

        pathBox.ReadOnly = true;
        pathBox.Dock = DockStyle.None;
        pathBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pathBox.Margin = new Padding(3, 0, 6, 0);

        browseButton.Name = labelText == "Book 1"
            ? "btnBrowseBook1"
            : "btnBrowseBook2";

        browseButton.Text = "Browse...";
        browseButton.AutoSize = false;
        browseButton.Size = new Size(90, 32);
        browseButton.Dock = DockStyle.None;
        browseButton.Anchor = AnchorStyles.None;
        browseButton.Margin = new Padding(3, 0, 3, 0);

        panel.Controls.Add(pathBox, 0, 0);
        panel.Controls.Add(browseButton, 1, 0);

        group.Controls.Add(panel);

        return group;

    }

    private static void ConfigureListBox(ListBox listBox)
    {
        listBox.Dock = DockStyle.Fill;
        listBox.Font = new Font("Consolas", 11F);
        listBox.IntegralHeight = false;
        listBox.Margin = new Padding(4, 8, 12, 4);
        listBox.HorizontalScrollbar = true;
    }

    private static void BrowseForBook(TextBox destination)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Choose a Project Gutenberg text file",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            destination.Text = dialog.FileName;
        }
    }

    private async void BtnSubmit_Click(object? sender, EventArgs e)
    {
        string firstPath = txtBook1Path.Text;
        string secondPath = txtBook2Path.Text;

        if (!File.Exists(firstPath) || !File.Exists(secondPath))
        {
            MessageBox.Show("Please choose two existing text files.",
                "Files Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnSubmit.Enabled = false;
        lstBook1Words.Items.Clear();
        lstBook2Words.Items.Clear();
        lblStatus.Text = "Processing both books asynchronously...";

        try
        {
            
            Task<List<KeyValuePair<string, int>>> firstTask = AnalyzeBookAsync(firstPath);
            Task<List<KeyValuePair<string, int>>> secondTask = AnalyzeBookAsync(secondPath);
            await Task.WhenAll(firstTask, secondTask);

            DisplayResults(lstBook1Words, await firstTask);
            DisplayResults(lstBook2Words, await secondTask);
            lblStatus.Text = "Finished: displaying the 10 most common words from each book.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            lblStatus.Text = "Unable to process the selected files.";
            MessageBox.Show($"Could not read a book: {ex.Message}",
                "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnSubmit.Enabled = true;
        }
    }
   
    // GEORGE FELDMANN: This asynchronous method reads and analyzes both books
    // concurrently without blocking the Windows Forms UI thread.
    private static async Task<List<KeyValuePair<string, int>>> AnalyzeBookAsync(string filePath)
    {
        // Read the file asynchronously, then count words on a background thread.
        string text = await File.ReadAllTextAsync(filePath);
        return await Task.Run(() => CountTopWords(text));
    }

    private static List<KeyValuePair<string, int>> CountTopWords(string text)
    {
        // Exclude the standard Gutenberg license/header/footer when markers exist.
        const string startMarker = "*** START OF THE PROJECT GUTENBERG EBOOK";
        const string endMarker = "*** END OF THE PROJECT GUTENBERG EBOOK";
        int startIndex = text.IndexOf(startMarker, StringComparison.OrdinalIgnoreCase);
        if (startIndex >= 0)
        {
            int afterHeader = text.IndexOf('\n', startIndex);
            if (afterHeader >= 0) text = text[(afterHeader + 1)..];
        }
        int endIndex = text.IndexOf(endMarker, StringComparison.OrdinalIgnoreCase);
        if (endIndex >= 0) text = text[..endIndex];

        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (Match match in Regex.Matches(text, @"\p{L}+(?:['’]\p{L}+)*"))
        {
            string word = match.Value.ToLowerInvariant();
            counts.TryGetValue(word, out int currentCount);
            counts[word] = currentCount + 1;
        }

        return counts.OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal)
            .Take(10)
            .ToList();
    }

    private static void DisplayResults(ListBox listBox, IEnumerable<KeyValuePair<string, int>> results)
    {
        foreach (var result in results)
        {
            listBox.Items.Add($"{result.Key,-18} - {result.Value:N0}");
        }
    }
}
