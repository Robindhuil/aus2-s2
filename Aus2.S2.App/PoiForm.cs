using Aus2.S2.Poi;

namespace Aus2.S2.App;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
// formulár pre nový bod (op. 2) aj editáciu (op. 3); zmenu urobí commit, pri chybe vstupu ostane okno otvorené
// pri editácii sa id ani poloha meniť nedajú (zadanie)
internal sealed class PoiForm : Form
{
    private readonly TextBox _name = new TextBox { Width = 300, MaxLength = PoiRecord.MaxNameLength };
    private readonly TextBox _description = new TextBox { Width = 300, MaxLength = PoiRecord.MaxDescriptionLength };
    private readonly TextBox _lat = new TextBox { Width = 300 };
    private readonly TextBox _lon = new TextBox { Width = 300 };
    private readonly bool _editing;
    // vráti true, ak sa zmena podarila; pri false ostane okno otvorené (správu už ukázal volajúci)
    private readonly Func<PoiForm, bool> _commit;

    public string PoiName => _name.Text;
    public string PoiDescription => _description.Text;
    public double Lat { get; private set; }
    public double Lon { get; private set; }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // poi == null: nový bod s polohou predvyplnenou z hlavného okna; inak editácia bodu poi
    public PoiForm(string title, PoiRecord? poi, string lat, string lon, Func<PoiForm, bool> commit)
    {
        _commit = commit;
        _editing = poi != null;

        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);

        string info;
        if (poi != null)
        {
            _name.Text = poi.Name;
            _description.Text = poi.Description;
            _lat.Text = Input.Coord(poi.Lat);
            _lon.Text = Input.Coord(poi.Lon);
            _lat.ReadOnly = true;
            _lon.ReadOnly = true;
            Lat = poi.Lat;
            Lon = poi.Lon;
            info = "Id " + poi.Id + ", vytvorený " + Input.Date(poi.CreatedAt) + ", naposledy upravený " + Input.Date(poi.UpdatedAt) +
                   Environment.NewLine + "Id a polohu nemožno meniť.";
        }
        else
        {
            _lat.Text = lat;
            _lon.Text = lon;
            info = "Id a dátumy sa nastavia automaticky. Na jednej polohe môžu byť najviac 2 body.";
        }

        TableLayoutPanel table = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Fill };
        AddRow(table, "Názov * (max " + PoiRecord.MaxNameLength + "):", _name);
        AddRow(table, "Opis (max " + PoiRecord.MaxDescriptionLength + "):", _description);
        AddRow(table, "Šírka (lat):", _lat);
        AddRow(table, "Dĺžka (lon):", _lon);

        Label infoLabel = new Label { Text = info, AutoSize = true, ForeColor = SystemColors.GrayText, Margin = new Padding(3, 8, 3, 3) };
        table.Controls.Add(infoLabel, 0, table.RowCount);
        table.SetColumnSpan(infoLabel, 2);
        table.RowCount++;

        Button ok = new Button { Text = "Uložiť", AutoSize = true };
        ok.Click += (_, _) => Commit();
        Button cancel = new Button { Text = "Zrušiť", AutoSize = true, DialogResult = DialogResult.Cancel };
        FlowLayoutPanel buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        buttons.Controls.AddRange(new Control[] { cancel, ok });
        table.Controls.Add(buttons, 0, table.RowCount);
        table.SetColumnSpan(buttons, 2);
        table.RowCount++;

        Controls.Add(table);
        AcceptButton = ok;
        CancelButton = cancel;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    private static void AddRow(TableLayoutPanel table, string label, Control input)
    {
        int row = table.RowCount++;
        table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        table.Controls.Add(input, 1, row);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // pri novom bode prečíta polohu; pri neúspechu commit alebo chybe vstupu nechá okno otvorené
    private void Commit()
    {
        if (!_editing)
        {
            if (!Input.TryReadCoordinate(_lat, "Šírka", out double lat) || !Input.TryReadCoordinate(_lon, "Dĺžka", out double lon))
            {
                return;
            }
            Lat = lat;
            Lon = lon;
        }

        try
        {
            if (_commit(this))
            {
                DialogResult = DialogResult.OK;
            }
        }
        catch (Exception e) when (Input.IsUserError(e))
        {
            Input.Error(this, e.Message);
        }
    }
}
