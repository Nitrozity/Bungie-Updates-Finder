Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        MessageBox.Show("ESC: Open/Close Full Screen" + Environment.NewLine + "Enter: Next" + Environment.NewLine + "Backspace: Go back" + Environment.NewLine + "Arrow Keys are also used")

        PictureBox1.ImageLocation = "sss1.png"
        SourceImageLocation()
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
    End Sub
    Private Sub SourceImageLocation()
        Source.Text = PictureBox1.ImageLocation
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown


        If e.KeyCode = Keys.Escape And
            Me.WindowState = FormWindowState.Maximized Then
            Me.WindowState = FormWindowState.Normal
        ElseIf e.KeyCode = Keys.Escape And
            Me.WindowState = FormWindowState.Normal Then
            Me.WindowState = FormWindowState.Maximized
        End If


        'KEY ENTER
        If e.KeyCode = Keys.Enter And
                PictureBox1.ImageLocation = ("mm.png") Then
            PictureBox1.ImageLocation = "matchmaking.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Enter And
                PictureBox1.ImageLocation = ("ss-upload.png") Then
            PictureBox1.ImageLocation = "share-game.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Enter And
                PictureBox1.ImageLocation = ("ss-upload-2.png") Then
            PictureBox1.ImageLocation = "share-mvar.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Enter And
                PictureBox1.ImageLocation = ("ss-upload-3.png") Then
            PictureBox1.ImageLocation = "share-film.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Enter And
                PictureBox1.ImageLocation = ("ss-upload-4.png") Then
            PictureBox1.ImageLocation = "share-filmc.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Enter And
                PictureBox1.ImageLocation = ("ss-upload-5.png") Then
            PictureBox1.ImageLocation = "share-screenshot.png"
            SourceImageLocation()
        End If

        If e.KeyCode = Keys.Enter And
                Source.Text.Contains("sss") Then
            PictureBox1.ImageLocation = "ss-upload.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Enter And
                PictureBox1.ImageLocation = ("main.png") Then
            PictureBox1.ImageLocation = "sss1.png"
            SourceImageLocation()
        End If

        'KEY BACKSPACE

        If e.KeyCode = Keys.Back And
                PictureBox1.ImageLocation = ("matchmaking.png") Then
            PictureBox1.ImageLocation = "mm.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
                PictureBox1.ImageLocation = ("main.png") Then
            PictureBox1.ImageLocation = "mm.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
            PictureBox1.ImageLocation = ("sss1.png") Then
            PictureBox1.ImageLocation = ("main.png")
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
        Source.Text.Contains("matchmaking") Then
            PictureBox1.ImageLocation = "sss1.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
        Source.Text.Contains("ss-upload") Then
            PictureBox1.ImageLocation = "sss1.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
        Source.Text = "share-game.png" Then
            PictureBox1.ImageLocation = "ss-upload.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
        Source.Text = "share-mvar.png" Then
            PictureBox1.ImageLocation = "ss-upload-2.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
        Source.Text = "share-film.png" Then
            PictureBox1.ImageLocation = "ss-upload-3.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
        Source.Text = "share-filmc.png" Then
            PictureBox1.ImageLocation = "ss-upload-4.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Back And
        Source.Text = "share-screenshot.png" Then
            PictureBox1.ImageLocation = "ss-upload-5.png"
            SourceImageLocation()
        End If

        'KEY DOWN
        If e.KeyCode = Keys.Down And
        Source.Text = "matchmaking-1.png" Then
            PictureBox1.ImageLocation = "matchmaking.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
        Source.Text = "main-transfers.png" Then
            PictureBox1.ImageLocation = "main-market.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
        Source.Text = "main-ss.png" Then
            PictureBox1.ImageLocation = "main-transfers.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
        Source.Text = "main.png" Then
            PictureBox1.ImageLocation = "main-ss.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
        Source.Text = "main-fav.png" Then
            PictureBox1.ImageLocation = "main.png"
            SourceImageLocation()
        End If

        If e.KeyCode = Keys.Down And
                Source.Text = "sss6.png" Then
            PictureBox1.ImageLocation = "sss9.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "sss5.png" Then
            PictureBox1.ImageLocation = "sss8.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "sss4.png" Then
            PictureBox1.ImageLocation = "sss7.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "sss3.png" Then
            PictureBox1.ImageLocation = "sss6.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "sss2.png" Then
            PictureBox1.ImageLocation = "sss5.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "sss1.png" Then
            PictureBox1.ImageLocation = "sss4.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "ss-upload-4.png" Then
            PictureBox1.ImageLocation = "ss-upload-5.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "ss-upload-3.png" Then
            PictureBox1.ImageLocation = "ss-upload-4.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "ss-upload-2.png" Then
            PictureBox1.ImageLocation = "ss-upload-3.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Down And
                Source.Text = "ss-upload.png" Then
            PictureBox1.ImageLocation = "ss-upload-2.png"
            SourceImageLocation()
        End If






        'KEY RIGHT
        'ROW 3
        If e.KeyCode = Keys.Right And
        Source.Text = "sss8.png" Then
            PictureBox1.ImageLocation = "sss9.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Right And
        Source.Text = "sss7.png" Then
            PictureBox1.ImageLocation = "sss8.png"
            SourceImageLocation()
        End If

        'ROW 2
        If e.KeyCode = Keys.Right And
        Source.Text = "sss5.png" Then
            PictureBox1.ImageLocation = "sss6.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Right And
        Source.Text = "sss4.png" Then
            PictureBox1.ImageLocation = "sss5.png"
            SourceImageLocation()
        End If
        'ROW 1
        If e.KeyCode = Keys.Right And
        Source.Text = "sss2.png" Then
            PictureBox1.ImageLocation = "sss3.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Right And
         Source.Text = "sss1.png" Then
            PictureBox1.ImageLocation = "sss2.png"
            SourceImageLocation()
        End If
        'MAIN MENU
        If e.KeyCode = Keys.Right And
                Source.Text.Contains("main") Then
            PictureBox1.ImageLocation = "main-settings.png"
            SourceImageLocation()
        End If






        'KEY LEFT
        'ROW 3
        If e.KeyCode = Keys.Left And
        Source.Text = "sss8.png" Then
            PictureBox1.ImageLocation = "sss7.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Left And
        Source.Text = "sss9.png" Then
            PictureBox1.ImageLocation = "sss8.png"
            SourceImageLocation()
        End If
        'ROW 2
        If e.KeyCode = Keys.Left And
        Source.Text = "sss5.png" Then
            PictureBox1.ImageLocation = "sss4.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Left And
        Source.Text = "sss6.png" Then
            PictureBox1.ImageLocation = "sss5.png"
            SourceImageLocation()
        End If
        'ROW 1
        If e.KeyCode = Keys.Left And
        Source.Text = "sss2.png" Then
            PictureBox1.ImageLocation = "sss1.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Left And
        Source.Text = "sss3.png" Then
            PictureBox1.ImageLocation = "sss2.png"
            SourceImageLocation()
        End If
        'MAIN MENU/SETTINGS
        If e.KeyCode = Keys.Left And
                PictureBox1.ImageLocation = ("main-settings.png") Then
            PictureBox1.ImageLocation = "main.png"
            SourceImageLocation()
        End If

    End Sub
    Private Sub Form1_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        'KEY UP
        '(2nd Row)
        If e.KeyCode = Keys.Up And
                Source.Text = "sss4.png" Then
            PictureBox1.ImageLocation = "sss1.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
            Source.Text = "sss5.png" Then
            PictureBox1.ImageLocation = "sss2.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
            Source.Text = "sss6.png" Then
            PictureBox1.ImageLocation = "sss3.png"
            SourceImageLocation()
        End If
        '(3rd Row)
        If e.KeyCode = Keys.Up And
                Source.Text = "sss7.png" Then
            PictureBox1.ImageLocation = "sss4.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
            Source.Text = "sss8.png" Then
            PictureBox1.ImageLocation = "sss5.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
            Source.Text = "sss9.png" Then
            PictureBox1.ImageLocation = "sss6.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
                Source.Text = "ss-upload-2.png" Then
            PictureBox1.ImageLocation = "ss-upload.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
                Source.Text = "ss-upload-3.png" Then
            PictureBox1.ImageLocation = "ss-upload-2.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
        Source.Text = "ss-upload-4.png" Then
            PictureBox1.ImageLocation = "ss-upload-3.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
        Source.Text = "ss-upload-5.png" Then
            PictureBox1.ImageLocation = "ss-upload-4.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
        Source.Text = "main.png" Then
            PictureBox1.ImageLocation = "main-fav.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
Source.Text = "main-ss.png" Then
            PictureBox1.ImageLocation = "main.png"
            SourceImageLocation()
        End If

        If e.KeyCode = Keys.Up And
Source.Text = "main-transfers.png" Then
            PictureBox1.ImageLocation = "main-ss.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
Source.Text = "main-market.png" Then
            PictureBox1.ImageLocation = "main-transfers.png"
            SourceImageLocation()
        End If
        If e.KeyCode = Keys.Up And
Source.Text = "matchmaking.png" Then
            PictureBox1.ImageLocation = "matchmaking-1.png"
            SourceImageLocation()
        End If
    End Sub
End Class
