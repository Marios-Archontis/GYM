Public Class frmAddClient

    Private Sub MonthCalendar1_DateSelected(sender As Object, e As DateRangeEventArgs) Handles MonthCalendar1.DateSelected

        Me.txtDateOfBirth.Text = Me.MonthCalendar1.SelectionStart
        Me.MonthCalendar1.Hide()

    End Sub

    Private Sub frmAddClient_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        frmMain.Show()

    End Sub

    Private Sub txtDateOfBirth_GotFocus(sender As Object, e As EventArgs) Handles txtDateOfBirth.GotFocus

        Me.MonthCalendar1.Visible = True

    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged

    End Sub

    Private Sub Label19_Click(sender As Object, e As EventArgs) Handles Label19.Click

    End Sub

    Private Sub Label26_Click(sender As Object, e As EventArgs) Handles Label26.Click
        
    End Sub
End Class