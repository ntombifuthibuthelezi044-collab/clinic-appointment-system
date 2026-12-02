Public Class Appointment
    Public Property PatientName As String
    Public Property PatientID As String
    Public Property ContactNumber As String
    Public Property Gender As String
    Public Property AppointmentDate As Date
    Public Property Reason As String

    Public Sub New(ByVal patientName As String, ByVal patientID As String, ByVal contactNumber As String, ByVal gender As String, ByVal appointmentDate As Date, ByVal reason As String)
        Me.PatientName = patientName
        Me.PatientID = patientID
        Me.ContactNumber = contactNumber
        Me.Gender = gender
        Me.AppointmentDate = appointmentDate
        Me.Reason = reason
    End Sub
End Class