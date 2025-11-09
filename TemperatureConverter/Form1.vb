Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar

Public Class Form1
    Private thermocoupleConverter As New ThermocoupleConverter()
    Private rtdConverter As New RTDConverter()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Инициализация ComboBox для термопар
        cmbThermocoupleType.Items.AddRange({"Тип R ТПП", "Тип S ТПП", "Тип B ТПР", "Тип J ТЖК", "Тип T ТМК", "Тип E ТХКн", "Тип K ТХА", "Тип N ТНН", "Тип A-1 ТВР", "Тип A-2 ТВР", "Тип A-3 ТВР", "Тип L ТХК", "Тип M ТМК"})
        cmbThermocoupleType.SelectedIndex = 0

        ' Инициализация ComboBox для RTD
        cmbRTDType.Items.AddRange({"Pt10 [α = 0.00385]", "Pt50 [α = 0.00385]", "Pt100 [α = 0.00385]", "Pt500 [α = 0.00385]", "Pt1000 [α = 0.00385]"})
        cmbRTDType.Items.AddRange({"10П [α = 0.00391]", "50П [α = 0.00391]", "100П [α = 0.00391]", "500П [α = 0.00391]", "1000П [α = 0.00391]"})
        cmbRTDType.Items.AddRange({"10М [α = 0.00428]", "50М [α = 0.00428]", "100М [α = 0.00428]"})
        cmbRTDType.Items.AddRange({"10М [α = 0.00426]", "50М [α = 0.00426]", "100М [α = 0.00426]"})
        cmbRTDType.Items.AddRange({"50Н [α = 0.00617]", "100Н [α = 0.00617]", "500Н [α = 0.00617]", "1000Н [α = 0.00617]"})
        cmbRTDType.SelectedIndex = 0

        ' Настройка NumericUpDown
        nudTemperature.DecimalPlaces = 1
        nudTemperature.Minimum = -270
        nudTemperature.Maximum = 2501

        nudMillivolts.DecimalPlaces = 3
        nudMillivolts.Minimum = -20
        nudMillivolts.Maximum = 100

        nudRTDTemperature.DecimalPlaces = 1
        nudRTDTemperature.Minimum = -200
        nudRTDTemperature.Maximum = 850

        nudResistance.DecimalPlaces = 3
        nudResistance.Minimum = 0
        nudResistance.Maximum = 3951.64

    End Sub
    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        BeginInvoke(Sub()
                        Select Case TabControl1.SelectedTab.Name
                            Case "TabPage1"
                                nudTemperature.Focus()
                            Case "TabPage2"
                                nudRTDTemperature.Focus()
                        End Select
                    End Sub)
    End Sub

    ' === ТЕРМОПАРЫ ===
    Private Sub cmbThermocoupleType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbThermocoupleType.SelectedIndexChanged
        ' Проверяем, что что-то выбрано
        If cmbThermocoupleType.SelectedIndex >= 0 Then
            Select Case cmbThermocoupleType.SelectedItem.ToString()
                Case "Тип R ТПП"
                    lblThermocoupleTypeDesc.Text = "ТПП (Платина — 13% родий/платина)" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 1" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 50 до 1768 °C"
                Case "Тип S ТПП"
                    lblThermocoupleTypeDesc.Text = "ТПП (Платина — 10% родий/платина)" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 2" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 50 до 1768 °C"
                Case "Тип B ТПР"
                    lblThermocoupleTypeDesc.Text = "ТПР (Платина — 30% родий/платина — 6% родий)" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 3" & vbCrLf & "Диапазон измерения" & vbCrLf & "от 0 до 1820 °C"
                Case "Тип J ТЖК"
                    lblThermocoupleTypeDesc.Text = "ТЖК [Железо/медь — никель (железо/константан)]" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 4" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 210 до 1200 °C"
                Case "Тип T ТМК"
                    lblThermocoupleTypeDesc.Text = "ТМК [Медь/медь — никель (медь/константан)]" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 5" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 270 до 400 °C"
                Case "Тип E ТХКн"
                    lblThermocoupleTypeDesc.Text = "ТХКн [Никель — хром/медь — никель (хромель/константан)]" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 6" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 270 до 1000 °C"
                Case "Тип K ТХА"
                    lblThermocoupleTypeDesc.Text = "ТХА [Никель — хром/никель — алюминий (хромель/алюмель)]" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 7" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 270 до 1372 °C"
                Case "Тип N ТНН"
                    lblThermocoupleTypeDesc.Text = "ТНН [Никель — хром — кремний/никель — кремний (нихросил/нисил)]" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 8" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 270 до 1300 °C"
                Case "Тип A-1 ТВР"
                    lblThermocoupleTypeDesc.Text = "ТВР (Вольфрам — рений/вольфрам — рений)" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 9" & vbCrLf & "Диапазон измерения" & vbCrLf & "от 0 до 2500 °C"
                Case "Тип A-2 ТВР"
                    lblThermocoupleTypeDesc.Text = "ТВР (Вольфрам — рений/вольфрам — рений)" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 10" & vbCrLf & "Диапазон измерения" & vbCrLf & "от 0 до 1800 °C"
                Case "Тип A-3 ТВР"
                    lblThermocoupleTypeDesc.Text = "ТВР (Вольфрам — рений/вольфрам — рений)" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 11" & vbCrLf & "Диапазон измерения" & vbCrLf & "от 0 до 1800 °C"
                Case "Тип L ТХК"
                    lblThermocoupleTypeDesc.Text = "ТХК (Хромель/копель)" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 12" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 200 до 800 °C"
                Case "Тип M ТМК"
                    lblThermocoupleTypeDesc.Text = "ТМК (Медь/копель)" & vbCrLf & "ГОСТ Р 8.585-2001. Таблица 13" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 200 до 100 °C"
                Case Else
                    lblThermocoupleTypeDesc.Text = cmbThermocoupleType.SelectedItem.ToString()
            End Select
        End If
    End Sub
    Private Sub nudTemperature_Enter(sender As Object, e As EventArgs) Handles nudTemperature.Enter
        BeginInvoke(Sub() nudTemperature.Select(0, nudTemperature.Text.Length))
    End Sub
    Private Sub btnTempToMV_Click(sender As Object, e As EventArgs) Handles btnTempToMV.Click
        Try
            Dim thermocoupleType As String = cmbThermocoupleType.SelectedItem.ToString()
            Dim temperature As Double = nudTemperature.Value
            Dim millivolts As Double = thermocoupleConverter.TemperatureToMillivolts(thermocoupleType, temperature)

            nudMillivolts.Value = CDec(millivolts)
            lblThermocoupleResult.Text = $"{temperature:F1} °C = {millivolts:F3} мВ"
            lblThermocoupleResult.ForeColor = Color.Green
        Catch ex As Exception
            lblThermocoupleResult.Text = "Ошибка: " & ex.Message
            lblThermocoupleResult.ForeColor = Color.Red
        End Try
    End Sub
    Private Sub nudTemperature_KeyDown(sender As Object, e As KeyEventArgs) Handles nudTemperature.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnTempToMV.PerformClick()
        End If
    End Sub
    Private Sub nudMillivolts_Enter(sender As Object, e As EventArgs) Handles nudMillivolts.Enter
        BeginInvoke(Sub() nudMillivolts.Select(0, nudMillivolts.Text.Length))
    End Sub
    Private Sub btnMVToTemp_Click(sender As Object, e As EventArgs) Handles btnMVToTemp.Click
        Try
            Dim thermocoupleType As String = cmbThermocoupleType.SelectedItem.ToString()
            Dim millivolts As Double = nudMillivolts.Value
            Dim temperature As Double = thermocoupleConverter.MillivoltsToTemperature(thermocoupleType, millivolts)

            nudTemperature.Value = CDec(temperature)
            lblThermocoupleResult.Text = $"{millivolts:F3} мВ = {temperature:F1} °C"
            lblThermocoupleResult.ForeColor = Color.Green
        Catch ex As Exception
            lblThermocoupleResult.Text = "Ошибка: " & ex.Message
            lblThermocoupleResult.ForeColor = Color.Red
        End Try
    End Sub
    Private Sub nudMillivolts_KeyDown(sender As Object, e As KeyEventArgs) Handles nudMillivolts.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnMVToTemp.PerformClick()
        End If
    End Sub

    ' === ТЕРМОМЕТРЫ СОПРОТИВЛЕНИЯ ===
    Private Sub cmbRTDType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbRTDType.SelectedIndexChanged
        ' Проверяем, что что-то выбрано
        If cmbRTDType.SelectedIndex >= 0 Then
            Select Case cmbRTDType.SelectedItem.ToString()
                Case "Pt10 [α = 0.00385]", "Pt50 [α = 0.00385]", "Pt100 [α = 0.00385]", "Pt500 [α = 0.00385]", "Pt1000 [α = 0.00385]"
                    lblRTDTypeDesc.Text = "Платиновые термопреобразователи сопротивления" & vbCrLf & "ГОСТ 6651-2009. Таблица А.1" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 200 до 850 °C"
                Case "10П [α = 0.00391]", "50П [α = 0.00391]", "100П [α = 0.00391]", "500П [α = 0.00391]", "1000П [α = 0.00391]"
                    lblRTDTypeDesc.Text = "Платиновые термопреобразователи сопротивления" & vbCrLf & "ГОСТ 6651-2009. Таблица А.2" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 200 до 850 °C"
                Case "10М [α = 0.00428]", "50М [α = 0.00428]", "100М [α = 0.00428]"
                    lblRTDTypeDesc.Text = "Медные термопреобразователи сопротивления" & vbCrLf & "ГОСТ 6651-2009. Таблица А.3" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 180 до 200 °C"
                Case "10М [α = 0.00426]", "50М [α = 0.00426]", "100М [α = 0.00426]"
                    lblRTDTypeDesc.Text = "Медные термопреобразователи сопротивления" & vbCrLf & "ГОСТ 6651-2009. Таблица А.4" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 50 до 200 °C"
                Case "50Н [α = 0.00617]", "100Н [α = 0.00617]", "500Н [α = 0.00617]", "1000Н [α = 0.00617]"
                    lblRTDTypeDesc.Text = "Никелевые термопреобразователи сопротивления" & vbCrLf & "ГОСТ 6651-2009. Таблица А.5" & vbCrLf & "Диапазон измерения" & vbCrLf & "от минус 60 до 180 °C"
                Case Else
                    lblRTDTypeDesc.Text = cmbRTDType.SelectedItem.ToString()
            End Select
        End If
    End Sub
    Private Sub nudRTDTemperature_Enter(sender As Object, e As EventArgs) Handles nudRTDTemperature.Enter
        BeginInvoke(Sub() nudRTDTemperature.Select(0, nudRTDTemperature.Text.Length))
    End Sub
    Private Sub btnRTDTempToR_Click(sender As Object, e As EventArgs) Handles btnRTDTempToR.Click
        Try
            Dim rtdType As String = cmbRTDType.SelectedItem.ToString()
            Dim temperature As Double = nudRTDTemperature.Value
            Dim resistance As Double = rtdConverter.TemperatureToResistance(rtdType, temperature)

            nudResistance.Value = CDec(resistance)
            lblRTDResult.Text = $"{temperature:F1} °C = {resistance:F3} Ω"
            lblRTDResult.ForeColor = Color.Green
        Catch ex As Exception
            lblRTDResult.Text = "Ошибка: " & ex.Message
            lblRTDResult.ForeColor = Color.Red
        End Try
    End Sub
    Private Sub nudRTDTemperature_KeyDown(sender As Object, e As KeyEventArgs) Handles nudRTDTemperature.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnRTDTempToR.PerformClick()
        End If
    End Sub
    Private Sub nudResistance_Enter(sender As Object, e As EventArgs) Handles nudResistance.Enter
        BeginInvoke(Sub() nudResistance.Select(0, nudResistance.Text.Length))
    End Sub
    Private Sub btnRToRTDTemp_Click(sender As Object, e As EventArgs) Handles btnRToRTDTemp.Click
        Try
            Dim rtdType As String = cmbRTDType.SelectedItem.ToString()
            Dim resistance As Double = nudResistance.Value
            Dim temperature As Double = rtdConverter.ResistanceToTemperature(rtdType, resistance)

            nudRTDTemperature.Value = CDec(temperature)
            lblRTDResult.Text = $"{resistance:F3} Ω = {temperature:F1} °C"
            lblRTDResult.ForeColor = Color.Green
        Catch ex As Exception
            lblRTDResult.Text = "Ошибка: " & ex.Message
            lblRTDResult.ForeColor = Color.Red
        End Try
    End Sub
    Private Sub nudResistance_KeyDown(sender As Object, e As KeyEventArgs) Handles nudResistance.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnRToRTDTemp.PerformClick()
        End If
    End Sub

