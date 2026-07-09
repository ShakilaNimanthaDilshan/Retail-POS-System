Imports System.Drawing
Imports System.Drawing.Imaging

Module BarcodeHelper

    ''' <summary>
    ''' Generates a Code 128B barcode image from the given text.
    ''' Returns a Bitmap you can draw onto a PrintDocument.
    ''' </summary>
    Public Function GenerateBarcode128(data As String, width As Integer, height As Integer) As Bitmap

        ' ── Code 128B full pattern table (indices 0–102 = value patterns, 103 = stop) ──
        ' Each string = 6 bar/space widths (bars alternate black/white starting with black)
        Dim patterns() As String = {
            "212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312",
            "132212", "221213", "221312", "231212", "112232", "122132", "122231", "113222",
            "123122", "123221", "223211", "221132", "221231", "213212", "223112", "312131",
            "311222", "321122", "321221", "312212", "322112", "322211", "212123", "212321",
            "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
            "231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121",
            "313121", "211331", "231131", "213113", "213311", "213131", "311123", "311321",
            "331121", "312113", "312311", "332111", "314111", "221411", "431111", "111224",
            "111422", "121124", "121421", "141122", "141221", "112214", "112412", "132214",
            "111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112",
            "421211", "212141", "214121", "412121", "111143", "111341", "131141", "114113",
            "114311", "411113", "411311", "113141", "114131", "311141", "411131", "211412",
            "211214", "211232", "231212", "112232", "211133",
            "2331112"  ' index 103 = STOP symbol (7 modules, special case)
        }

        ' Start B = value 104 in Code 128, pattern index 104 in full table
        ' We handle Start/Stop separately with their known fixed patterns
        Const StartBPattern As String = "211412"   ' Start Code B
        Const StopPattern As String = "2331112"    ' Stop (7 modules)

        ' Validate all characters are in Code 128B range (ASCII 32–126)
        For Each ch As Char In data
            Dim ascii As Integer = AscW(ch)
            If ascii < 32 OrElse ascii > 126 Then
                Throw New ArgumentException("Character out of Code 128B range: " & ch)
            End If
        Next

        ' ── Build symbol list (values 0–102 map to Code 128B chars space=0 .. DEL=95, FNC=96-102) ──
        Dim symbolValues As New List(Of Integer)

        ' Start B (value 104)
        Dim checksum As Integer = 104

        ' Data symbols
        For i As Integer = 0 To data.Length - 1
            Dim v As Integer = AscW(data(i)) - 32   ' space=0, !  =1, ... ~=94
            symbolValues.Add(v)
            checksum += v * (i + 1)
        Next

        ' Check symbol
        Dim checkVal As Integer = checksum Mod 103
        symbolValues.Add(checkVal)

        ' ── Build bar sequence ──
        Dim bars As New List(Of Integer)   ' list of widths; index 0 = black bar

        ' Append a pattern string as alternating bar widths
        Dim AppendPattern As Action(Of String) = Sub(pat As String)
                                                     For Each c As Char In pat
                                                         bars.Add(CInt(c.ToString()))
                                                     Next
                                                 End Sub

        ' Leading quiet zone (white) — represented as width 10 white
        ' We'll just leave 10 pixels margin when drawing

        AppendPattern(StartBPattern)

        For Each v As Integer In symbolValues
            If v < 0 OrElse v > 102 Then
                Throw New Exception("Symbol value out of range: " & v)
            End If
            AppendPattern(patterns(v))
        Next

        AppendPattern(StopPattern)

        ' ── Render to Bitmap ──
        ' Count total modules
        Dim totalModules As Integer = 0
        For Each w As Integer In bars
            totalModules += w
        Next

        ' Add quiet zone (10 modules each side)
        Dim quietZone As Integer = 10
        Dim totalWithQuiet As Integer = totalModules + quietZone * 2

        Dim bmp As New Bitmap(width, height, PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.White)

            Dim moduleWidth As Double = CDbl(width) / totalWithQuiet
            Dim xPos As Double = quietZone * moduleWidth   ' start after quiet zone

            For i As Integer = 0 To bars.Count - 1
                Dim barWidth As Double = bars(i) * moduleWidth
                If i Mod 2 = 0 Then
                    ' Black bar
                    g.FillRectangle(Brushes.Black,
                                    CSng(xPos), 0,
                                    CSng(Math.Ceiling(barWidth)), height)
                End If
                ' White spaces: just skip (background is white)
                xPos += barWidth
            Next
        End Using

        Return bmp
    End Function

End Module