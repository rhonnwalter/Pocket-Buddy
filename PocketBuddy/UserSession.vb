Public NotInheritable Class UserSession
    Private Sub New()
    End Sub

    Public Shared Property UserID As String
    Public Shared Property FullName As String
    Public Shared Property Role As String

    Public Shared ReadOnly Property IsLoggedIn As Boolean
        Get
            Return Not String.IsNullOrEmpty(UserID)
        End Get
    End Property

    Public Shared Sub Clear()
        UserID = Nothing
        FullName = Nothing
        Role = Nothing
    End Sub
End Class