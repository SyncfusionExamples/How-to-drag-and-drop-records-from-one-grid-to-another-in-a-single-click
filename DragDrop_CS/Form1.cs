using Syncfusion.Windows.Forms.Grid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DragDrop_CS
{
    public partial class Form1 : Form
    {
        string str;
        public Form1()
        {
            InitializeComponent();

            // --- Populate DataTable with some initial data ---
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("City", typeof(string));

            dt.Rows.Add(1, "Arun", "Coimbatore");
            dt.Rows.Add(2, "Beena", "Madurai");
            dt.Rows.Add(3, "Chitra", "Salem");
            dt.Rows.Add(4, "Dinesh", "Erode");
            dt.Rows.Add(5, "Esha", "Tiruppur");
            dt.Rows.Add(6, "Farhan", "Chennai");
            dt.Rows.Add(7, "Gita", "Trichy");
            dt.Rows.Add(8, "Hari", "Vellore");
            dt.Rows.Add(9, "Indu", "Karur");
            dt.Rows.Add(10, "Jagan", "Thanjavur");
            dt.Rows.Add(11, "Kiran", "Kanyakumari");
            dt.Rows.Add(12, "Lakshmi", "Pollachi");
            dt.Rows.Add(13, "Mani", "Dindigul");
            dt.Rows.Add(14, "Nisha", "Namakkal");
            dt.Rows.Add(15, "Omkar", "Perambalur");
            dt.Rows.Add(16, "Priya", "Ariyalur");
            dt.Rows.Add(17, "Ravi", "Nagapattinam");
            dt.Rows.Add(18, "Sita", "Pudukkottai");
            dt.Rows.Add(19, "Thiru", "Cuddalore");
            dt.Rows.Add(20, "Uma", "Villupuram");

            gridDataBoundGrid1.DataSource = dt;

            this.gridDataBoundGrid1.Model.Options.SelectCellsMouseButtonsMask = MouseButtons.Left | MouseButtons.Right;

            // --- Populate GridControl with some initial cells ---
            for (int i = 1; i <= 15; i++)
            {
                gridControl1.Model[i, 1].Text = "Row " + i;
                gridControl1.Model[i, 2].Text = "Value " + i;
                gridControl1.Model[i, 3].Text = "Extra " + i;
            }


            // --- Event Subscriptions ---
            this.gridDataBoundGrid1.MouseDown += GridDataBoundGrid1_MouseDown;
            this.gridDataBoundGrid1.MouseUp += GridDataBoundGrid1_MouseUp;
            this.gridControl1.SelectionChanged += GridControl1_SelectionChanged;
        }

        private void GridControl1_SelectionChanged(object sender, Syncfusion.Windows.Forms.Grid.GridSelectionChangedEventArgs e)
        {
            GridCurrentCell cc = this.gridControl1.CurrentCell;
            if (string.IsNullOrEmpty(str) || cc != null || cc.RowIndex < 1 || cc.ColIndex < 1)
                return;
            string myString = str.Replace("\t", ",").Replace("\r\n", ",");
            this.gridControl1[cc.RowIndex, cc.ColIndex].CellValue = myString;
        }

        private void GridDataBoundGrid1_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.gridDataBoundGrid1.Model.Selections.Count > 0)
            {
                this.gridDataBoundGrid1.Model.CutPaste.Copy();
                str = Clipboard.GetText();
            }
        }

        private void GridDataBoundGrid1_MouseDown(object sender, MouseEventArgs e)
        {
            if (this.gridDataBoundGrid1.Model.Selections.Count > 0)
            {
                try
                {
                    this.gridDataBoundGrid1.Model.CutPaste.Copy();
                    string str = Clipboard.GetText();
                    this.gridDataBoundGrid1.DoDragDrop(str, DragDropEffects.Move);
                }
                catch (Exception)
                {
                
                }
            }
        }
    }
}
