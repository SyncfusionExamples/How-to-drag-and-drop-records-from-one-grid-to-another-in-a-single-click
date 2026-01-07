Imports System.Data
Imports Syncfusion.Windows.Forms.Grid

Partial Public Class Form1
    Inherits System.Windows.Forms.Form

    Friend Str As String

    Public Sub New()
        InitializeComponent()

        ' --- Populate GridDataBoundGrid with a DataTable (itemsource) ---
        Dim dt As New DataTable()
        dt.Columns.Add("ID", GetType(Integer))
        dt.Columns.Add("Name", GetType(String))
        dt.Columns.Add("City", GetType(String))

        dt.Rows.Add(1, "Arun", "Coimbatore")
        dt.Rows.Add(2, "Beena", "Madurai")
        dt.Rows.Add(3, "Chitra", "Salem")
        dt.Rows.Add(4, "Dinesh", "Erode")
        dt.Rows.Add(5, "Esha", "Tiruppur")
        dt.Rows.Add(6, "Farhan", "Chennai")
        dt.Rows.Add(7, "Gita", "Trichy")
        dt.Rows.Add(8, "Hari", "Vellore")
        dt.Rows.Add(9, "Indu", "Karur")
        dt.Rows.Add(10, "Jagan", "Thanjavur")
        dt.Rows.Add(11, "Kiran", "Kanyakumari")
        dt.Rows.Add(12, "Lakshmi", "Pollachi")
        dt.Rows.Add(13, "Mani", "Dindigul")
        dt.Rows.Add(14, "Nisha", "Namakkal")
        dt.Rows.Add(15, "Omkar", "Perambalur")
        dt.Rows.Add(16, "Priya", "Ariyalur")
        dt.Rows.Add(17, "Ravi", "Nagapattinam")
        dt.Rows.Add(18, "Sita", "Pudukkottai")
        dt.Rows.Add(19, "Thiru", "Cuddalore")
        dt.Rows.Add(20, "Uma", "Villupuram")

        GridDataBoundGrid1.DataSource = dt

        ' --- Populate GridControl with initial cells ---
        For i As Integer = 1 To 15
            Me.GridControl1.Model(i, 1).Text = "Row " & i
            Me.GridControl1.Model(i, 2).Text = "Value " & i
            Me.GridControl1.Model(i, 3).Text = "Extra " & i
        Next

        AddHandler Me.GridDataBoundGrid1.MouseDown, AddressOf GridDataBoundGrid1_MouseDown
        AddHandler Me.GridDataBoundGrid1.MouseUp, AddressOf GridDataBoundGrid1_MouseUp
        AddHandler Me.GridControl1.SelectionChanged, AddressOf GridControl1_SelectionChanged

        Me.GridDataBoundGrid1.Model.Options.SelectCellsMouseButtonsMask =
            MouseButtons.Left Or MouseButtons.Right
    End Sub

    ' --- Event Handlers ---
    Private Sub GridControl1_SelectionChanged(sender As Object, e As GridSelectionChangedEventArgs)
        Dim cc As GridCurrentCell = Me.GridControl1.CurrentCell
        If String.IsNullOrEmpty(Str) OrElse cc Is Nothing OrElse cc.RowIndex < 1 OrElse cc.ColIndex < 1 Then
            Return
        End If
        Dim myString As String = Str.Replace(vbTab, ",").Replace(vbCrLf, ",")
        Me.GridControl1(cc.RowIndex, cc.ColIndex).CellValue = myString
    End Sub

    Private Sub GridDataBoundGrid1_MouseUp(sender As Object, e As MouseEventArgs)
        If Me.GridDataBoundGrid1.Model.Selections.Count > 0 Then
            Me.GridDataBoundGrid1.Model.CutPaste.Copy()
            Str = Clipboard.GetText()
        End If
    End Sub

    Private Sub GridDataBoundGrid1_MouseDown(sender As Object, e As MouseEventArgs)
        If Me.GridDataBoundGrid1.Model.Selections.Count > 0 Then
            Try
                Me.GridDataBoundGrid1.Model.CutPaste.Copy()
                Dim s As String = Clipboard.GetText()
                Me.GridDataBoundGrid1.DoDragDrop(s, DragDropEffects.Move)
            Catch ex As Exception

            End Try
        End If
    End Sub
End Class
