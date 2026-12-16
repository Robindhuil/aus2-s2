using Aus2.S2.City;
using Aus2.S2.Poi;

namespace Aus2.S2.App;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
// hlavné okno: vstupy a operácie vľavo, výsledok v tabuľke, stav databázy a cena poslednej operácie dole
// okno volá len fasádu PoiDatabase, PoiCsv a PoiGenerator, so súbormi priamo nepracuje
internal sealed class MainForm : Form
{
    private readonly string _directory;
    private readonly int _positionFactor;
    private readonly int _idFactor;

    // pri načítaní CSV sa nahradí novou prázdnou databázou
    private PoiDatabase _db;

    private readonly TextBox _lat = new TextBox { Text = "49.22315" };
    private readonly TextBox _lon = new TextBox { Text = "18.73941" };
    private readonly TextBox _id = new TextBox { Text = "1" };
    private readonly TextBox _cityName = new TextBox { Text = "Žilina" };
    private readonly NumericUpDown _cityPopulation = new NumericUpDown { Minimum = 0, Maximum = int.MaxValue, Value = 80000, ThousandsSeparator = true };
    private readonly NumericUpDown _count = new NumericUpDown { Minimum = 1, Maximum = 1_000_000, Value = 100, ThousandsSeparator = true };
    private readonly NumericUpDown _seed = new NumericUpDown { Minimum = 0, Maximum = int.MaxValue, Value = 1 };
    private readonly DataGridView _grid = new DataGridView();
    private readonly Label _resultInfo = new Label { AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(4, 6, 4, 6) };
    private readonly ToolStripStatusLabel _status = new ToolStripStatusLabel();
    private readonly ToolStripStatusLabel _cost = new ToolStripStatusLabel();

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-68)
    public MainForm(PoiDatabase db, string directory, int positionFactor, int idFactor)
    {
        _db = db;
        _directory = directory;
        _positionFactor = positionFactor;
        _idFactor = idFactor;

        // priečinok databázy je v titulku, v stavovom riadku by sa prekrýval s cenou operácie
        Text = "POI Manager – " + directory;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1280, 760);
        MinimumSize = new Size(900, 560);

        TableLayoutPanel left = new TableLayoutPanel { Dock = DockStyle.Left, Width = 330, ColumnCount = 2, AutoScroll = true, Padding = new Padding(8) };
        left.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddHeader(left, "Poloha (desatinné stupne, 5 miest)");
        AddRow(left, "Šírka (lat):", _lat);
        AddRow(left, "Dĺžka (lon):", _lon);
        AddHeader(left, "Bod");
        AddRow(left, "Id:", _id);

        AddHeader(left, "Operácie");
        AddButton(left, "1. Hľadať podľa polohy", FindByPosition);
        AddButton(left, "2. Nový bod…", AddPoi);
        AddButton(left, "3. Upraviť označený bod…", EditPoi);
        AddButton(left, "4. Hľadať podľa id", FindById);
        AddButton(left, "5. Vyradiť bod podľa id", DeletePoi);

        AddHeader(left, "Mestá (samostatný súbor)");
        AddRow(left, "Názov:", _cityName);
        AddRow(left, "Obyvatelia:", _cityPopulation);
        AddButton(left, "Vložiť mesto", AddCity);
        AddButton(left, "Hľadať mesto", FindCity);
        AddButton(left, "Upraviť mesto", UpdateCity);
        AddButton(left, "Vymazať mesto", DeleteCity);

        AddHeader(left, "Databáza");
        AddRow(left, "Počet bodov:", _count);
        AddRow(left, "Seed:", _seed);
        AddButton(left, "Generovať body v SR", Generate);
        AddButton(left, "Uložiť do CSV…", () => SaveCsv());
        AddButton(left, "Načítať z CSV…", LoadCsv);
        AddButton(left, "Výpis súborov", ShowDump);
        // posledný riadok zoberie zvyšné miesto, tlačidlá sa nenaťahujú
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        left.RowCount++;

        SetUpGrid();
        Panel right = new Panel { Dock = DockStyle.Fill };
        right.Controls.Add(_grid);
        right.Controls.Add(_resultInfo);

        StatusStrip statusStrip = new StatusStrip();
        _cost.Spring = true;
        _cost.TextAlign = ContentAlignment.MiddleRight;
        statusStrip.Items.Add(_status);
        statusStrip.Items.Add(_cost);

        // pri dokovaní ide posledný pridaný prvý: stavový riadok a ľavý panel, zvyšok tabuľka
        Controls.Add(right);
        Controls.Add(left);
        Controls.Add(statusStrip);

        _resultInfo.Text = "Zadaj vstupy vľavo a zvoľ operáciu. Pri editácii najprv nájdi body na polohe (1.) a označ riadok.";
        UpdateStatus();
    }

    // ---------- operácie 1 až 5 ----------

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // operácia 1: všetky body na zadanej polohe
    private void FindByPosition()
    {
        if (!Input.TryReadCoordinate(_lat, "Šírka", out double lat))
            return;
        if (!Input.TryReadCoordinate(_lon, "Dĺžka", out double lon))
            return;

        List<PoiRecord> list = new List<PoiRecord>();
        if (RunOperation("1. Hľadanie podľa polohy", () => list = _db.FindByPosition(lat, lon)))
            ShowPosition(lat, lon, list);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // operácia 2: nový bod cez formulár; poloha je predvyplnená z ľavého panelu
    // pri chybe vstupu alebo plnej polohe ostane formulár otvorený
    private void AddPoi()
    {
        PoiRecord? added = null;
        using PoiForm form = new PoiForm("Nový bod POI", null, _lat.Text, _lon.Text, f =>
        {
            // chybu vstupu už ukázal RunOperation
            if (!RunOperation("2. Nový bod", () => added = _db.Add(f.PoiName, f.PoiDescription, f.Lat, f.Lon)))
                return false;
            if (added == null)
            {
                Input.Error(f, "Na polohe " + Input.Coord(f.Lat) + ", " + Input.Coord(f.Lon) + " sú už 2 body, bod sa nevložil.");
                return false;
            }
            return true;
        });

        if (form.ShowDialog(this) == DialogResult.OK && added != null)
            ShowPositionOf(added);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // operácia 3: editácia bodu označeného v tabuľke (tabuľku naplní operácia 1); po uložení sa tabuľka obnoví
    private void EditPoi()
    {
        PoiRecord? poi = Selected();
        if (poi == null)
            return;

        PoiRecord? updated = null;
        using PoiForm form = new PoiForm("Upraviť bod #" + poi.Id, poi, "", "", f =>
            RunOperation("3. Editácia bodu", () => updated = _db.Update(poi, f.PoiName, f.PoiDescription)));

        if (form.ShowDialog(this) == DialogResult.OK && updated != null)
            ShowPositionOf(updated);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // operácia 4: bod podľa id
    private void FindById()
    {
        if (!Input.TryReadId(_id, out int id))
            return;

        PoiRecord? found = null;
        if (RunOperation("4. Hľadanie podľa id", () => found = _db.FindById(id)))
        {
            if (found != null)
                ShowResult("Bod #" + id, new[] { found });
            else
                ShowResult("Bod s id " + id + " neexistuje", Array.Empty<PoiRecord>());
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // operácia 5: vyradenie bodu podľa id po potvrdení
    private void DeletePoi()
    {
        if (!Input.TryReadId(_id, out int id))
            return;

        if (MessageBox.Show(this, "Vyradiť bod s id " + id + "?", "POI Manager", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        PoiRecord? deleted = null;
        if (RunOperation("5. Vyradenie bodu", () => deleted = _db.Delete(id)))
        {
            if (deleted != null)
                ShowResult("Vymazaný bod #" + id, new[] { deleted });
            else
                ShowResult("Bod s id " + id + " neexistuje", Array.Empty<PoiRecord>());
        }
    }

    // ---------- mestá ----------

    // vloží mesto do súboru miest; duplicitný názov sa odmietne
    private void AddCity()
    {
        string name = _cityName.Text.Trim();
        int population = (int)_cityPopulation.Value;
        bool inserted = false;
        if (!RunOperation("Vloženie mesta", () => inserted = _db.AddCity(name, population), city: true))
            return;

        if (inserted)
            ShowCity("Vložené mesto " + name + " – " + population.ToString("N0") + " obyvateľov");
        else
            Input.Error(this, "Mesto " + name + " už existuje, nevložilo sa.");
    }

    // mesto podľa názvu
    private void FindCity()
    {
        string name = _cityName.Text.Trim();
        CityRecord? found = null;
        if (!RunOperation("Hľadanie mesta", () => found = _db.FindCity(name), city: true))
            return;

        ShowCity(found != null
            ? "Mesto " + found.Name + " – " + found.Population.ToString("N0") + " obyvateľov"
            : "Mesto " + name + " neexistuje");
    }

    // nový počet obyvateľov mesta zadaného názvom
    private void UpdateCity()
    {
        string name = _cityName.Text.Trim();
        int population = (int)_cityPopulation.Value;
        bool updated = false;
        if (!RunOperation("Úprava mesta", () => updated = _db.UpdateCity(name, population), city: true))
            return;

        ShowCity(updated
            ? "Upravené mesto " + name + " – " + population.ToString("N0") + " obyvateľov"
            : "Mesto " + name + " neexistuje");
    }

    // vymazanie mesta podľa názvu
    private void DeleteCity()
    {
        string name = _cityName.Text.Trim();
        CityRecord? deleted = null;
        if (!RunOperation("Vymazanie mesta", () => deleted = _db.DeleteCity(name), city: true))
            return;

        ShowCity(deleted != null
            ? "Vymazané mesto " + deleted.Name + " – " + deleted.Population.ToString("N0") + " obyvateľov"
            : "Mesto " + name + " neexistuje");
    }

    // mesto nepatrí do tabuľky bodov: tabuľka sa vyprázdni a výsledok je v nadpise
    private void ShowCity(string text)
    {
        _grid.Rows.Clear();
        _resultInfo.Text = text;
    }

    // ---------- databáza ----------

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    private void Generate()
    {
        int inserted = 0;
        bool ok;
        Cursor = Cursors.WaitCursor;
        try
        {
            ok = RunOperation("Generovanie", () => inserted = PoiGenerator.Generate(_db, (int)_count.Value, (int)_seed.Value));
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        if (ok)
            Input.Info(this, "Vložených " + inserted + " bodov.");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // true, ak sa uložilo; volá sa aj pri zatvorení okna
    private bool SaveCsv()
    {
        using SaveFileDialog dlg = new SaveFileDialog
        {
            Filter = "CSV súbory (*.csv)|*.csv|Všetky súbory (*.*)|*.*",
            FileName = "poi.csv"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK)
            return false;

        try
        {
            PoiCsv.Save(_db, dlg.FileName);
            UpdateStatus();
            return true;
        }
        catch (Exception e) when (Input.IsUserError(e))
        {
            Input.Error(this, e.Message);
            return false;
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // načítanie nahradí celú databázu novou, súbory sa vytvoria nanovo
    private void LoadCsv()
    {
        // tabuľka s desiatkami tisíc riadkov by bola pomalá
        const int MaxShown = 1000;

        if (_db.HasUnsavedChanges &&
            MessageBox.Show(this, "Databáza má neuložené zmeny, načítanie ich nahradí. Pokračovať?", "POI Manager",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        using OpenFileDialog dlg = new OpenFileDialog
        {
            Filter = "CSV súbory (*.csv)|*.csv|Všetky súbory (*.*)|*.*"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK)
            return;

        // hlavička sa overí ešte pred zmazaním súčasnej databázy, aby zlý súbor nezmazal dáta
        try
        {
            if (File.ReadLines(dlg.FileName).FirstOrDefault() != PoiCsv.Header)
            {
                Input.Error(this, "Súbor nie je CSV databázy POI, prvý riadok má byť: " + PoiCsv.Header);
                return;
            }
        }
        catch (Exception e) when (Input.IsUserError(e))
        {
            Input.Error(this, e.Message);
            return;
        }

        Cursor = Cursors.WaitCursor;
        try
        {
            // súbory sú otvorené výhradne, stará databáza sa musí zatvoriť skôr, ako vznikne nová
            _db.Dispose();
            _db = new PoiDatabase(_directory, _positionFactor, _idFactor);

            List<string> errors = PoiCsv.Load(_db, dlg.FileName);
            if (errors.Count > 0)
                Input.ShowLoadErrors(this, _db.Count, errors);
            ShowResult("Načítané z CSV, zobrazených najviac " + MaxShown, _db.GetAll().Take(MaxShown).ToList());
        }
        catch (Exception e) when (Input.IsUserError(e))
        {
            Input.Error(this, e.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
            UpdateStatus();
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-66)
    // výpis všetkých blokov oboch súborov; výpis číta bloky, preto sa nepočíta do ceny operácií
    private void ShowDump()
    {
        using StringWriter posWriter = new StringWriter();
        using StringWriter idWriter = new StringWriter();
        using StringWriter cityWriter = new StringWriter();
        _db.DumpPositionFile(posWriter);
        _db.DumpIdFile(idWriter);
        _db.DumpCityFile(cityWriter);
        using DumpForm form = new DumpForm(posWriter.ToString(), idWriter.ToString(), cityWriter.ToString());
        form.ShowDialog(this);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-66)
    // body na polohe s nadpisom; súradnice vždy na 5 desatinných miest
    private void ShowPosition(double lat, double lon, IReadOnlyList<PoiRecord> points)
    {
        ShowResult("Poloha " + Input.Coord(lat) + ", " + Input.Coord(lon), points);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-66)
    // body na polohe zmeneného bodu; toto čítanie sa nezapočíta do ceny operácie v stavovom riadku
    private void ShowPositionOf(PoiRecord poi)
    {
        ShowPosition(poi.Lat, poi.Lon, _db.FindByPosition(poi.Lat, poi.Lon));
    }

    // ---------- spoločné ----------

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-68)
    // spustí operáciu nad databázou, chybu vstupu alebo súboru ukáže; do stavového riadku zapíše čítania a zápisy
    // oboch súborov, ktoré operácia urobila (rozdiel počítadiel pred a po)
    // city: operácia so súborom miest, cena sa ukáže za neho namiesto súborov bodov
    private bool RunOperation(string name, Action action, bool city = false)
    {
        long positionReads = _db.PositionReads;
        long positionWrites = _db.PositionWrites;
        long idReads = _db.IdReads;
        long idWrites = _db.IdWrites;
        long cityReads = _db.CityReads;
        long cityWrites = _db.CityWrites;
        try
        {
            action();
            return true;
        }
        catch (Exception e) when (Input.IsUserError(e))
        {
            // počas otvoreného formulára bodu patrí hlásenie jemu, nie zablokovanému hlavnému oknu
            Input.Error(ActiveForm ?? this, e.Message);
            return false;
        }
        finally
        {
            _cost.Text = city
                ? name + ": súbor miest " + (_db.CityReads - cityReads) + " čítaní, " + (_db.CityWrites - cityWrites) + " zápisov"
                : name + ": súbor podľa polohy " + (_db.PositionReads - positionReads) + " čítaní, " +
                  (_db.PositionWrites - positionWrites) + " zápisov; súbor podľa id " + (_db.IdReads - idReads) +
                  " čítaní, " + (_db.IdWrites - idWrites) + " zápisov";
            UpdateStatus();
        }
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-68)
    // body do tabuľky; každý riadok si pamätá svoj záznam kvôli editácii; id ako číslo, aby sa stĺpec triedil správne
    private void ShowResult(string title, IReadOnlyList<PoiRecord> points)
    {
        _grid.SuspendLayout();
        _grid.Rows.Clear();
        foreach (PoiRecord p in points)
        {
            int row = _grid.Rows.Add(p.Id, p.Name, p.Description,
                Input.Coord(p.Lat), Input.Coord(p.Lon), Input.Date(p.CreatedAt), Input.Date(p.UpdatedAt));
            _grid.Rows[row].Tag = p;
        }
        _grid.ResumeLayout();
        _resultInfo.Text = title + " – " + points.Count + " " + (points.Count == 1 ? "bod" : points.Count is >= 2 and <= 4 ? "body" : "bodov");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    private PoiRecord? Selected()
    {
        if (_grid.CurrentRow?.Tag is PoiRecord poi)
        {
            return poi;
        }

        Input.Info(this, "Najprv nájdi body na polohe (1.) a v tabuľke označ riadok.");
        return null;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-68)
    private void UpdateStatus()
    {
        _status.Text = "Bodov: " + _db.Count + "   ďalšie id: " + _db.NextId +
                       (_db.HasUnsavedChanges ? "   • neuložené zmeny" : "");
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    // pri neuložených zmenách ponúkne uloženie do CSV; potom zatvorí súbory databázy
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (_db.HasUnsavedChanges)
        {
            DialogResult answer = MessageBox.Show(this, "Databáza má neuložené zmeny. Uložiť ich do CSV?", "POI Manager",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel || (answer == DialogResult.Yes && !SaveCsv()))
            {
                e.Cancel = true;
                return;
            }
        }
        _db.Dispose();
    }

    // ---------- rozloženie ----------

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    private void SetUpGrid()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.RowHeadersVisible = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.Columns.Add("id", "Id");
        _grid.Columns.Add("name", "Názov");
        _grid.Columns.Add("description", "Opis");
        _grid.Columns.Add("lat", "Šírka");
        _grid.Columns.Add("lon", "Dĺžka");
        _grid.Columns.Add("created", "Vytvorený");
        _grid.Columns.Add("updated", "Upravený");
        // dvojklik na riadok otvorí editáciu
        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                EditPoi();
            }
        };
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-68)
    private static void AddHeader(TableLayoutPanel table, string text)
    {
        Label label = new Label { Text = text, AutoSize = true, Font = new Font(SystemFonts.DefaultFont, FontStyle.Bold), Margin = new Padding(3, 12, 3, 3) };
        table.Controls.Add(label, 0, table.RowCount);
        table.SetColumnSpan(label, 2);
        NextRow(table);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-68)
    private static void AddRow(TableLayoutPanel table, string text, Control input)
    {
        input.Dock = DockStyle.Fill;
        table.Controls.Add(new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left }, 0, table.RowCount);
        table.Controls.Add(input, 1, table.RowCount);
        NextRow(table);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63, AI-68)
    private static void AddButton(TableLayoutPanel table, string text, Action action)
    {
        Button button = new Button { Text = text, Height = 30, Anchor = AnchorStyles.Left | AnchorStyles.Right };
        button.Click += (_, _) => action();
        table.Controls.Add(button, 0, table.RowCount);
        table.SetColumnSpan(button, 2);
        NextRow(table);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-68)
    // každý riadok dostane vlastný štýl; štýl Percent na konci panela tak patrí naozaj poslednému riadku
    // (bez toho by sa priradil prvému riadku a odsunul tlačidlá mimo okna)
    private static void NextRow(TableLayoutPanel table)
    {
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.RowCount++;
    }
}
