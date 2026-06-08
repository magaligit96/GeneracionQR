Imports QRCoder
Imports System.Drawing
Public Class Form1
    Dim imagenFondoQR As Bitmap = Nothing
    Dim imagenLogoQR As Bitmap = Nothing
    Dim Explorador As New OpenFileDialog()
    Dim qrCodeDato As QRCodeData = Nothing

    Public Sub GenerarQR()

        Try

            If String.IsNullOrWhiteSpace(LinkLbl.Text) Then Return

            Dim generadorQR As New QRCodeGenerator()
            qrCodeDato = generadorQR.CreateQrCode(LinkLbl.Text, QRCodeGenerator.ECCLevel.H)

            Dim qrCode As New QRCode(qrCodeDato)

            ' QR SIMPLE
            If RadioBtnSimple.Checked Then

                Dim qrFinal As Bitmap = qrCode.GetGraphic(20, Color.Black, Color.White, Nothing, 15)

                If imagenLogoQR IsNot Nothing Then

                    Using g As Graphics = Graphics.FromImage(qrFinal)

                        Dim logoAncho As Integer = qrFinal.Width \ 5
                        Dim logoAlto As Integer = qrFinal.Height \ 5

                        Dim x As Integer = (qrFinal.Width - logoAncho) \ 2
                        Dim y As Integer = (qrFinal.Height - logoAlto) \ 2

                        g.DrawImage(imagenLogoQR, x, y, logoAncho, logoAlto)

                    End Using

                End If

                PicBoxPrevia.Image = qrFinal
                ' QR CON COLOR
            ElseIf RadioBtnColor.Checked Then

                PicBoxPrevia.Image = qrCode.GetGraphic(
                20,
                Color.Black,
                PnlMuestraColor.BackColor,
                Nothing,
                15)

                ' QR CON IMAGEN
            ElseIf RadioBtnImage.Checked Then

                If imagenFondoQR IsNot Nothing Then

                    Dim qrImage As Bitmap = qrCode.GetGraphic(20, Color.Black, Color.Transparent, Nothing, 15)

                    Dim fondo As New Bitmap(qrImage.Width, qrImage.Height)

                    Using g As Graphics = Graphics.FromImage(fondo)

                        ' Dibuja la foto de fondo
                        g.DrawImage(imagenFondoQR, 0, 0, qrImage.Width, qrImage.Height)

                        ' Dibuja el QR encima
                        g.DrawImage(qrImage, 0, 0, qrImage.Width, qrImage.Height)

                    End Using

                    PicBoxPrevia.Image = fondo
                    PicBoxPrevia.Refresh()

                End If

            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.SelectedIndex = 0
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        'limpiamos label link para que muestre la direccion del QR'
        LinkLbl.Text = ""
        Select Case ComboBox1.SelectedIndex
            Case 0
                TxtBoxDetalles.Enabled = False
                TxtBoxDetalles.Text = ("Seleccione una opcion del paso 1")
                TxtBoxDetalles.ForeColor = Color.Gray




            Case 2
                BtnExaminar.Enabled = False
                TxtBoxDetalles.Enabled = False
                Dim Ventana As New Form2()
                Ventana.ShowDialog()


            Case 3, 1, 4
                'desactivo el boton de examinar y el textbox para que no se pueda escribir nada
                BtnExaminar.Enabled = False
                TxtBoxDetalles.Enabled = False

                'creo variable para guardar el resultado del inputbox y agrego que debe empezar con https://
                Dim url As String = InputBox("Ingrese la dirección web:", "Ingrese el URL", "https://")

                'valido que no deje el input vacio
                If String.IsNullOrEmpty(url) Then
                    MessageBox.Show("Operación cancelada por el usuario.", "Aviso")
                    Exit Sub
                End If
                'valido que el url empiece con https:// y si no es asi le agrego https:// al inicio
                If Not url.StartsWith("https://") AndAlso Not url.StartsWith("http://") Then
                    url = "https://" & url
                End If
                'muestro la Url en el link label
                LinkLbl.Text = url

                GenerarQR()


            Case 5
                TxtBoxDetalles.Text = ("Escriba o adjunte lo que desea compartir en el QR")
                BtnExaminar.Enabled = True
                TxtBoxDetalles.Enabled = True
                TxtBoxDetalles.Text = ("Escribir o adjuntar lo que desea compartir en el QR")






        End Select
    End Sub

    Private Sub RadioBtnColor_CheckedChanged(sender As Object, e As EventArgs) Handles RadioBtnColor.CheckedChanged
        If RadioBtnColor.Checked Then

            ' creo variable para el selector de colores
            Dim selectorColor As New ColorDialog()

            ' abro selector colores
            selectorColor.FullOpen = True
            selectorColor.Color = Color.White

            ' comprobamos si el usuario selecciono un color
            If selectorColor.ShowDialog() = DialogResult.OK Then

                'mostramos el color elegido en el panel
                PnlMuestraColor.BackColor = selectorColor.Color


                'genero qr con el color establecido
                GenerarQR()
            Else
                '
                RadioBtnSimple.Checked = True
            End If
        End If
    End Sub

    Private Sub RadioBtnImage_CheckedChanged(sender As Object, e As EventArgs) Handles RadioBtnImage.CheckedChanged
        If RadioBtnImage.Checked Then
            Using Explorador As New OpenFileDialog()
                Explorador.Title = "Seleccione una imagen"
                Explorador.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp"
                If Explorador.ShowDialog = DialogResult.OK Then
                    imagenFondoQR = New Bitmap(Explorador.FileName)


                    GenerarQR()



                Else
                    RadioBtnSimple.Checked = True
                    'Dim qrSimple As Bitmap = QRCode.GetGraphic(20, Color.Black, Color.White, Nothing, 15)
                    'PicBoxPrevia.Image = qrSimple

                End If
            End Using

        End If

    End Sub

    Private Sub BtnAgregarLogo_Click(sender As Object, e As EventArgs) Handles BtnAgregarLogo.Click
        Using Explorador As New OpenFileDialog()
            'filtro para mostrar solo archivos de imagen
            Explorador.Filter = "Imágenes|*.jpg;*.png;*.bmp"
            If Explorador.ShowDialog() = DialogResult.OK Then

                ' Guardamos la imagen y marcamos el RadioButton de fondo
                imagenLogoQR = New Bitmap(Explorador.FileName)

                GenerarQR()
            End If
        End Using
    End Sub

    Private Sub BtnExaminar_Click(sender As Object, e As EventArgs) Handles BtnExaminar.Click
        Using Explorador As New OpenFileDialog()
            Explorador.Title = "Seleccione un archivo"
            If Explorador.ShowDialog = DialogResult.OK Then
                LinkLbl.Text = Explorador.FileName

            End If
        End Using
    End Sub

    Private Sub BtnGenerar_Click(sender As Object, e As EventArgs) Handles BtnGenerar.Click
        If RadioBtnJpg.Checked Then
            Using Guardar As New SaveFileDialog()
                Guardar.Filter = "Archivo JPG|*.jpg"
                If Guardar.ShowDialog() = DialogResult.OK Then
                    PicBoxPrevia.Image.Save(Guardar.FileName, System.Drawing.Imaging.ImageFormat.Jpeg)
                End If
            End Using
        End If
        If RadioBtnPng.Checked Then
            Using Guardar As New SaveFileDialog()
                Guardar.Filter = "Archivo PNG|*.png"
                If Guardar.ShowDialog() = DialogResult.OK Then
                    PicBoxPrevia.Image.Save(Guardar.FileName, System.Drawing.Imaging.ImageFormat.Png)
                End If
            End Using
        End If

        If RadioBtnSvg.Checked Then
            'mostramos que no se puede guarar el qr personalizado en svg
            'en caso de que acepte se le genera un qr simple y si no acepta se cancela la operacion

            If MessageBox.Show("El formato SVG no admite colores ni imágenes de fondo, se guardará un QR simple. ¿Desea continuar?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Return
            Using Guardar As New SaveFileDialog()
                Guardar.Filter = "Archivo SVG|*.svg"
                If Guardar.ShowDialog() = DialogResult.OK Then

                    Dim motorGenerador As New QRCoder.QRCodeGenerator()
                    qrCodeDato = motorGenerador.CreateQrCode(LinkLbl.Text, QRCodeGenerator.ECCLevel.H)
                    Dim qrCodeSvg As New QRCoder.SvgQRCode(qrCodeDato)
                    Dim svg As String = qrCodeSvg.GetGraphic(20)
                    System.IO.File.WriteAllText(Guardar.FileName, svg)
                End If
            End Using

        End If

        If RadioBtnImprimir.Checked Then
            Dim printDoc As New Printing.PrintDocument()

            AddHandler printDoc.PrintPage, Sub(sender2, e2)
                                               e2.Graphics.DrawImage(PicBoxPrevia.Image, New Point(0, 0))
                                           End Sub
            Using printDialog As New System.Windows.Forms.PrintDialog()
                printDialog.Document = printDoc
                If printDialog.ShowDialog() = DialogResult.OK Then
                    printDoc.Print()
                End If
            End Using

        End If

        If RadioBtnCopiar.Checked Then
            'copio imagen
            Clipboard.SetImage(PicBoxPrevia.Image)
            'muestro caertelito 
            MessageBox.Show("QR copiado al portapapeles.", "Copiado", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    Private Sub RadioBtnSimple_CheckedChanged(sender As Object, e As EventArgs) Handles RadioBtnSimple.CheckedChanged

        If RadioBtnSimple.Checked Then
            GenerarQR()
        End If

    End Sub


End Class
