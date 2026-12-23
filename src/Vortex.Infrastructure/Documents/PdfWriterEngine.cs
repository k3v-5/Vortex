using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Vortex.Infrastructure.Documents;

/// <summary>
/// Motor nativo PDF 1.4 sin dependencias externas con soporte multipágina, tablas y codificación WinAnsi para español.
/// </summary>
internal sealed class PdfWriterEngine
{
    public const double PageWidth = 612.0;   // Letter 8.5 in * 72 pt
    public const double PageHeight = 792.0;  // Letter 11 in * 72 pt
    public const double MarginLeft = 40.0;
    public const double MarginRight = 572.0;
    public const double ContentWidth = MarginRight - MarginLeft;

    private static readonly Encoding Latin1 = Encoding.Latin1;
    private readonly List<StringBuilder> _pages = new();
    private StringBuilder _current = null!;
    public double CurrentY { get; private set; }

    public PdfWriterEngine()
    {
        StartNewPage();
    }

    public void StartNewPage()
    {
        _current = new StringBuilder(4096);
        _pages.Add(_current);
        CurrentY = PageHeight - 44.0;
    }

    public void EnsureSpace(double neededHeight, Action? onNewPageHeader = null)
    {
        if (CurrentY - neededHeight < 48.0)
        {
            StartNewPage();
            onNewPageHeader?.Invoke();
        }
    }

    public void Advance(double dy) => CurrentY -= dy;

    public void DrawFilledRect(double x, double yBottom, double width, double height, double r, double g, double b)
    {
        _current.AppendFormat(
            CultureInfo.InvariantCulture,
            "q {0:F3} {1:F3} {2:F3} rg {3:F2} {4:F2} {5:F2} {6:F2} re f Q\n",
            r, g, b, x, yBottom, width, height);
    }

    public void DrawLine(double x1, double y1, double x2, double y2, double lineWidth = 0.6, double gray = 0.78)
    {
        _current.AppendFormat(
            CultureInfo.InvariantCulture,
            "q {0:F2} w {1:F3} G {2:F2} {3:F2} m {4:F2} {5:F2} l S Q\n",
            lineWidth, gray, x1, y1, x2, y2);
    }

    public void DrawText(
        double x,
        double y,
        string? text,
        double fontSize = 9.0,
        bool bold = false,
        double gray = 0.1)
    {
        string safe = EscapePdfString(text ?? string.Empty);
        string fontRef = bold ? "/F2" : "/F1";
        _current.AppendFormat(
            CultureInfo.InvariantCulture,
            "BT {0} {1:F1} Tf {2:F3} g 1 0 0 1 {3:F2} {4:F2} Tm ({5}) Tj ET\n",
            fontRef, fontSize, gray, x, y, safe);
    }

    public void DrawRightText(double rightX, double y, string? text, double fontSize = 9.0, bool bold = false, double gray = 0.1)
    {
        string val = text ?? string.Empty;
        double estWidth = val.Length * fontSize * (bold ? 0.54 : 0.49);
        DrawText(Math.Max(MarginLeft, rightX - estWidth), y, val, fontSize, bold, gray);
    }

    public void DrawWrappedText(
        double x,
        double maxWidth,
        string? text,
        double fontSize = 8.0,
        double lineHeight = 11.0,
        bool bold = false,
        double gray = 0.15)
    {
        int approxChars = Math.Max(16, (int)(maxWidth / (fontSize * 0.50)));
        foreach (string line in WrapText(text ?? string.Empty, approxChars))
        {
            EnsureSpace(lineHeight + 4.0);
            DrawText(x, CurrentY, line, fontSize, bold, gray);
            CurrentY -= lineHeight;
        }
    }

    public byte[] BuildBytes()
    {
        using var ms = new MemoryStream(16384);
        WriteAscii(ms, "%PDF-1.4\n%\u00e2\u00e3\u00cf\u00d3\n");

        // Object layout:
        // 1: Catalog, 2: Pages, 3: Font F1 Helvetica, 4: Font F2 Helvetica-Bold
        // Then per page (2 objects): pageObjId, contentObjId
        int pageCount = _pages.Count;
        int totalObjects = 4 + (pageCount * 2);
        var offsets = new long[totalObjects + 1];

        var pageIds = new List<int>(pageCount);
        for (int i = 0; i < pageCount; i++)
        {
            pageIds.Add(5 + (i * 2));
        }

        WriteObject(ms, offsets, 1, "<< /Type /Catalog /Pages 2 0 R >>");
        string kids = string.Join(" ", pageIds.ConvertAll(id => $"{id} 0 R"));
        WriteObject(ms, offsets, 2, $"<< /Type /Pages /Kids [ {kids} ] /Count {pageCount} >>");
        WriteObject(ms, offsets, 3, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
        WriteObject(ms, offsets, 4, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");

        for (int i = 0; i < pageCount; i++)
        {
            int pageObjId = 5 + (i * 2);
            int contentObjId = pageObjId + 1;

            string pageDict = string.Format(
                CultureInfo.InvariantCulture,
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {0:F0} {1:F0}] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {2} 0 R >>",
                PageWidth, PageHeight, contentObjId);
            WriteObject(ms, offsets, pageObjId, pageDict);

            byte[] contentBytes = Latin1.GetBytes(_pages[i].ToString());
            offsets[contentObjId] = ms.Position;
            WriteAscii(ms, $"{contentObjId} 0 obj\n<< /Length {contentBytes.Length} >>\nstream\n");
            ms.Write(contentBytes, 0, contentBytes.Length);
            WriteAscii(ms, "\nendstream\nendobj\n");
        }

        long xrefOffset = ms.Position;
        WriteAscii(ms, $"xref\n0 {totalObjects + 1}\n0000000000 65535 f \n");
        for (int id = 1; id <= totalObjects; id++)
        {
            WriteAscii(ms, $"{offsets[id]:D10} 00000 n \n");
        }

        WriteAscii(ms, $"trailer\n<< /Size {totalObjects + 1} /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");
        return ms.ToArray();
    }

    private static void WriteObject(MemoryStream ms, long[] offsets, int objId, string body)
    {
        offsets[objId] = ms.Position;
        WriteAscii(ms, $"{objId} 0 obj\n{body}\nendobj\n");
    }

    private static void WriteAscii(MemoryStream ms, string text)
    {
        byte[] bytes = Latin1.GetBytes(text);
        ms.Write(bytes, 0, bytes.Length);
    }

    public static IReadOnlyList<string> WrapText(string text, int maxCharsPerLine)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(text))
            return result;

        foreach (string paragraph in text.Replace("\r\n", "\n").Split('\n'))
        {
            if (paragraph.Length <= maxCharsPerLine)
            {
                result.Add(paragraph);
                continue;
            }

            int pos = 0;
            while (pos < paragraph.Length)
            {
                int len = Math.Min(maxCharsPerLine, paragraph.Length - pos);
                if (pos + len < paragraph.Length)
                {
                    int lastSpace = paragraph.LastIndexOf(' ', pos + len - 1, len);
                    if (lastSpace > pos + (maxCharsPerLine / 3))
                    {
                        len = lastSpace - pos + 1;
                    }
                }
                result.Add(paragraph.Substring(pos, len).TrimEnd());
                pos += len;
            }
        }
        return result;
    }

    private static string EscapePdfString(string input)
    {
        var sb = new StringBuilder(input.Length + 8);
        foreach (char ch in input)
        {
            char safe = ch > 255 ? '?' : ch;
            if (safe is '(' or ')' or '\\')
                sb.Append('\\');
            sb.Append(safe);
        }
        return sb.ToString();
    }
}
