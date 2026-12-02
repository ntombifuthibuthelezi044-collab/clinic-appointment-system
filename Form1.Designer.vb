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
        Me.lblPatientName = New System.Windows.Forms.Label()
        Me.lblAppontmentDate = New System.Windows.Forms.Label()
        Me.lblReasonForVisit = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.BookButtorn = New System.Windows.Forms.Button()
        Me.AppointmentDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lstAppointment = New System.Windows.Forms.ListBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnSaveFile = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnLoadRecord = New System.Windows.Forms.Button()
        Me.lblPatientID = New System.Windows.Forms.Label()
        Me.lblContactNumber = New System.Windows.Forms.Label()
        Me.txtPatientID = New System.Windows.Forms.TextBox()
        Me.txtContactNumber = New System.Windows.Forms.TextBox()
        Me.cmbReason = New System.Windows.Forms.ComboBox()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.cmbGender = New System.Windows.Forms.ComboBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblPatientName
        '
        Me.lblPatientName.AutoSize = True
        Me.lblPatientName.Location = New System.Drawing.Point(20, 184)
        Me.lblPatientName.Name = "lblPatientName"
        Me.lblPatientName.Size = New System.Drawing.Size(71, 13)
        Me.lblPatientName.TabIndex = 0
        Me.lblPatientName.Text = "Patient Name"
        '
        'lblAppontmentDate
        '
        Me.lblAppontmentDate.AutoSize = True
        Me.lblAppontmentDate.Location = New System.Drawing.Point(20, 346)
        Me.lblAppontmentDate.Name = "lblAppontmentDate"
        Me.lblAppontmentDate.Size = New System.Drawing.Size(92, 13)
        Me.lblAppontmentDate.TabIndex = 1
        Me.lblAppontmentDate.Text = "Appointment Date"
        '
        'lblReasonForVisit
        '
        Me.lblReasonForVisit.AutoSize = True
        Me.lblReasonForVisit.Location = New System.Drawing.Point(20, 388)
        Me.lblReasonForVisit.Name = "lblReasonForVisit"
        Me.lblReasonForVisit.Size = New System.Drawing.Size(84, 13)
        Me.lblReasonForVisit.TabIndex = 2
        Me.lblReasonForVisit.Text = "Reason For Visit"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(147, 177)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(100, 20)
        Me.txtName.TabIndex = 3
        '
        'BookButtorn
        '
        Me.BookButtorn.BackColor = System.Drawing.SystemColors.HighlightText
        Me.BookButtorn.Location = New System.Drawing.Point(12, 421)
        Me.BookButtorn.Name = "BookButtorn"
        Me.BookButtorn.Size = New System.Drawing.Size(92, 35)
        Me.BookButtorn.TabIndex = 6
        Me.BookButtorn.Text = "Book Appointment"
        Me.BookButtorn.UseVisualStyleBackColor = False
        '
        'AppointmentDateTimePicker
        '
        Me.AppointmentDateTimePicker.Location = New System.Drawing.Point(144, 339)
        Me.AppointmentDateTimePicker.Name = "AppointmentDateTimePicker"
        Me.AppointmentDateTimePicker.Size = New System.Drawing.Size(191, 20)
        Me.AppointmentDateTimePicker.TabIndex = 12
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(319, 41)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(39, 13)
        Me.lblStatus.TabIndex = 13
        Me.lblStatus.Text = "Label1"
        '
        'lstAppointment
        '
        Me.lstAppointment.FormattingEnabled = True
        Me.lstAppointment.Location = New System.Drawing.Point(332, 77)
        Me.lstAppointment.Name = "lstAppointment"
        Me.lstAppointment.Size = New System.Drawing.Size(612, 225)
        Me.lstAppointment.TabIndex = 14
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.lblTitle.Location = New System.Drawing.Point(42, 9)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(223, 20)
        Me.lblTitle.TabIndex = 15
        Me.lblTitle.Text = "Clinic Appointment System"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Assignment_Project_2.My.Resources.Resources.WhatsApp_Image_2025_09_01_at_18_07_16_8a33cde1
        Me.PictureBox1.Location = New System.Drawing.Point(15, 32)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(277, 128)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 16
        Me.PictureBox1.TabStop = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.SystemColors.HighlightText
        Me.btnExit.Location = New System.Drawing.Point(59, 463)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(206, 34)
        Me.btnExit.TabIndex = 17
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnSaveFile
        '
        Me.btnSaveFile.BackColor = System.Drawing.SystemColors.HighlightText
        Me.btnSaveFile.Location = New System.Drawing.Point(134, 421)
        Me.btnSaveFile.Name = "btnSaveFile"
        Me.btnSaveFile.Size = New System.Drawing.Size(75, 35)
        Me.btnSaveFile.TabIndex = 18
        Me.btnSaveFile.Text = "Save File "
        Me.btnSaveFile.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.SystemColors.HighlightText
        Me.btnClear.Location = New System.Drawing.Point(237, 421)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 35)
        Me.btnClear.TabIndex = 19
        Me.btnClear.Text = "clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnLoadRecord
        '
        Me.btnLoadRecord.BackColor = System.Drawing.SystemColors.HighlightText
        Me.btnLoadRecord.Location = New System.Drawing.Point(565, 339)
        Me.btnLoadRecord.Name = "btnLoadRecord"
        Me.btnLoadRecord.Size = New System.Drawing.Size(156, 45)
        Me.btnLoadRecord.TabIndex = 20
        Me.btnLoadRecord.Text = "Load Record"
        Me.btnLoadRecord.UseVisualStyleBackColor = False
        '
        'lblPatientID
        '
        Me.lblPatientID.AutoSize = True
        Me.lblPatientID.Location = New System.Drawing.Point(20, 224)
        Me.lblPatientID.Name = "lblPatientID"
        Me.lblPatientID.Size = New System.Drawing.Size(52, 13)
        Me.lblPatientID.TabIndex = 21
        Me.lblPatientID.Text = "Patient Id"
        '
        'lblContactNumber
        '
        Me.lblContactNumber.AutoSize = True
        Me.lblContactNumber.Location = New System.Drawing.Point(20, 262)
        Me.lblContactNumber.Name = "lblContactNumber"
        Me.lblContactNumber.Size = New System.Drawing.Size(84, 13)
        Me.lblContactNumber.TabIndex = 22
        Me.lblContactNumber.Text = "Contact Number"
        '
        'txtPatientID
        '
        Me.txtPatientID.Location = New System.Drawing.Point(144, 217)
        Me.txtPatientID.Name = "txtPatientID"
        Me.txtPatientID.Size = New System.Drawing.Size(100, 20)
        Me.txtPatientID.TabIndex = 23
        '
        'txtContactNumber
        '
        Me.txtContactNumber.Location = New System.Drawing.Point(147, 255)
        Me.txtContactNumber.Name = "txtContactNumber"
        Me.txtContactNumber.Size = New System.Drawing.Size(100, 20)
        Me.txtContactNumber.TabIndex = 24
        '
        'cmbReason
        '
        Me.cmbReason.FormattingEnabled = True
        Me.cmbReason.Items.AddRange(New Object() {"Treatment collection", "Sickness", "Family Planning", "Checkup", "New Patient", "Vaccination"})
        Me.cmbReason.Location = New System.Drawing.Point(144, 380)
        Me.cmbReason.Name = "cmbReason"
        Me.cmbReason.Size = New System.Drawing.Size(121, 21)
        Me.cmbReason.TabIndex = 25
        '
        'lblGender
        '
        Me.lblGender.AutoSize = True
        Me.lblGender.Location = New System.Drawing.Point(20, 310)
        Me.lblGender.Name = "lblGender"
        Me.lblGender.Size = New System.Drawing.Size(42, 13)
        Me.lblGender.TabIndex = 26
        Me.lblGender.Text = "Gender"
        '
        'cmbGender
        '
        Me.cmbGender.FormattingEnabled = True
        Me.cmbGender.Items.AddRange(New Object() {"Female", "Male"})
        Me.cmbGender.Location = New System.Drawing.Point(144, 302)
        Me.cmbGender.Name = "cmbGender"
        Me.cmbGender.Size = New System.Drawing.Size(121, 21)
        Me.cmbGender.TabIndex = 27
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Info
        Me.ClientSize = New System.Drawing.Size(990, 498)
        Me.Controls.Add(Me.cmbGender)
        Me.Controls.Add(Me.lblGender)
        Me.Controls.Add(Me.cmbReason)
        Me.Controls.Add(Me.txtContactNumber)
        Me.Controls.Add(Me.txtPatientID)
        Me.Controls.Add(Me.lblContactNumber)
        Me.Controls.Add(Me.lblPatientID)
        Me.Controls.Add(Me.btnLoadRecord)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnSaveFile)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lstAppointment)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.AppointmentDateTimePicker)
        Me.Controls.Add(Me.BookButtorn)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblReasonForVisit)
        Me.Controls.Add(Me.lblAppontmentDate)
        Me.Controls.Add(Me.lblPatientName)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblPatientName As Label
    Friend WithEvents lblAppontmentDate As Label
    Friend WithEvents lblReasonForVisit As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents BookButtorn As Button
    Friend WithEvents AppointmentDateTimePicker As DateTimePicker
    Friend WithEvents lblStatus As Label
    Friend WithEvents lstAppointment As ListBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnSaveFile As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnLoadRecord As Button
    Friend WithEvents lblPatientID As Label
    Friend WithEvents lblContactNumber As Label
    Friend WithEvents txtPatientID As TextBox
    Friend WithEvents txtContactNumber As TextBox
    Friend WithEvents cmbReason As ComboBox
    Friend WithEvents lblGender As Label
    Friend WithEvents cmbGender As ComboBox
End Class
