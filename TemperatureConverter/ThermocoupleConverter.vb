Public Class ThermocoupleConverter

    Public Function TemperatureToMillivolts(thermocoupleType As String, temperature As Double) As Double
        Select Case thermocoupleType
            Case "Тип R ТПП"
                Return CalculateTypeR_TempToMV(temperature)
            Case "Тип S ТПП"
                Return CalculateTypeS_TempToMV(temperature)
            Case "Тип B ТПР"
                Return CalculateTypeB_TempToMV(temperature)
            Case "Тип J ТЖК"
                Return CalculateTypeJ_TempToMV(temperature)
            Case "Тип T ТМК"
                Return CalculateTypeT_TempToMV(temperature)
            Case "Тип E ТХКн"
                Return CalculateTypeE_TempToMV(temperature)
            Case "Тип K ТХА"
                Return CalculateTypeK_TempToMV(temperature)
            Case "Тип N ТНН"
                Return CalculateTypeN_TempToMV(temperature)
            Case "Тип A-1 ТВР"
                Return CalculateTypeA1_TempToMV(temperature)
            Case "Тип A-2 ТВР"
                Return CalculateTypeA2_TempToMV(temperature)
            Case "Тип A-3 ТВР"
                Return CalculateTypeA3_TempToMV(temperature)
            Case "Тип L ТХК"
                Return CalculateTypeL_TempToMV(temperature)
            Case "Тип M ТМК"
                Return CalculateTypeM_TempToMV(temperature)
            Case Else
                Throw New ArgumentException("Неизвестный тип термопары")
        End Select
        Return Nothing
    End Function
    Public Function MillivoltsToTemperature(thermocoupleType As String, millivolts As Double) As Double
        Select Case thermocoupleType
            Case "Тип R ТПП"
                Return CalculateTypeR_MVToTemp(millivolts)
            Case "Тип S ТПП"
                Return CalculateTypeS_MVToTemp(millivolts)
            Case "Тип B ТПР"
                Return CalculateTypeB_MVToTemp(millivolts)
            Case "Тип J ТЖК"
                Return CalculateTypeJ_MVToTemp(millivolts)
            Case "Тип T ТМК"
                Return CalculateTypeT_MVToTemp(millivolts)
            Case "Тип E ТХКн"
                Return CalculateTypeE_MVToTemp(millivolts)
            Case "Тип K ТХА"
                Return CalculateTypeK_MVToTemp(millivolts)
            Case "Тип N ТНН"
                Return CalculateTypeN_MVToTemp(millivolts)
            Case "Тип A-1 ТВР"
                Return CalculateTypeA1_MVToTemp(millivolts)
            Case "Тип A-2 ТВР"
                Return CalculateTypeA2_MVToTemp(millivolts)
            Case "Тип A-3 ТВР"
                Return CalculateTypeA3_MVToTemp(millivolts)
            Case "Тип L ТХК"
                Return CalculateTypeL_MVToTemp(millivolts)
            Case "Тип M ТМК"
                Return CalculateTypeM_MVToTemp(millivolts)
            Case Else
                Throw New ArgumentException("Неизвестный тип термопары")
        End Select
        Return Nothing
    End Function

    ' === Тип R - ТПП (Платина — 13% родий/платина) ===
    Private Function CalculateTypeR_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -50.1 AndAlso temp <= 1064.18 Then
            Dim A() As Double = {0,           ' A0 0
                0.00528961729765,             ' A1 5.28961729765E-3
                0.0000139166589782,           ' A2 1.39166589782E-5
                -0.0000000238855693017,       ' A3 2.38855693017E-8
                0.0000000000356916001063,     ' A4 3.56916001063E-11
                -0.0000000000000462347666298, ' A5 -4.62347666298E-14
                5.00777441034E-17,            ' A6 5.00777441034E-17
                -3.73105886191E-20,           ' A7 -3.73105886191E-20
                1.57716482367E-23,            ' A8 1.57716482367E-23
                -2.81038625251E-27}           ' A9 -2.81038625251E-27
            Dim t(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                t(i) = A(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return mVResult
        ElseIf temp >= 1064.18 AndAlso temp <= 1664.5 Then
            Dim A() As Double = {2.95157925316, ' A0 2.95157925316
                -0.00252061251332,              ' A1 -2.52061251332E-3
                0.0000159564501865,             ' A2 1.59564501865E-5
                -0.00000000764085947576,        ' A3 -7.64085947576E-9
                0.00000000000205305291024,      ' A4 2.05305291024E-12
                -0.000000000000000293359668173} ' A5 -2.93359668173E-16
            Dim t(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                t(i) = A(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return mVResult
        ElseIf temp >= 1664.5 AndAlso temp <= 1768.1 Then
            Dim A() As Double = {152.232118209, ' A0 1.52232118209E2
                -0.268819888545,                ' A1 -2.68819888545E-1
                0.000171280280471,              ' A2 1.71280280471E-4
                -0.0000000345895706453,         ' A3 -3.45895706453E-8
                -0.00000000000000934633971046}  ' A4 -9.34633971046E-15
            Dim t(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                t(i) = A(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return mVResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeR_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -0.227 AndAlso mV <= 1.923 Then
            Dim C() As Double = {0, ' C0 0
                188.9138,           ' C1 1.8891380E2
                -93.83529,          ' C2 -9.3835290E1
                130.68619,          ' C3 1.3068619E2
                -227.0358,          ' C4 -2.2703580E2
                351.45659,          ' C5 3.5145659E2
                -389.539,           ' C6 -3.8953900E2
                282.39471,          ' C7 2.8239471E2
                -126.07281,         ' C8 -1.2607281E2
                31.353611,          ' C9 3.1353611E1
                -3.3187769}         ' C10 -3.3187769
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 1.923 AndAlso mV <= 11.361 Then
            Dim C() As Double = {13.34584505, ' C0 1.334584505E1
                147.2644573,                  ' C1 1.472644573E2
                -18.44024844,                 ' C2 -1.844024844E1
                4.031129726,                  ' C3 4.031129726
                -0.624942836,                 ' C4 -6.249428360E-1
                0.06468412046,                ' C5 6.468412046E-2
                -0.004458750426,              ' C6 -4.458750426E-3
                0.0001994710149,              ' C7 1.994710149E-4
                -0.00000531340179,            ' C8 -5.313401790E-6
                0.00000006481976217}          ' C9 6.481976217E-8
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 11.361 AndAlso mV <= 19.739 Then
            Dim C() As Double = {-81.99599416, ' C0 -8.199599416E1
                155.3962042,                   ' C1 1.553962042E2
                -8.342197663,                  ' C2 -8.342197663
                0.4279433549,                  ' C3 4.279433549E-1
                -0.0119157791,                 ' C4 -1.191577910E-2
                0.0001492290091}               ' C5 1.492290091E-4
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 19.739 AndAlso mV <= 21.102 Then
            Dim C() As Double = {34061.77836, ' C0 3.406177836E4
                -7023.729171,                 ' C1 -7.023729171E3
                558.2903813,                  ' C2 5.582903813E2
                -19.52394635,                 ' C3 -1.952394635E1
                0.2560740231}                 ' C4 2.560740231E-1
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип S - ТПП (Платина — 10% родий/платина) ===
    Private Function CalculateTypeS_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -50.1 AndAlso temp <= 1064.18 Then
            Dim A() As Double = {0,           ' A0 0
                0.00540313308631,             ' A1 5.40313308631E-3
                0.000012593428974,            ' A2 1.2593428974E-5
                -0.0000000232477968689,       ' A3 -2.32477968689E-8
                0.0000000000322028823036,     ' A4 3.22028823036E-11
                -0.0000000000000331465196389, ' A5 -3.31465196389E-14
                2.55744251786E-17,            ' A6 2.55744251786E-17
                -1.25068871393E-20,           ' A7 -1.25068871393E-20
                2.71443176145E-24}            ' A8 2.71443176145E-24
            Dim t(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                t(i) = A(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return mVResult
        ElseIf temp >= 1064.18 AndAlso temp <= 1664.5 Then
            Dim a() As Double = {1.32900444085, ' A0
                3.34509311344 * Math.Pow(10, -3), ' A1
                6.54805192818 * Math.Pow(10, -6), ' A2
                -1.64856259209 * Math.Pow(10, -9), ' A3
                1.29989605174 * Math.Pow(10, -14)} ' A4
            Dim t(UBound(a)) As Double
            For i As Integer = 0 To UBound(a)
                t(i) = a(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return mVResult
        ElseIf temp >= 1664.5 AndAlso temp <= 1768.1 Then
            Dim A() As Double = {146.628232636, ' A0 1.46628232636E2
                -0.258430516752, ' A1 -2.58430516752E-1
                0.000163693574641, ' A2 1.63693574641E-4
                -0.0000000330439046987, ' A3 -3.30439046987E-8
                -0.00000000000000943223690612} ' A4 -9.43223690612E-15
            Dim t(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                t(i) = A(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return mVResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeS_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -0.237 AndAlso mV <= 1.874 Then
            Dim C() As Double = {0, ' C0 0
                184.94946,          ' C1 1.84949460E2
                -80.0504062,        ' C2 -8.00504062E1
                102.23743,          ' C3 1.02237430E2
                -152.248592,        ' C4 -1.52248592E2
                188.821343,         ' C5 1.88821343E2
                -159.085941,        ' C6 -1.59085941E2
                82.302788,          ' C7 8.23027880E1
                -23.4181944,        ' C8 -2.34181944E1
                2.7978626}          ' C9 2.79786260
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 1.874 AndAlso mV <= 10.332 Then
            Dim C() As Double = {12.91507177, ' C0 1.291507177E1
                146.6298863,                  ' C1 1.466298863E2
                -15.34713402,                 ' C2 -1.534713402E1
                3.145945973,                  ' C3 3.145945973
                -0.4163257839,                ' C4 -4.163257839E-1
                0.03187963771,                ' C5 3.187963771E-2
                -0.0012916375,                ' C6 -1.291637500E-3
                0.00002183475087,             ' C7 2.183475087E-5
                -0.0000001447379511,          ' C8 -1.447379511E-7
                0.000000008211272125}         ' C9 8.211272125E-9
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 10.332 AndAlso mV <= 17.536 Then
            Dim C() As Double = {-80.87801117, ' C0 -8.087801117E1
                162.1573104,                   ' C1 1.621573104E2
                -8.536869453,                  ' C2 -8.536869453
                0.4719686976,                  ' C3 4.719686976E-1
                -0.01441693666,                ' C4 -1.441693666E-2
                0.000208161889}                ' C5 2.081618890E-4
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 17.536 AndAlso mV <= 18.694 Then
            Dim C() As Double = {53338.75126, ' C0 5.333875126E4
                -12358.92298,                 ' C1 -1.235892298E4
                1092.657613,                  ' C2 1.092657613E3
                -42.65693686,                 ' C3 -4.265693686E1
                0.624720542}                  ' C4 6.247205420E-1
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип B - ТПР (Платина — 30% родий/платина — 6% родий) ===
    Private Function CalculateTypeB_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -0.1 AndAlso temp <= 630.615 Then
            Dim A() As Double = {0,           ' A0 0
                -0.00024650818346,            ' A1 -2.4650818346E-4
                0.0000059040421171,           ' A2 5.9040421171E-6
                -0.0000000013257931636,      ' A3 -1.3257931636E-9
                0.0000000000015668291901,     ' A4 1.5668291901E-12
                -0.000000000000001694452924, ' A5 -1.6944529240E-15
                6.2990347094E-19}             ' A6 6.2990347094E-19
            Dim t(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                t(i) = A(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return mVResult
        ElseIf temp >= 630.615 AndAlso temp <= 1820.1 Then
            Dim a() As Double = {-3.8938168621, ' A0 -3.8938168621
                0.02857174747,                  ' A1 2.8571747470E-2
                -0.000084885104785,             ' A2 -8.4885104785E-5
                0.00000015785280164,            ' A3 1.5785280164E-7
                -0.00000000016835344864,        ' A4 -1.6835344864E-10
                0.00000000000011109794013,      ' A5 1.1109794013E-13
                -4.4515431033E-17,              ' A6 -4.4515431033E-17
                9.8975640821E-21,               ' A7 9.8975640821E-21
                -9.3791330289E-25}              ' A8 -9.3791330289E-25
            Dim t(UBound(a)) As Double
            For i As Integer = 0 To UBound(a)
                t(i) = a(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return mVResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeB_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -0.1 AndAlso mV <= 2.431 Then
            Dim C() As Double = {98.423321, ' C0 9.8423321E1
                699.715,                    ' C1 6.9971500E2
                -847.65304,                 ' C2 -8.4765304E2
                1005.2644,                  ' C3 1.0052644E3
                -833.45952,                 ' C4 -8.3345952E2
                455.08542,                  ' C5 4.5508542E2
                -155.23037,                 ' C6 -1.5523037E2
                29.88675,                   ' C7 2.9886750E1
                -2.474286}                  ' C8 -2.4742860
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 2.431 AndAlso mV <= 13.821 Then
            Dim C() As Double = {213.15071, ' C0 2.1315071E2
                285.10504,                  ' C1 2.8510504E2
                 -52.742887,                ' C2 -5.2742887E1
                9.9160804,                  ' C3 9.9160804
                -1.2965303,                 ' C4 -1.2965303
                0.1119587,                  ' C5 1.1195870E-1
                -0.0060625199,              ' C6 -6.0625199E-3
                0.00018661696,              ' C7 1.8661696E-4
                -0.0000024878585}           ' C8 -2.4878585E-6
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип J - ТЖК [Железо/медь — никель (железо/константан)] ===
    Private Function CalculateTypeJ_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -210.1 AndAlso temp <= 760 Then
            Dim a() As Double = {0,           ' A0 0
                0.050381187815,               ' A1 5.0381187815E-2
                0.00003047583693,             ' A2 3.0475836930E-5
                -0.00000008568106572,         ' A3 -8.5681065720E-8
                0.00000000013228195295,       ' A4 1.3228195295E-10
                -0.00000000000017052958337,   ' A5 -1.7052958337E-13
                0.00000000000000020948090697, ' A6 2.0948090697E-16
                -1.2538395336E-19,            ' A7 -1.2538395336E-19
                1.5631725697E-23}             ' A8 1.5631725697E-23
            Dim t(UBound(a)) As Double
            For i As Integer = 0 To UBound(a)
                t(i) = a(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return Math.Round(mVResult, 3)
        ElseIf temp >= 760 AndAlso temp <= 1200.1 Then
            Dim a() As Double = {296.45625681, ' A0 2.9645625681E2
                -1.4976127786,                 ' A1 -1.4976127786
                0.0031787103924,               ' A2 3.1787103924E-3
                -0.0000031847686701,           ' A3 -3.1847686701E-6
                0.0000000015720819004,         ' A4 1.5720819004E-9
                -0.00000000000030691369056}    ' A5 -3.0691369056E-13
            Dim t(UBound(a)) As Double
            For i As Integer = 0 To UBound(a)
                t(i) = a(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeJ_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -8.096 AndAlso mV <= 0 Then
            Dim C() As Double = {0, ' C0 0
                19.528268,          ' C1 1.9528268E1
                -1.2286185,         ' C2 -1.2286185
                -1.0752178,         ' C3 -1.0752178
                -0.59086933,        ' C4 -5.9086933E-1
                -0.17256713,        ' C5 -1.7256713E-1
                -0.028131513,       ' C6 -2.8131513E-2
                -0.002396337,       ' C7 -2.3963370E-3
                -0.000083823321}    ' C8 -8.3823321E-5
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 0 AndAlso mV <= 42.919 Then
            Dim C() As Double = {0, ' C0 0
                19.78425,           ' C1 1.978425E1
                -0.2001204,         ' C2 -2.001204E-1
                0.01036969,         ' C3 1.036969E-2
                -0.0002549687,      ' C4 -2.549687E-4
                0.000003585153,     ' C5 3.585153E-6
                -0.00000005344285,  ' C6 -5.344285E-8
                0.000000000509989}  ' C7 5.099890E-10
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 42.919 AndAlso mV <= 69.554 Then
            Dim C() As Double = {-3113.58187, ' C0 -3.11358187E3
                300.543684,                   ' C1 3.00543684E2
                -9.9477323,                   ' C2 -9.94773230
                0.17027663,                   ' C3 1.70276630E-1
                -0.00143033468,               ' C4 -1.43033468E-3
                0.00000473886084}             ' C5 4.73886084E-6
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип T - ТМК [Медь/медь — никель (медь/константан)] ===
    Private Function CalculateTypeT_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -270.1 AndAlso temp <= 0 Then
            Dim a() As Double = {0,          ' A0 0
                0.038748106364,              ' A1 3.8748106364E-2
                0.000044194434347,           ' A2 4.4194434347E-5
                0.00000011844323105,         ' A3 1.1844323105E-7
                0.000000020032973554,        ' A4 2.0032973554E-8
                0.00000000090138019559,      ' A5 9.0138019559E-10
                0.000000000022651156593,     ' A6 2.2651156593E-11
                0.00000000000036071154205,   ' A7 3.6071154205E-13
                0.0000000000000038493939883, ' A8 3.8493939883E-15
                2.8213521925E-17,            ' A9 2.8213521925E-17
                1.4251594779E-19,            ' A10 1.4251594779E-19
                4.8768662286E-22,            ' A11 4.8768662286E-22
                1.079553927E-24,             ' A12 1.0795539270E-24
                1.3945027062E-27,            ' A13 1.3945027062E-27
                7.9795153927E-31}            ' A14 7.9795153927E-31
            Dim t(UBound(a)) As Double
            For i As Integer = 0 To UBound(a)
                t(i) = a(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return Math.Round(mVResult, 3)
        ElseIf temp >= 0 AndAlso temp <= 400.1 Then
            Dim a() As Double = {0,          ' A0 0
                0.038748106364,              ' A1 3.8748106364E-2
                0.00003329222788,            ' A2 3.3292227880E-5
                0.00000020618243404,         ' A3 2.0618243404E-7
                -0.0000000021882256846,      ' A4 -2.1882256846E-9
                0.000000000010996880928,     ' A5 1.0996880928E-11
                -0.000000000000030815758772, ' A6 -3.0815758772E-14
                4.547913529E-17,             ' A7 4.5479135290E-17
                -2.7512901673E-20}           ' A8 -2.7512901673E-20
            Dim t(UBound(a)) As Double
            For i As Integer = 0 To UBound(a)
                t(i) = a(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeT_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -6.259 AndAlso mV <= 0 Then
            Dim C() As Double = {0, ' C0 0
                25.949192,          ' C1 2.5949192E1
                -0.21316967,        ' C2 -2.1316967E-1
                0.79018692,         ' C3 7.9018692E-1
                0.42527777,         ' C4 4.2527777E-1
                0.13304473,         ' C5 1.3304473E-1
                0.020241446,        ' C6 2.0241446E-2
                0.0012668171}       ' C7 1.2668171E-3
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 0 AndAlso mV <= 20.873 Then
            Dim C() As Double = {0, ' C0 0
                25.928,             ' C1 2.592800E1
                -0.7602961,         ' C2 -7.602961E-1
                0.04637791,         ' C3 4.637791E-2
                -0.002165394,       ' C4 -2.165394E-3
                0.00006048144,      ' C5 6.048144E-5
                -0.0000007293422}   ' C6 -7.293422E-7
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип E - ТХКн [Никель — хром/медь — никель (хромель/константан)] ===
    Private Function CalculateTypeE_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -270.1 AndAlso temp <= 0 Then
            Dim a() As Double = {0,            ' A0 0
                0.058665508708,                ' A1 5.8665508708E-2
                0.000045410977124,             ' A2 4.5410977124E-5
                -0.00000077998048686,          ' A3 -7.7998048686E-7
                -0.000000025800160843,         ' A4 -2.5800160843E-8
                -0.00000000059452583057,       ' A5 -5.9452583057E-10
                -0.0000000000093214058667,     ' A6 -9.3214058667E-12
                -0.00000000000010287605534,    ' A7 -1.0287605534E-13
                -0.00000000000000080370123621, ' A8 -8.0370123621E-16
                -4.3979497391E-18,             ' A9 -4.3979497391E-18
                -1.6414776355E-20,             ' A10 -1.6414776355E-20
                -3.9673619516E-23,             ' A11 -3.9673619516E-23
                -5.5827328721E-26,             ' A12 -5.5827328721E-26
                -3.4657842013E-29}             ' A13 -3.4657842013E-29
            Dim t(UBound(a)) As Double
            For i As Integer = 0 To UBound(a)
                t(i) = a(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return Math.Round(mVResult, 3)
        ElseIf temp >= 0 AndAlso temp <= 1000.1 Then
            Dim a() As Double = {0,            ' A0 0
                0.05866550871,                 ' A1 5.8665508710E-2
                0.000045032275582,             ' A2 4.5032275582E-5
                0.000000028908407212,          ' A3 2.8908407212E-8
                -0.00000000033056896652,       ' A4 -3.3056896652E-10
                0.0000000000006502440327,      ' A5 6.5024403270E-13
                -0.00000000000000019197495504, ' A6 -1.9197495504E-16
                -1.2536600497E-18,             ' A7 -1.2536600497E-18
                2.1489217569E-21,              ' A8 2.1489217569E-21
                -1.4388041782E-24,             ' A9 -1.4388041782E-24
                3.5960899481E-28}              ' A10 3.5960899481E-28
            Dim t(UBound(a)) As Double
            For i As Integer = 0 To UBound(a)
                t(i) = a(i) * Math.Pow(temp, i)
                mVResult += t(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeE_MVToTemp(mv As Double) As Double
        Dim tempResult As Double
        If mv >= -9.836 AndAlso mv <= 0 Then
            Dim C() As Double = {0, ' C0 0
                16.977288,          ' C1 1.6977288E1
                -0.4351497,         ' C2 -4.3514970E-1
                -0.15859697,        ' C3 -1.5859697E-1
                -0.092502871,       ' C4 -9.2502871E-2
                -0.026084314,       ' C5 -2.6084314E-2
                -0.0041360199,      ' C6 -4.1360199E-3
                -0.0003403403,      ' C7 -3.4034030E-4
                -0.00001156489}     ' C8 -1.1564890E-5
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mv, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mv >= 0 AndAlso mv <= 76.374 Then
            Dim C() As Double = {0,       ' C0 0
                17.057035,                ' C1 1.7057035E1
                -0.23301759,              ' C2 -2.3301759E-1
                0.0065435585,             ' C3 6.5435585E-3
                -0.000073562749,          ' C4 -7.3562749E-5
                -0.0000017896001,         ' C5 -1.7896001E-6
                0.000000084036165,        ' C6 8.4036165E-8
                -0.0000000013735879,      ' C7 -1.3735879E-9
                0.000000000010629823,     ' C8 1.0629823E-11
                -0.000000000000032447087} ' C9 -3.2447087E-14
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mv, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип K - ТХА [Никель — хром/никель — алюминий (хромель/алюмель)] ===
    Private Function CalculateTypeK_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -270.1 AndAlso temp <= 0 Then
            Dim A() As Double = {0,           ' A0 0
                0.039450128025,               ' A1 3.9450128025E-2
                0.000023622373598,            ' A2 2.3622373598E-5
                -0.00000032858906784,         ' A3 -3.2858906784E-7
                -0.0000000049904828777,       ' A4 -4.9904828777E-9
                -0.000000000067509059173,     ' A5 -6.7509059173E-11
                -0.00000000000057410327428,   ' A6 -5.7410327428E-13
                -0.0000000000000031088872894, ' A7 -3.1088872894E-15
                -1.0451609365E-17,            ' A8 -1.0451609365E-17
                -1.9889266878E-20,            ' A9 -1.9889266878E-20
                -1.6322697486E-23}            ' A10 -1.6322697486E-23
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        ElseIf temp >= 0 AndAlso temp <= 1373.1 Then
            Dim A() As Double = {-0.017600413686, ' A0 -1.7600413686E-2
                0.038921204975,                   ' A1 3.8921204975E-2
                0.000018558770032,                ' A2 1.8558770032E-5
                -0.000000099457592874,            ' A3 -9.9457592874E-8
                0.00000000031840945719,           ' A4 3.1840945719E-10
                -0.00000000000056072844889,       ' A5 -5.6072844889E-13
                0.00000000000000056075059059,     ' A6 5.6075059059E-16
                -3.2020720003E-19,                ' A7 -3.2020720003E-19
                9.7151147152E-23,                 ' A8 9.7151147152E-23
                -1.2104721275E-26}                ' A9 -1.2104721275E-26
            Dim C() As Double = {0.1185976, ' C0 1.185976E-1
                -0.0001183432}              ' C1 -1.183432E-4
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i) ' + C(0) * Math.Exp(C(1) * (temp - 126.9686) ^ 2)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult + C(0) * Math.Exp(C(1) * (temp - 126.9686) ^ 2), 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeK_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -6.459 AndAlso mV <= 0 Then
            Dim C() As Double = {0, ' C0 0
                25.173462,          ' C1 2.5173462E1
                -1.1662878,         ' C2 -1.1662878
                -1.0833638,         ' C3 -1.0833638
                -0.8977354,         ' C4 -8.9773540E-1
                -0.37342377,        ' C5 -3.7342377E-1
                -0.086632643,       ' C6 -8.6632643E-2
                -0.010450598,       ' C7 -1.0450598E-2
                -0.00051920577}     ' C8 -5.1920577E-4
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 0 AndAlso mV <= 20.644 Then
            Dim C() As Double = {0, ' C0 0
                25.08355,           ' C1 2.508355E1
                0.07860106,         ' C2 7.860106E-2
                -0.2503131,         ' C3 -2.503131E-1
                0.0831527,          ' C4 8.315270E-2
                -0.01228034,        ' C5 -1.228034E-2
                0.0009804036,       ' C6 9.804036E-4
                -0.0000441303,      ' C7 -4.413030E-5
                0.000001057734,     ' C8 1.057734E-6
                -0.00000001052755}  ' C9 -1.052755E-8
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 20.644 AndAlso mV <= 54.887 Then
            Dim C() As Double = {-131.8058, ' C0 -1.318058E2
                48.30222,                   ' C1 4.830222E1
                -1.646031,                  ' C2 -1.646031
                0.05464731,                 ' C3 5.464731E-2
                -0.0009650715,              ' C4 -9.650715E-4
                0.000008802193,             ' C5 8.802193E-6
                -0.0000000311081}           ' C6 -3.110810E-8
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип N - ТНН [Никель — хром — кремний/никель — кремний (нихросил/нисил)]
    Private Function CalculateTypeN_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -270.1 AndAlso temp <= 0 Then
            Dim A() As Double = {0,          ' A0 0
                0.026159105962,              ' A1 2.6159105962E-2
                0.000010957484228,           ' A2 1.0957484228E-5
                -0.000000093841111554,       ' A3 -9.3841111554E-8
                -0.000000000046412039759,    ' A4 -4.6412039759E-11
                -0.0000000000026303357716,   ' A5 -2.6303357716E-12
                -0.000000000000022653438003, ' A6 -2.2653438003E-14
                -7.6089300791E-17,           ' A7 -7.6089300791E-17
                -9.3419667835E-20}           ' A8 -9.3419667835E-20
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        ElseIf temp >= 0 AndAlso temp <= 1300.1 Then
            Dim A() As Double = {0,           ' A0 0
                0.025929394601,               ' A1 2.5929394601E-2
                0.00001571014188,             ' A2 1.5710141880E-5
                0.000000043825627237,         ' A3 4.3825627237E-8
                -0.00000000025261169794,      ' A4 -2.5261169794E-10
                0.00000000000064311819339,    ' A5 6.4311819339E-13
                -0.0000000000000010063471519, ' A6 -1.0063471519E-15
                9.9745338992E-19,             ' A7 9.9745338992E-19
                -6.0863245607E-22,            ' A8 -6.0863245607E-22
                2.0849229339E-25,             ' A9 2.0849229339E-25
                -3.0682196151E-29}            ' A10 -3.0682196151E-29
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeN_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -4.346 AndAlso mV <= 0 Then
            Dim C() As Double = {0, ' C0 0
                38.436847,          ' C1 3.8436847E1
                1.1010485,          ' C2 1.1010485
                5.2229312,          ' C3 5.2229312
                7.2060525,          ' C4 7.2060525
                5.8488586,          ' C5 5.8488586
                2.7754916,          ' C6 2.7754916
                0.77075166,         ' C7 7.7075166E-1
                0.11582665,         ' C8 1.1582665E-1
                0.0073138868}       ' C9 7.3138868E-3
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 0 AndAlso mV <= 20.613 Then
            Dim C() As Double = {0, ' C0 0
                38.6896,            ' C1 3.86896E1
                -1.08267,           ' C2 -1.08267
                0.0470205,          ' C3 4.70205E-2
                -0.00000212169,     ' C4 -2.12169E-6
                -0.000117272,       ' C5 -1.17272E-4
                0.0000053928,       ' C6 5.39280E-6
                -0.0000000798156}   ' C7 -7.98156E-8
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 20.613 AndAlso mV <= 47.514 Then
            Dim C() As Double = {19.72485, ' C0 1.972485E1
                33.00943,                  ' C1 3.300943E1
                -0.39151589999999997,      ' C2 -3.915159E-1
                0.009855391,               ' C3 9.855391E-3
                -0.0001274371,             ' C4 -1.274371E-4
                0.0000007767022}           ' C5 7.767022E-7
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип A-1 - ТВР (Вольфрам — рений/вольфрам — рений)
    Private Function CalculateTypeA1_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -0.9 AndAlso temp <= 2500.1 Then
            Dim A() As Double = {0.00071564735, ' A0 7.1564735E-4
                0.011951905,                    ' A1 1.1951905E-2
                0.000016672625,                 ' A2 1.6672625E-5
                -0.000000028287807,             ' A3 -2.8287807E-8
                0.000000000028397839,           ' A4 2.8397839E-11
                -0.000000000000018505007,       ' A5 -1.8505007E-14
                7.3632123E-18,                  ' A6 7.3632123E-18
                -1.6148878E-21,                 ' A7 -1.6148878E-21
                1.4901679E-25}                  ' A8 1.4901679E-25
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeA1_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -0.9 AndAlso mV <= 33.641 Then
            Dim C() As Double = {0.9643027, ' C0 0.9643027
                79.495086,                  ' C1 7.9495086E1
                -4.999031,                  ' C2 -4.9990310
                0.6341776,                  ' C3 0.6341776
                -0.047440967,               ' C4 -4.7440967E-2
                0.0021811337,               ' C5 2.1811337E-3
                -0.000058324228,            ' C6 -5.8324228E-5
                0.00000082433725,           ' C7 8.2433725E-7
                -0.000000004592848}         ' C8 -4.5928480E-9
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип A-2 - ТВР (Вольфрам — рений/вольфрам — рений)
    Private Function CalculateTypeA2_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -0.9 AndAlso temp <= 1800.1 Then
            Dim A() As Double = {-0.00010850558, ' A0 -1.0850558E-4
                0.011642292,                     ' A1 1.1642292E-2
                0.000021280289,                  ' A2 2.1280289E-5
                -0.000000044258402,              ' A3 -4.4258402E-8
                0.000000000055652058,            ' A4 5.5652058E-11
                -0.00000000000004380131,         ' A5 -4.3801310E-14
                2.022839E-17,                    ' A6 2.0228390E-17
                -4.9354041E-21,                  ' A7 -4.9354041E-21
                4.8119846E-25}                   ' A8 4.8119846E-25
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeA2_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -0.9 AndAlso mV <= 27.233 Then
            Dim C() As Double = {1.1196428, ' C0 1.1196428
                80.569397,                  ' C1 8.0569397E1
                -6.2279122,                 ' C2 -6.2279122
                0.9337015,                  ' C3 0.9337015
                -0.082608051,               ' C4 -8.2608051E-2
                0.0044110979,               ' C5 4.4110979E-3
                -0.00013610551,             ' C6 -1.3610551E-4
                0.0000022183851,            ' C7 2.2183851E-6
                -0.000000014527698}         ' C8 -1.4527698E-8
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип A-3 - ТВР (Вольфрам — рений/вольфрам — рений)
    Private Function CalculateTypeA3_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -0.9 AndAlso temp <= 1800.1 Then
            Dim A() As Double = {-0.00010649133, ' A0 -1.0649133E-4
                0.011686475,                     ' A1 1.1686475E-2
                0.000018022157,                  ' A2 1.8022157E-5
                -0.000000033436998,              ' A3 -3.3436998E-8
                0.000000000037081688,            ' A4 3.7081688E-11
                -0.000000000000025748444,        ' A5 -2.5748444E-14
                1.0301893E-17,                   ' A6 1.0301893E-17
                -2.0735944E-21,                  ' A7 -2.0735944E-21
                1.467845E-25}                    ' A8 1.4678450E-25
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeA3_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -0.9 AndAlso mV <= 26.774 Then
            Dim C() As Double = {0.8769216, ' C0 0.8769216
                81.483231,                  ' C1 8.1483231E1
                -5.9344173,                 ' C2 -5.9344173
                0.869934,                   ' C3 0.8699340
                -0.076797687,               ' C4 -7.6797687E-2
                0.0041814387,               ' C5 4.1814387E-3
                -0.0001343967,              ' C6 -1.3439670E-4
                0.000002342409,             ' C7 2.342409E-6
                -0.000000016988727}         ' C8 -1.6988727E-8
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип L - ТХК (Хромель/копель)
    Private Function CalculateTypeL_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -200.1 AndAlso temp <= 0 Then
            Dim A() As Double = {-0.000058952244, ' A0 -5.8952244E-5
                0.063391502,                      ' A1 6.3391502E-2
                0.000067592964,                   ' A2 6.7592964E-5
                0.00000020672566,                 ' A3 2.0672566E-7
                0.0000000055720884,               ' A4 5.5720884E-9
                0.00000000005713386,              ' A5 5.7133860E-11
                0.00000000000032995593,           ' A6 3.2995593E-13
                0.0000000000000009923242,         ' A7 9.9232420E-16
                1.2079584E-18}                    ' A8 1.2079584E-18
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        ElseIf temp >= 0 AndAlso temp <= 800.1 Then
            Dim A() As Double = {-0.000018656953, ' A0 -1.8656953E-5
                0.063310975,                      ' A1 6.3310975E-2
                0.000060153091,                   ' A2 6.0153091E-5
                -0.000000080073134,               ' A3 -8.0073134E-8
                0.000000000096946071,             ' A4 9.6946071E-11
                -0.000000000000036047289,         ' A5 -3.6047289E-14
                -0.00000000000000024694775,       ' A6 -2.4694775E-16
                4.2880341E-19,                    ' A7 4.2880341E-19
                -2.0725297E-22}                   ' A8 -2.0725297E-22
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeL_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -9.489 AndAlso mV <= 0 Then
            Dim C() As Double = {0.00011573067, ' C0 1.1573067E-4
                15.884573,                      ' C1 1.5884573E1
                0.040458554,                    ' C2 4.0458554E-2
                0.3170064,                      ' C3 0.3170064
                0.1666128,                      ' C4 0.1666128
                0.051946958,                    ' C5 5.1946958E-2
                0.0095288883,                   ' C6 9.5288883E-3
                0.0010301283,                   ' C7 1.0301283E-3
                0.000060654431,                 ' C8 6.0654431E-5
                0.0000015131878}                ' C9 1.5131878E-6
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        ElseIf mV >= 0 AndAlso mV <= 66.467 Then
            Dim C() As Double = {0.0072069422, ' C0 7.2069422E-3
                15.775525,                     ' C1 1.5775525E1
                -0.2261183,                    ' C2 -0.2261183
                0.0094286756,                  ' C3 9.4286756E-3
                -0.00035394655,                ' C4 -3.5394655E-4
                0.000010050886,                ' C5 1.0050886E-5
                -0.00000019323678,             ' C6 -1.9323678E-7
                0.0000000023816891,            ' C7 2.3816891E-9
                -0.000000000017130654,         ' C8 -1.7130654E-11
                0.000000000000054857331}       ' C9 5.4857331E-14
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function

    ' === Тип M - ТМК (Медь/копель)
    Private Function CalculateTypeM_TempToMV(temp As Double) As Double
        Dim mVResult As Double
        If temp >= -200.1 AndAlso temp <= 100.1 Then
            Dim A() As Double = {0.000002445556, ' A0 2.4455560E-6
                0.042638917,                     ' A1 4.2638917E-2
                0.000050348392,                  ' A2 5.0348392E-5
                -0.000000044974485}              ' A3 -4.4974485E-8
            Dim E(UBound(A)) As Double
            For i As Integer = 0 To UBound(A)
                E(i) = A(i) * Math.Pow(temp, i)
                mVResult += E(i)
            Next
            Return Math.Round(mVResult, 3)
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
    Private Function CalculateTypeM_MVToTemp(mV As Double) As Double
        Dim tempResult As Double
        If mV >= -6.155 AndAlso mV <= 4.723 Then
            Dim C() As Double = {0.00461919, ' C0 4.61919E-3
                23.46533686,                 ' C1 23.46533686
                -0.65716087,                 ' C2 -0.65716087
                0.04163421,                  ' C3 4.163421E-2
                -0.00249278,                 ' C4 -2.49278E-3
                0.00172139,                  ' C5 1.72139E-3
                -0.000186914828,             ' C6 -1.86914828E-4
                -0.0000717609993,            ' C7 -7.17609993E-5
                0.00000234484159,            ' C8 2.34484159E-6
                0.00000164636686}            ' C9 1.64636686E-6
            Dim t(UBound(C)) As Double
            For i As Integer = 0 To UBound(C)
                t(i) = C(i) * Math.Pow(mV, i)
                tempResult += t(i)
            Next
            Return tempResult
        Else
            Throw New ArgumentException("Температура вне диапазона")
        End If
    End Function
End Class