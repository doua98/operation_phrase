Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub btnMajuscule_Click(sender As Object, e As EventArgs) Handles btnMajuscule.Click
        If txtphrase.Text = "" Then
            MessageBox.Show("Veuillez entrer une phrase.", "Erreur")
        Else
            lblresultat.Text = txtphrase.Text.ToUpper()
        End If
    End Sub

    Private Sub btnMiniscule_Click(sender As Object, e As EventArgs) Handles btnMiniscule.Click
        If txtphrase.Text = "" Then
            MessageBox.Show("Veuillez entrer une phrase.", "Erreur")
        Else
            lblresultat.Text = txtphrase.Text.ToLower()
        End If
    End Sub

    Private Sub btnLongeur_Click(sender As Object, e As EventArgs) Handles btnLongeur.Click
        If txtphrase.Text = "" Then
            MessageBox.Show("Veuillez entrer une phrase.", "Erreur")
        Else
            lblresultat.Text = txtphrase.Text.Length()
        End If
    End Sub
    Private Sub btnRemplacer_Click(sender As Object, e As EventArgs) Handles btnRemplacer.Click
        Dim s As String = txtphrase.Text.Trim()
        If String.IsNullOrEmpty(s) Then
            lblresultat.Text = "Aucune phrase fournie."
            Return
        End If
        Dim newText As String = InputBox(" Saisir le Texte pour remplacer :", "Remplacer")
        If String.IsNullOrEmpty(newText) Then
            lblresultat.Text = "Remplacement annulé."
            Return
        Else
            lblresultat.Text = s.Replace(txtphrase.Text, If(newText, String.Empty))
            txtphrase.Text = newText
        End If
    End Sub
    Private Sub btnDecouper_Click(sender As Object, e As EventArgs) Handles btnDecouper.Click
        Dim s As String = txtphrase.Text.Trim()
        If String.IsNullOrEmpty(s) Then
            lblresultat.Text = "Aucune phrase fournie."
            Return
        End If

        Dim parts() As String = s.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        lblresultat.Text = String.Join(", ", parts)
    End Sub
End Class
