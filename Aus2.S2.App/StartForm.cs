using Aus2.S2.Poi;

namespace Aus2.S2.App;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
// štartovacie okno: priečinok databázy, blokovacie faktory oboch súborov a voliteľne CSV na načítanie
internal sealed class StartForm : Form
{
    private readonly TextBox _directory = new TextBox { Width = 420 };
    private readonly NumericUpDown _positionFactor = new NumericUpDown { Minimum = 2, Maximum = 10000, Value = 5 };
    private readonly NumericUpDown _idFactor = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = 10 };
    private readonly TextBox _csv = new TextBox { Width = 420 };

    public PoiDatabase? Database { get; private set; }
    public string DatabaseDirectory => _directory.Text.Trim();
    public int PositionBlockingFactor => (int)_positionFactor.Value;
    public int IdBlockingFactor => (int)_idFactor.Value;

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    public StartForm()
    {
        Text = "POI Manager – nová databáza";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);

        _directory.Text = Path.Combine(Environment.CurrentDirectory, "poi-databaza");

        Button browseDirectory = new Button { Text = "Prehľadávať…", AutoSize = true };
        browseDirectory.Click += (_, _) => BrowseDirectory();
        Button browseCsv = new Button { Text = "Prehľadávať…", AutoSize = true };
        browseCsv.Click += (_, _) => BrowseCsv();

        TableLayoutPanel table = new TableLayoutPanel { AutoSize = true, ColumnCount = 3, Dock = DockStyle.Fill };
        AddRow(table, "Priečinok databázy:", _directory, browseDirectory);
        AddRow(table, "Blokovací faktor súboru podľa polohy (≥ 2):", _positionFactor, null);
        AddRow(table, "Blokovací faktor súboru podľa id (≥ 1):", _idFactor, null);
        AddRow(table, "Načítať z CSV (nepovinné):", _csv, browseCsv);

        Label warning = new Label
        {
            Text = "Súbory poi-poloha.bin, poi-id.bin a mesta.bin v priečinku sa vytvoria nanovo.",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(3, 8, 3, 3)
        };

        Button start = new Button { Text = "Spustiť", AutoSize = true };
        start.Click += (_, _) => Start();
        Button cancel = new Button { Text = "Zrušiť", AutoSize = true, DialogResult = DialogResult.Cancel };
        FlowLayoutPanel buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        buttons.Controls.AddRange(new Control[] { cancel, start });

        TableLayoutPanel layout = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, Dock = DockStyle.Fill };
        layout.Controls.Add(table);
        layout.Controls.Add(warning);
        layout.Controls.Add(buttons);
        Controls.Add(layout);

        AcceptButton = start;
        CancelButton = cancel;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    private static void AddRow(TableLayoutPanel table, string label, Control input, Control? button)
    {
        int row = table.RowCount++;
        table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        table.Controls.Add(input, 1, row);
        if (button != null)
        {
            table.Controls.Add(button, 2, row);
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    private void BrowseDirectory()
    {
        using FolderBrowserDialog dialog = new FolderBrowserDialog { Description = "Priečinok pre súbory databázy", UseDescriptionForTitle = true };
        if (Directory.Exists(DatabaseDirectory))
        {
            dialog.InitialDirectory = DatabaseDirectory;
        }
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _directory.Text = dialog.SelectedPath;
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    private void BrowseCsv()
    {
        using OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "CSV súbor s bodmi POI",
            Filter = "CSV súbory (*.csv)|*.csv|Všetky súbory (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _csv.Text = dialog.FileName;
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    // vytvorí prázdnu databázu a ak je zadané CSV, načíta ho; pri chybe ostane okno otvorené
    private void Start()
    {
        if (DatabaseDirectory.Length == 0)
        {
            Input.Error(this, "Zadaj priečinok databázy.");
            return;
        }

        PoiDatabase? database = null;
        try
        {
            Cursor = Cursors.WaitCursor;
            database = new PoiDatabase(DatabaseDirectory, PositionBlockingFactor, IdBlockingFactor);

            string csv = _csv.Text.Trim();
            if (csv.Length > 0)
            {
                List<string> errors = PoiCsv.Load(database, csv);
                if (errors.Count > 0)
                {
                    Input.ShowLoadErrors(this, database.Count, errors);
                }
            }
        }
        catch (Exception e) when (Input.IsUserError(e))
        {
            database?.Dispose();
            Input.Error(this, "Databázu sa nepodarilo vytvoriť: " + e.Message);
            return;
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        Database = database;
        DialogResult = DialogResult.OK;
    }
}
