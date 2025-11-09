<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnThermocoupleHelp = New System.Windows.Forms.Button()
        Me.lblThermocoupleTypeDesc = New System.Windows.Forms.Label()
        Me.lblThermocoupleResult = New System.Windows.Forms.Label()
        Me.btnMVToTemp = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.nudMillivolts = New System.Windows.Forms.NumericUpDown()
        Me.btnTempToMV = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.nudTemperature = New System.Windows.Forms.NumericUpDown()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbThermocoupleType = New System.Windows.Forms.ComboBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnRTDHelp = New System.Windows.Forms.Button()
        Me.lblRTDTypeDesc = New System.Windows.Forms.Label()
        Me.lblRTDResult = New System.Windows.Forms.Label()
        Me.btnRToRTDTemp = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.nudResistance = New System.Windows.Forms.NumericUpDown()
        Me.btnRTDTempToR = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.nudRTDTemperature = New System.Windows.Forms.NumericUpDown()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbRTDType = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ToolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.nudMillivolts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudTemperature, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.nudResistance, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudRTDTemperature, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(2, 0)
        Me.TabControl1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(384, 409)
        Me.TabControl1.TabIndex = 0
        Me.TabControl1.TabStop = False
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.GroupBox1)
        Me.TabPage1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage1.Size = New System.Drawing.Size(376, 380)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Термопары"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.btnThermocoupleHelp)
        Me.GroupBox1.Controls.Add(Me.lblThermocoupleTypeDesc)
        Me.GroupBox1.Controls.Add(Me.lblThermocoupleResult)
        Me.GroupBox1.Controls.Add(Me.btnMVToTemp)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.nudMillivolts)
        Me.GroupBox1.Controls.Add(Me.btnTempToMV)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.nudTemperature)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cmbThermocoupleType)
        Me.GroupBox1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(6, 7)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(362, 366)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Конвертер термопар"
        '
        'btnThermocoupleHelp
        '
        Me.btnThermocoupleHelp.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnThermocoupleHelp.Location = New System.Drawing.Point(333, 35)
        Me.btnThermocoupleHelp.Margin = New System.Windows.Forms.Padding(0)
        Me.btnThermocoupleHelp.Name = "btnThermocoupleHelp"
        Me.btnThermocoupleHelp.Padding = New System.Windows.Forms.Padding(2, 0, 0, 0)
        Me.btnThermocoupleHelp.Size = New System.Drawing.Size(23, 26)
        Me.btnThermocoupleHelp.TabIndex = 2
        Me.btnThermocoupleHelp.TabStop = False
        Me.btnThermocoupleHelp.Text = "?"
        Me.ToolTip.SetToolTip(Me.btnThermocoupleHelp, "ГОСТ Р 8.585-2001")
        Me.btnThermocoupleHelp.UseVisualStyleBackColor = True
        '
        'lblThermocoupleTypeDesc
        '
        Me.lblThermocoupleTypeDesc.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblThermocoupleTypeDesc.Location = New System.Drawing.Point(6, 241)
        Me.lblThermocoupleTypeDesc.Name = "lblThermocoupleTypeDesc"
        Me.lblThermocoupleTypeDesc.Size = New System.Drawing.Size(350, 111)
        Me.lblThermocoupleTypeDesc.TabIndex = 9
        Me.lblThermocoupleTypeDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblThermocoupleResult
        '
        Me.lblThermocoupleResult.Font = New System.Drawing.Font("Trebuchet MS", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblThermocoupleResult.ForeColor = System.Drawing.Color.Green
        Me.lblThermocoupleResult.Location = New System.Drawing.Point(6, 216)
        Me.lblThermocoupleResult.Name = "lblThermocoupleResult"
        Me.lblThermocoupleResult.Size = New System.Drawing.Size(350, 25)
        Me.lblThermocoupleResult.TabIndex = 8
        Me.lblThermocoupleResult.Text = "Результат"
        Me.lblThermocoupleResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnMVToTemp
        '
        Me.btnMVToTemp.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnMVToTemp.Location = New System.Drawing.Point(272, 155)
        Me.btnMVToTemp.Margin = New System.Windows.Forms.Padding(0)
        Me.btnMVToTemp.Name = "btnMVToTemp"
        Me.btnMVToTemp.Size = New System.Drawing.Size(84, 30)
        Me.btnMVToTemp.TabIndex = 6
        Me.btnMVToTemp.TabStop = False
        Me.btnMVToTemp.Text = "→ в °C"
        Me.btnMVToTemp.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label3.Location = New System.Drawing.Point(20, 162)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(111, 18)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Милливольты, мВ:"
        '
        'nudMillivolts
        '
        Me.nudMillivolts.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.nudMillivolts.Location = New System.Drawing.Point(150, 156)
        Me.nudMillivolts.Margin = New System.Windows.Forms.Padding(0)
        Me.nudMillivolts.Name = "nudMillivolts"
        Me.nudMillivolts.Size = New System.Drawing.Size(112, 26)
        Me.nudMillivolts.TabIndex = 5
        '
        'btnTempToMV
        '
        Me.btnTempToMV.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnTempToMV.Location = New System.Drawing.Point(272, 95)
        Me.btnTempToMV.Margin = New System.Windows.Forms.Padding(0)
        Me.btnTempToMV.Name = "btnTempToMV"
        Me.btnTempToMV.Size = New System.Drawing.Size(84, 30)
        Me.btnTempToMV.TabIndex = 4
        Me.btnTempToMV.TabStop = False
        Me.btnTempToMV.Text = "→ в мВ"
        Me.btnTempToMV.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label2.Location = New System.Drawing.Point(20, 101)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(106, 18)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Температура, °C:"
        '
        'nudTemperature
        '
        Me.nudTemperature.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.nudTemperature.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.nudTemperature.Location = New System.Drawing.Point(149, 96)
        Me.nudTemperature.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.nudTemperature.Maximum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudTemperature.Name = "nudTemperature"
        Me.nudTemperature.Size = New System.Drawing.Size(112, 26)
        Me.nudTemperature.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(20, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 18)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Тип термопары:"
        '
        'cmbThermocoupleType
        '
        Me.cmbThermocoupleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbThermocoupleType.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.cmbThermocoupleType.FormattingEnabled = True
        Me.cmbThermocoupleType.Location = New System.Drawing.Point(125, 36)
        Me.cmbThermocoupleType.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmbThermocoupleType.Name = "cmbThermocoupleType"
        Me.cmbThermocoupleType.Size = New System.Drawing.Size(202, 24)
        Me.cmbThermocoupleType.TabIndex = 1
        Me.cmbThermocoupleType.TabStop = False
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.GroupBox2)
        Me.TabPage2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Margin = New System.Windows.Forms.Padding(0)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.TabPage2.Size = New System.Drawing.Size(376, 380)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Термометры сопротивления"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.btnRTDHelp)
        Me.GroupBox2.Controls.Add(Me.lblRTDTypeDesc)
        Me.GroupBox2.Controls.Add(Me.lblRTDResult)
        Me.GroupBox2.Controls.Add(Me.btnRToRTDTemp)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.nudResistance)
        Me.GroupBox2.Controls.Add(Me.btnRTDTempToR)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.nudRTDTemperature)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.cmbRTDType)
        Me.GroupBox2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(6, 7)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.GroupBox2.Size = New System.Drawing.Size(362, 366)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Конвертер термометров сопротивления"
        '
        'btnRTDHelp
        '
        Me.btnRTDHelp.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnRTDHelp.Location = New System.Drawing.Point(333, 35)
        Me.btnRTDHelp.Margin = New System.Windows.Forms.Padding(0)
        Me.btnRTDHelp.Name = "btnRTDHelp"
        Me.btnRTDHelp.Padding = New System.Windows.Forms.Padding(2, 0, 0, 0)
        Me.btnRTDHelp.Size = New System.Drawing.Size(23, 26)
        Me.btnRTDHelp.TabIndex = 2
        Me.btnRTDHelp.TabStop = False
        Me.btnRTDHelp.Text = "?"
        Me.ToolTip.SetToolTip(Me.btnRTDHelp, "ГОСТ 6651-2009")
        Me.btnRTDHelp.UseVisualStyleBackColor = True
        '
        'lblRTDTypeDesc
        '
        Me.lblRTDTypeDesc.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblRTDTypeDesc.Location = New System.Drawing.Point(6, 241)
        Me.lblRTDTypeDesc.Name = "lblRTDTypeDesc"
        Me.lblRTDTypeDesc.Size = New System.Drawing.Size(350, 111)
        Me.lblRTDTypeDesc.TabIndex = 8
        Me.lblRTDTypeDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblRTDResult
        '
        Me.lblRTDResult.Font = New System.Drawing.Font("Trebuchet MS", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblRTDResult.ForeColor = System.Drawing.Color.Green
        Me.lblRTDResult.Location = New System.Drawing.Point(6, 216)
        Me.lblRTDResult.Name = "lblRTDResult"
        Me.lblRTDResult.Size = New System.Drawing.Size(350, 25)
        Me.lblRTDResult.TabIndex = 0
        Me.lblRTDResult.Text = "Результат"
        Me.lblRTDResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnRToRTDTemp
        '
        Me.btnRToRTDTemp.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnRToRTDTemp.Location = New System.Drawing.Point(272, 155)
        Me.btnRToRTDTemp.Margin = New System.Windows.Forms.Padding(0)
        Me.btnRToRTDTemp.Name = "btnRToRTDTemp"
        Me.btnRToRTDTemp.Size = New System.Drawing.Size(84, 30)
        Me.btnRToRTDTemp.TabIndex = 6
        Me.btnRToRTDTemp.TabStop = False
        Me.btnRToRTDTemp.Text = "→ в °C"
        Me.btnRToRTDTemp.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label6.Location = New System.Drawing.Point(20, 162)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(124, 18)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Сопротивление, Ом:"
        '
        'nudResistance
        '
        Me.nudResistance.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.nudResistance.Location = New System.Drawing.Point(150, 156)
        Me.nudResistance.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.nudResistance.Name = "nudResistance"
        Me.nudResistance.Size = New System.Drawing.Size(112, 26)
        Me.nudResistance.TabIndex = 4
        '
        'btnRTDTempToR
        '
        Me.btnRTDTempToR.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnRTDTempToR.Location = New System.Drawing.Point(272, 95)
        Me.btnRTDTempToR.Margin = New System.Windows.Forms.Padding(0)
        Me.btnRTDTempToR.Name = "btnRTDTempToR"
        Me.btnRTDTempToR.Size = New System.Drawing.Size(84, 30)
        Me.btnRTDTempToR.TabIndex = 5
        Me.btnRTDTempToR.TabStop = False
        Me.btnRTDTempToR.Text = "→ в Ом"
        Me.btnRTDTempToR.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label5.Location = New System.Drawing.Point(20, 101)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(106, 18)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Температура, °C:"
        '
        'nudRTDTemperature
        '
        Me.nudRTDTemperature.Font = New System.Drawing.Font("Trebuchet MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.nudRTDTemperature.Location = New System.Drawing.Point(150, 96)
        Me.nudRTDTemperature.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.nudRTDTemperature.Name = "nudRTDTemperature"
        Me.nudRTDTemperature.Size = New System.Drawing.Size(112, 26)
        Me.nudRTDTemperature.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label4.Location = New System.Drawing.Point(20, 40)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(157, 18)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Тип термосопротивления:"
        '
        'cmbRTDType
        '
        Me.cmbRTDType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRTDType.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.cmbRTDType.FormattingEnabled = True
        Me.cmbRTDType.Location = New System.Drawing.Point(183, 36)
        Me.cmbRTDType.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmbRTDType.Name = "cmbRTDType"
        Me.cmbRTDType.Size = New System.Drawing.Size(144, 24)
        Me.cmbRTDType.TabIndex = 1
        Me.cmbRTDType.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Blue
        Me.Label7.Location = New System.Drawing.Point(168, 413)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(50, 16)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "© MilVas"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(386, 433)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.TabControl1)
        Me.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Temperature converter"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.nudMillivolts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudTemperature, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.nudResistance, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudRTDTemperature, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblThermocoupleResult As Label
    Friend WithEvents btnMVToTemp As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents nudMillivolts As NumericUpDown
    Friend WithEvents btnTempToMV As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents nudTemperature As NumericUpDown
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbThermocoupleType As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblRTDResult As Label
    Friend WithEvents btnRToRTDTemp As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents nudResistance As NumericUpDown
    Friend WithEvents btnRTDTempToR As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents nudRTDTemperature As NumericUpDown
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbRTDType As ComboBox
    Friend WithEvents lblRTDTypeDesc As Label
    Friend WithEvents lblThermocoupleTypeDesc As Label
    Friend WithEvents btnThermocoupleHelp As Button
    Friend WithEvents btnRTDHelp As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents ToolTip As ToolTip
End Class