#Region "Прочие обработчики"
    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Try
            Process.Start("http://www.milvas.ru")
        Catch ex As Exception
            MessageBox.Show("Не удалось открыть ссылку: " & ex.Message, "Ошибка",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
        Try
            Process.Start("http://www.milvas.ru")
        Catch ex As Exception
            MessageBox.Show("Не удалось открыть ссылку: " & ex.Message, "Ошибка",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnThermocoupleHelp_Click(sender As Object, e As EventArgs) Handles btnThermocoupleHelp.Click
        ' Сохраняем временно
        'Dim tempFile As String = Path.Combine(Path.GetTempPath(), "document.pdf")
        'File.WriteAllBytes(tempFile, My.Resources.GOST_P_8_585_2001)
        ' Открываем в браузере/PDF reader по умолчанию
        'Process.Start(tempFile)

        Try
            ' Всегда используем уникальное имя
            Dim tempFile As String = Path.Combine(Path.GetTempPath(), $"help_{Guid.NewGuid():N}.pdf")
            File.WriteAllBytes(tempFile, My.Resources.GOST_P_8_585_2001)
            Process.Start(tempFile)
        Catch ex As UnauthorizedAccessException
            ' При ошибке доступа используем папку документов
            Try
                Dim docsPath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                Dim altFile As String = Path.Combine(docsPath, "thermocouple_help.pdf")
                File.WriteAllBytes(altFile, My.Resources.GOST_P_8_585_2001)
                Process.Start(altFile)
            Catch ex2 As Exception
                MessageBox.Show("Не удалось открыть справку. Проверьте права доступа.", "Ошибка")
            End Try
        Catch ex As Exception
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка")
        End Try
    End Sub

    Private Sub btnRTDHelp_Click(sender As Object, e As EventArgs) Handles btnRTDHelp.Click
        ' Сохраняем временно
        'Dim tempFile As String = Path.Combine(Path.GetTempPath(), "document.pdf")
        'File.WriteAllBytes(tempFile, My.Resources.GOST_6651_2009)
        ' Открываем в браузере/PDF reader по умолчанию
        'Process.Start(tempFile)

        Try
            ' Всегда используем уникальное имя
            Dim tempFile As String = Path.Combine(Path.GetTempPath(), $"help_{Guid.NewGuid():N}.pdf")
            File.WriteAllBytes(tempFile, My.Resources.GOST_6651_2009)
            Process.Start(tempFile)
        Catch ex As UnauthorizedAccessException
            ' При ошибке доступа используем папку документов
            Try
                Dim docsPath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                Dim altFile As String = Path.Combine(docsPath, "thermocouple_help.pdf")
                File.WriteAllBytes(altFile, My.Resources.GOST_6651_2009)
                Process.Start(altFile)
            Catch ex2 As Exception
                MessageBox.Show("Не удалось открыть справку. Проверьте права доступа.", "Ошибка")
            End Try
        Catch ex As Exception
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка")
        End Try
    End Sub
#End Region
End Class