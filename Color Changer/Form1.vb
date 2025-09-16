Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbColors.Items.Add("Red")
        cmbColors.Items.Add("Black")
        cmbColors.Items.Add("LightGoldenrodYellow")
    End Sub

    Private Sub cmbColors_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbColors.SelectedIndexChanged
        Select Case cmbColors.SelectedItem.ToString()

            Case "Red"
                Me.BackColor = Color.Red
            Case "Black"
                Me.BackColor = Color.Black
            Case "LightGoldenrodYellow"
                Me.BackColor = Color.LightGoldenrodYellow
        End Select
    End Sub
End Class
