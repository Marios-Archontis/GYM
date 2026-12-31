Public Class frmPelatologio
    Dim originalList As New List(Of String) 'TODO Testing (delete after full code implementation)
    Private Sub frmPelatologio_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'TODO Testing (delete after full code implementation)

        'Populate the Listbox
        Dim i As Integer = 1
        For i = 1 To 10
            Me.lstSearchResults.Items.Add("text " & i.ToString)
            Me.lstSearchResults.Items.Add("not text " & i.ToString)
        Next

        'Keep the Listbox items in an array for searching
        originalList = lstSearchResults.Items.Cast(Of String)().ToList()

        ' End testing

    End Sub

    Private Sub txtSearchString_TextChanged(sender As Object, e As EventArgs) Handles txtSearchString.TextChanged

        'TODO Testing (delete after full code implementation)

        'Variable to hold the text the user types
        Dim searchText As String = txtSearchString.Text.Trim()

        'Prepare the Listbox
        lstSearchResults.BeginUpdate()
        lstSearchResults.Items.Clear()

        'Search the List copy for matching text and populate the Listbox
        For Each item As String In originalList

            If item.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 Then
                lstSearchResults.Items.Add(item)
            End If

        Next

        'Finalize the populating
        lstSearchResults.EndUpdate()

        '   End testing

    End Sub

    Private Sub lstSearchResults_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstSearchResults.SelectedIndexChanged

        'TODO Testing (delete after full code implementation)

        MsgBox(lstSearchResults.Text)

        '   End testing

    End Sub

    Private Sub frmPelatologio_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

        frmMain.Show()

    End Sub
End Class
