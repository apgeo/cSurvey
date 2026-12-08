Module modText
    Public Function GetNumber(ByVal Text As String) As Double
        Dim sTemp As String = Text
        sTemp = sTemp.Replace(",", "")
        sTemp = sTemp.Replace(".", Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator)
        Try
            Return Double.Parse(sTemp)
        Catch
            Return 0
        End Try
    End Function

    Public Function AlignLeft(ByVal Text As String, ByVal Chars As Integer) As String
        Try
            Return Text & Space(Chars - Text.Length)
        Catch
            Return Space(Chars)
        End Try
    End Function

    Public Function AlignRight(ByVal Text As String, ByVal Chars As Integer) As String
        Try
            Return Space(Chars - Text.Length) & Text
        Catch
            Return Space(Chars)
        End Try
    End Function

    Public Function FormatNumber(ByVal Number As Integer, Optional ByVal Style As String = "") As String
        Dim sTemp As String = Strings.Format(Number, Style)
        sTemp = sTemp.Replace(Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, ".")
        Return sTemp
    End Function

    Public Function FormatNumber(ByVal Number As Single, Optional ByVal Style As String = "") As String
        Dim sTemp As String = Strings.Format(Number, Style)
        sTemp = sTemp.Replace(Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, ".")
        Return sTemp
    End Function

    Public Function FormatNumber(ByVal Number As Double, Optional ByVal Style As String = "") As String
        Dim sTemp As String = Strings.Format(Number, Style)
        sTemp = sTemp.Replace(Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, ".")
        Return sTemp
    End Function

    Public Function FormatNumber(ByVal Number As Decimal, Optional ByVal Style As String = "") As String
        Dim sTemp As String = Strings.Format(Number, Style)
        sTemp = sTemp.Replace(Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, ".")
        Return sTemp
    End Function

    Function CountLeadingSpaces(input As String) As Integer
        If String.IsNullOrEmpty(input) Then
            Return 0
        Else
            Dim count As Integer = 0
            For Each c As Char In input
                If c = " "c Then
                    count += 1
                Else
                    Exit For
                End If
            Next
            Return count
        End If
    End Function

    Public Function GetTextFileEncoding(ByVal Filename As String) As System.Text.Encoding
        Return GetTextEncoding(IO.File.ReadAllBytes(Filename), System.Text.Encoding.Default)
    End Function

    Public Function GetTextEncoding(ByVal Data As Byte(), ByVal DefaultEncoding As System.Text.Encoding) As System.Text.Encoding
        'text files from other programs are UTF-8 or use the Windows ANSI code page: valid UTF-8 (plain ASCII included) is read as UTF-8, anything else with the ANSI code page
        'a BOM, if present, is still detected by the StreamReader
        Dim oUTF8 As System.Text.Encoding = New System.Text.UTF8Encoding(False, True)
        Try
            Call oUTF8.GetCharCount(Data)
            Return System.Text.Encoding.UTF8
        Catch ex As System.Text.DecoderFallbackException
            Return DefaultEncoding
        End Try
    End Function
End Module
