namespace Aus2.S2.App;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
// sekvenčný výpis oboch binárnych súborov databázy: hlavička, trie, bloky s ich atribútmi a záznamami, voľné bloky
internal sealed class DumpForm : Form
{
    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    public DumpForm(string positionDump, string idDump, string cityDump)
    {
        Text = "Výpis súborov databázy";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1100, 720);

        TabControl tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(CreatePage("Súbor podľa polohy (poi-poloha.bin)", positionDump));
        tabs.TabPages.Add(CreatePage("Súbor podľa id (poi-id.bin)", idDump));
        tabs.TabPages.Add(CreatePage("Súbor miest (mesta.bin)", cityDump));
        Controls.Add(tabs);
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-63)
    // písmo s pevnou šírkou, aby stĺpce výpisu boli pod sebou
    private static TabPage CreatePage(string title, string content)
    {
        TextBox text = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            WordWrap = false,
            ScrollBars = ScrollBars.Both,
            Dock = DockStyle.Fill,
            Font = new Font(FontFamily.GenericMonospace, 9),
            Text = content
        };
        TabPage page = new TabPage(title);
        page.Controls.Add(text);
        return page;
    }
}
