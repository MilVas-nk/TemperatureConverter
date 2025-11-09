Public Class RTDConverter

    Public Function TemperatureToResistance(rtdType As String, temperature As Double) As Double
        Select Case rtdType
            Case "Pt10 [α = 0.00385]"
                Return CalculatePt100_TempToR(temperature) / 10
            Case "Pt50 [α = 0.00385]"
                Return CalculatePt100_TempToR(temperature) / 2
            Case "Pt100 [α = 0.00385]"
                Return CalculatePt100_TempToR(temperature)
            Case "Pt500 [α = 0.00385]"
                Return CalculatePt100_TempToR(temperature) * 5
            Case "Pt1000 [α = 0.00385]"
                Return CalculatePt100_TempToR(temperature) * 10
            Case "10П [α = 0.00391]"
                Return Calculate100P_TempToR(temperature) / 10
            Case "50П [α = 0.00391]"
                Return Calculate100P_TempToR(temperature) / 2
            Case "100П [α = 0.00391]"
                Return Calculate100P_TempToR(temperature)
            Case "500П [α = 0.00391]"
                Return Calculate100P_TempToR(temperature) * 5
            Case "1000П [α = 0.00391]"
                Return Calculate100P_TempToR(temperature) * 10
            Case "10М [α = 0.00428]"
                Return Calculate100M_TempToR(temperature) / 10
            Case "50М [α = 0.00428]"
                Return Calculate100M_TempToR(temperature) / 2
            Case "100М [α = 0.00428]"
                Return Calculate100M_TempToR(temperature)
            Case "10М [α = 0.00426]"
                Return Calculate100Ma_TempToR(temperature) / 10
            Case "50М [α = 0.00426]"
                Return Calculate100Ma_TempToR(temperature) / 2
            Case "100М [α = 0.00426]"
                Return Calculate100Ma_TempToR(temperature)
            Case "50Н [α = 0.00617]"
                Return Calculate100H_TempToR(temperature) / 2
            Case "100Н [α = 0.00617]"
                Return Calculate100H_TempToR(temperature)
            Case "500Н [α = 0.00617]"
                Return Calculate100H_TempToR(temperature) * 5
            Case "1000Н [α = 0.00617]"
                Return Calculate100H_TempToR(temperature) * 10
            Case Else
                Throw New ArgumentException("Неизвестный тип RTD")
        End Select
        Return Nothing
    End Function
    Public Function ResistanceToTemperature(rtdType As String, resistance As Double) As Double
        Select Case rtdType
            Case "Pt10 [α = 0.00385]"
                Return CalculatePt100_RToTemp(resistance * 10)
            Case "Pt50 [α = 0.00385]"
                Return CalculatePt100_RToTemp(resistance * 2)
            Case "Pt100 [α = 0.00385]"
                Return CalculatePt100_RToTemp(resistance)
            Case "Pt500 [α = 0.00385]"
                Return CalculatePt100_RToTemp(resistance / 5)
            Case "Pt1000 [α = 0.00385]"
                Return CalculatePt100_RToTemp(resistance / 10)
            Case "10П [α = 0.00391]"
                Return Calculate100P_RToTemp(resistance * 10)
            Case "50П [α = 0.00391]"
                Return Calculate100P_RToTemp(resistance * 2)
            Case "100П [α = 0.00391]"
                Return Calculate100P_RToTemp(resistance)
            Case "500П [α = 0.00391]"
                Return Calculate100P_RToTemp(resistance / 5)
            Case "1000П [α = 0.00391]"
                Return Calculate100P_RToTemp(resistance / 10)
            Case "10М [α = 0.00428]"
                Return Calculate100M_RToTemp(resistance * 10)
            Case "50М [α = 0.00428]"
                Return Calculate100M_RToTemp(resistance * 2)
            Case "100М [α = 0.00428]"
                Return Calculate100M_RToTemp(resistance)
            Case "10М [α = 0.00426]"
                Return Calculate100Ma_RToTemp(resistance * 10)
            Case "50М [α = 0.00426]"
                Return Calculate100Ma_RToTemp(resistance * 2)
            Case "100М [α = 0.00426]"
                Return Calculate100Ma_RToTemp(resistance)
            Case "50Н [α = 0.00617]"
                Return Calculate100H_RToTemp(resistance * 2)
            Case "100Н [α = 0.00617]"
                Return Calculate100H_RToTemp(resistance)
            Case "500Н [α = 0.00617]"
                Return Calculate100H_RToTemp(resistance / 5)
            Case "1000Н [α = 0.00617]"
                Return Calculate100H_RToTemp(resistance / 10)
            Case Else
                Throw New ArgumentException("Неизвестный тип RTD")
        End Select
        Return Nothing
    End Function

    ' === Тип ТС: Платиновый Pt (ГОСТ 6651-2009) ===
    Private Function CalculatePt100_TempToR(temp As Double) As Double
        Dim R0 As Double = 100 ' Сопротивление при 0 °C
        Dim A As Double = 3.9083 * Math.Pow(10, -3)
        Dim B As Double = -5.775 * Math.Pow(10, -7)
        Dim C As Double = -4.183 * Math.Pow(10, -12)

        If temp >= -200 And temp <= 0 Then
            ' Для отрицательных температур: R(t) = R0(1 + At + Bt² + C(t-100)t³)
            Return Math.Round(R0 * (1 + A * temp + B * (temp ^ 2) + C * (temp - 100) * (temp ^ 3)), 3)
        ElseIf temp >= 0 And temp <= 850 Then
            ' Для положительных температур: R(t) = R0(1 + At + Bt²)
            Return Math.Round(R0 * (1 + A * temp + B * (temp ^ 2)), 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculatePt100_RToTemp(resistance As Double) As Double
        Dim R0 As Double = 100 ' Сопротивление при 0 °C
        Dim ratio As Double = resistance / R0
        Dim A As Double = 3.9083 * Math.Pow(10, -3)
        Dim B As Double = -5.775 * Math.Pow(10, -7)
        Dim D() As Double = {0, 255.819, 9.1455, -2.92363, 1.7909} ' D0 не используется
        Dim t(4) As Double

        If ratio < 1 Then
            ' Для отрицательных температур
            For i As Integer = 1 To 4
                t(i) = D(i) * Math.Pow((ratio - 1), i)
                t(0) += t(i)
            Next
            Return Math.Round(t(0), 1)
        ElseIf ratio >= 1 Then
            ' Для положительных температур
            Return Math.Round((Math.Sqrt(Math.Pow(A, 2) - 4 * B * (1 - ratio)) - A) / (2 * B), 1)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип ТС: Платиновый П (ГОСТ 6651-2009) ===
    Private Function Calculate100P_TempToR(temp As Double) As Double
        Dim R0 As Double = 100  ' Сопротивление при 0 °C
        Dim A As Double = 3.969 * Math.Pow(10, -3)
        Dim B As Double = -5.841 * Math.Pow(10, -7)
        Dim C As Double = -4.33 * Math.Pow(10, -12)

        If temp >= -200 And temp <= 0 Then
            ' Для отрицательных температур: R(t) = R0(1 + At + Bt² + C(t-100)t³)
            Return Math.Round(R0 * (1 + A * temp + B * (temp ^ 2) + C * (temp - 100) * (temp ^ 3)), 3)
        ElseIf temp >= 0 And temp <= 850 Then
            ' Для положительных температур: R(t) = R0(1 + At + Bt²)
            Return Math.Round(R0 * (1 + A * temp + B * (temp ^ 2)), 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function Calculate100P_RToTemp(resistance As Double) As Double
        Dim R0 As Double = 100
        Dim ratio As Double = resistance / R0
        Dim A As Double = 3.969 * Math.Pow(10, -3)
        Dim B As Double = -5.841 * Math.Pow(10, -7)
        Dim D() As Double = {0, 251.903, 8.80035, -2.91506, 1.67611} ' D0 не используется
        Dim t(4) As Double

        If ratio < 1 Then
            ' Для отрицательных температур
            For i As Integer = 1 To 4
                t(i) = D(i) * Math.Pow((ratio - 1), i)
                t(0) += t(i)
            Next
            Return Math.Round(t(0), 1)
        ElseIf ratio >= 1 Then
            ' Для положительных температур
            Return Math.Round((Math.Sqrt(Math.Pow(A, 2) - 4 * B * (1 - ratio)) - A) / (2 * B), 1)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип ТС: Медный М (ГОСТ 6651-2009) ===
    ' α=0.00428
    Private Function Calculate100M_TempToR(temp As Double) As Double
        Dim R0 As Double = 100 ' Сопротивление при 0 °C
        Dim A As Double = 4.28 * Math.Pow(10, -3)
        Dim B As Double = -6.2032 * Math.Pow(10, -7)
        Dim C As Double = 8.5154 * Math.Pow(10, -10)

        If temp >= -180 And temp <= 0 Then
            ' Для отрицательных температур: R(t) = R0(1 + At + Bt(t + 6,7 °C) + Ct³)
            Return Math.Round(R0 * (1 + A * temp + B * temp * (temp + 6.7) + C * Math.Pow(temp, 3)), 3)
        ElseIf temp >= 0 And temp <= 200 Then
            ' Для положительных температур: R(t) = R0(1 + At)
            Return Math.Round(R0 * (1 + A * temp), 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function Calculate100M_RToTemp(resistance As Double) As Double
        Dim R0 As Double = 100 ' Сопротивление при 0 °C
        Dim ratio As Double = resistance / R0
        Dim A As Double = 4.28 * Math.Pow(10, -3)
        Dim D() As Double = {0, 233.87, 7.937, -2.0062, -0.3953} ' D0 не используется
        Dim t(4) As Double

        If resistance >= 20.528 And resistance <= 100 Then
            ' Для отрицательных температур
            For i As Integer = 1 To 4
                t(i) = D(i) * Math.Pow((ratio - 1), i)
                t(0) += t(i)
            Next
            Return Math.Round(t(0), 1)
        ElseIf resistance >= 100 And resistance <= 185.6 Then
            ' Для положительных температур
            Return Math.Round((ratio - 1) / A, 1)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    ' α=0.00426
    Private Function Calculate100Ma_TempToR(temp As Double) As Double
        Dim R0 As Double = 100  ' Сопротивление при 0 °C
        Dim A As Double = 4.26 * Math.Pow(10, -3)

        If temp >= -50 And temp <= 200 Then
            ' Для всех температур: R(t) = R0(1 + At)
            Return Math.Round(R0 * (1 + A * temp), 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function Calculate100Ma_RToTemp(resistance As Double) As Double
        Dim R0 As Double = 100
        Dim ratio As Double = resistance / R0
        Dim A As Double = 4.26 * Math.Pow(10, -3)

        If resistance >= 78.7 And resistance <= 185.2 Then
            ' Для всех температур
            Return Math.Round((ratio - 1) / A, 1)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип ТС: Никелевый Н (ГОСТ 6651-2009) ===
    Private Function Calculate100H_TempToR(temp As Double) As Double
        Dim R0 As Double = 100 ' Сопротивление при 0 °C
        Dim A As Double = 5.4963 * Math.Pow(10, -3)
        Dim B As Double = 6.7556 * Math.Pow(10, -6)
        Dim C As Double = 9.2004 * Math.Pow(10, -9)

        If temp >= -60 And temp <= 100 Then
            ' Для отрицательных температур: R(t) = R0(1 + At + Bt²)
            Return Math.Round(R0 * (1 + A * temp + B * Math.Pow(temp, 2)), 3)
        ElseIf temp >= 100 And temp <= 180 Then
            ' Для положительных температур: R(t) = R0(1 + At + Bt² + C(t - 100 °C)t²)
            Return Math.Round(R0 * (1 + A * temp + B * Math.Pow(temp, 2) + C * (temp - 100) * Math.Pow(temp, 2)), 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function Calculate100H_RToTemp(resistance As Double) As Double
        Dim R0 As Double = 100 ' Сопротивление при 0 °C
        Dim ratio As Double = resistance / R0
        Dim A As Double = 5.4963 * Math.Pow(10, -3)
        Dim B As Double = 6.7556 * Math.Pow(10, -6)
        Dim D() As Double = {0, 144.096, -25.502, 4.4876} ' D0 не используется
        Dim t(3) As Double

        If resistance >= 69.45 And resistance <= 100 Then
            ' Для отрицательных температур
            Return Math.Round((Math.Sqrt(Math.Pow(A, 2) - 4 * B * (1 - ratio)) - A) / (2 * B), 1)
        ElseIf resistance >= 100 And resistance <= 223.21 Then
            ' Для положительных температур
            For i As Integer = 1 To 3
                t(i) = D(i) * Math.Pow((ratio - 1.6172), i)
                t(0) += t(i)
            Next
            Return Math.Round(100 + t(0), 1)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
End Class