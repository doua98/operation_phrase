<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblentete = New System.Windows.Forms.Label()
        Me.txtphrase = New System.Windows.Forms.TextBox()
        Me.btnMajuscule = New System.Windows.Forms.Button()
        Me.btnMiniscule = New System.Windows.Forms.Button()
        Me.btnLongeur = New System.Windows.Forms.Button()
        Me.btnRemplacer = New System.Windows.Forms.Button()
        Me.btnDecouper = New System.Windows.Forms.Button()
        Me.lblresultat = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblentete
        '
        Me.lblentete.AutoSize = True
        Me.lblentete.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblentete.ForeColor = System.Drawing.Color.Maroon
        Me.lblentete.Location = New System.Drawing.Point(12, 22)
        Me.lblentete.Name = "lblentete"
        Me.lblentete.Size = New System.Drawing.Size(238, 29)
        Me.lblentete.TabIndex = 0
        Me.lblentete.Text = "Entrez une phrase :"
        '
        'txtphrase
        '
        Me.txtphrase.Location = New System.Drawing.Point(262, 31)
        Me.txtphrase.Name = "txtphrase"
        Me.txtphrase.Size = New System.Drawing.Size(256, 20)
        Me.txtphrase.TabIndex = 1
        '
        'btnMajuscule
        '
        Me.btnMajuscule.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMajuscule.ForeColor = System.Drawing.Color.Brown
        Me.btnMajuscule.Location = New System.Drawing.Point(128, 81)
        Me.btnMajuscule.Name = "btnMajuscule"
        Me.btnMajuscule.Size = New System.Drawing.Size(114, 49)
        Me.btnMajuscule.TabIndex = 2
        Me.btnMajuscule.Text = "Majuscule"
        Me.btnMajuscule.UseVisualStyleBackColor = True
        '
        'btnMiniscule
        '
        Me.btnMiniscule.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMiniscule.ForeColor = System.Drawing.Color.Brown
        Me.btnMiniscule.Location = New System.Drawing.Point(286, 81)
        Me.btnMiniscule.Name = "btnMiniscule"
        Me.btnMiniscule.Size = New System.Drawing.Size(102, 49)
        Me.btnMiniscule.TabIndex = 3
        Me.btnMiniscule.Text = "Miniscule"
        Me.btnMiniscule.UseVisualStyleBackColor = True
        '
        'btnLongeur
        '
        Me.btnLongeur.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLongeur.ForeColor = System.Drawing.Color.Brown
        Me.btnLongeur.Location = New System.Drawing.Point(427, 81)
        Me.btnLongeur.Name = "btnLongeur"
        Me.btnLongeur.Size = New System.Drawing.Size(104, 49)
        Me.btnLongeur.TabIndex = 4
        Me.btnLongeur.Text = "Longeur"
        Me.btnLongeur.UseVisualStyleBackColor = True
        '
        'btnRemplacer
        '
        Me.btnRemplacer.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemplacer.ForeColor = System.Drawing.Color.Brown
        Me.btnRemplacer.Location = New System.Drawing.Point(128, 149)
        Me.btnRemplacer.Name = "btnRemplacer"
        Me.btnRemplacer.Size = New System.Drawing.Size(114, 54)
        Me.btnRemplacer.TabIndex = 5
        Me.btnRemplacer.Text = "Remplacer"
        Me.btnRemplacer.UseVisualStyleBackColor = True
        '
        'btnDecouper
        '
        Me.btnDecouper.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDecouper.ForeColor = System.Drawing.Color.Brown
        Me.btnDecouper.Location = New System.Drawing.Point(286, 149)
        Me.btnDecouper.Name = "btnDecouper"
        Me.btnDecouper.Size = New System.Drawing.Size(102, 54)
        Me.btnDecouper.TabIndex = 6
        Me.btnDecouper.Text = "Decouper"
        Me.btnDecouper.UseVisualStyleBackColor = True
        '
        'lblresultat
        '
        Me.lblresultat.AutoSize = True
        Me.lblresultat.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblresultat.ForeColor = System.Drawing.Color.Maroon
        Me.lblresultat.Location = New System.Drawing.Point(32, 222)
        Me.lblresultat.Name = "lblresultat"
        Me.lblresultat.Size = New System.Drawing.Size(123, 31)
        Me.lblresultat.TabIndex = 7
        Me.lblresultat.Text = "Resultat"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LavenderBlush
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblresultat)
        Me.Controls.Add(Me.btnDecouper)
        Me.Controls.Add(Me.btnRemplacer)
        Me.Controls.Add(Me.btnLongeur)
        Me.Controls.Add(Me.btnMiniscule)
        Me.Controls.Add(Me.btnMajuscule)
        Me.Controls.Add(Me.txtphrase)
        Me.Controls.Add(Me.lblentete)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblentete As Label
    Friend WithEvents txtphrase As TextBox
    Friend WithEvents btnMajuscule As Button
    Friend WithEvents btnMiniscule As Button
    Friend WithEvents btnLongeur As Button
    Friend WithEvents btnRemplacer As Button
    Friend WithEvents btnDecouper As Button
    Friend WithEvents lblresultat As Label
End Class
