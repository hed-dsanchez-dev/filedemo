Imports System.IO

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim filePath As String = "sample.txt"
        Using writer As New StreamWriter(filePath, True)
            writer.WriteLine("hello, this is a file test")
            writer.WriteLine("second line of the text")
        End Using
        MessageBox.Show("Data written succesfully", "error")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub
End Class
