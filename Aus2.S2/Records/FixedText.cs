using System;
using System.IO;

namespace Aus2.S2.Records;

// Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15, AI-52, AI-55)
// text pevnej maximálnej dĺžky v zázname: [dĺžka 1 B][znaky po 2 B (UTF-16)][vynulovaný zvyšok poľa]
public static class FixedText
{
    private const int CharSize = sizeof(char);

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15, AI-52, AI-55)
    // text musí existovať a zmestiť sa do poľa
    public static string Check(string text, int maxLength, string paramName)
    {
        ArgumentNullException.ThrowIfNull(text, paramName);
        if (text.Length > maxLength)
        {
            throw new ArgumentException("Text má " + text.Length + " znakov, maximum je " + maxLength, paramName);
        }
        return text;
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15, AI-52, AI-55)
    // dĺžka, znaky a vynulovaný zvyšok poľa
    public static void Write(Span<byte> field, string text)
    {
        field[0] = (byte)text.Length;
        for (int i = 0; i < text.Length; i++)
        {
            BitConverter.TryWriteBytes(field.Slice(1 + i * CharSize), text[i]);
        }
        field.Slice(1 + text.Length * CharSize).Clear();
    }

    // Kód vytvorený s pomocou AI, zdokumentované v dokumentácii použitia AI (AI-15, AI-52, AI-55)
    // dĺžka väčšia ako maximum znamená poškodený záznam
    public static string Read(ReadOnlySpan<byte> field, int maxLength)
    {
        int length = field[0];
        if (length > maxLength)
        {
            throw new InvalidDataException("Poškodený záznam: dĺžka textu " + length + ", maximum " + maxLength);
        }

        Span<char> chars = stackalloc char[maxLength];
        for (int i = 0; i < length; i++)
        {
            chars[i] = BitConverter.ToChar(field.Slice(1 + i * CharSize));
        }
        return new string(chars.Slice(0, length));
    }
}
