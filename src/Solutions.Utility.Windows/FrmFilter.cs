using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Solutions.Utility.Windows
{
    public partial class FrmFilter : DevComponents.DotNetBar.Office2007Form
    {

        #region « DECLARACIÓN DE VARIABLES »

        private IList<DevComponents.DotNetBar.SuperGrid.GridRow> rRows;
        private IList<DevComponents.DotNetBar.SuperGrid.GridColumn> columns;

        protected int RowIndex = -1;
        protected int ColIndex;

        private DevComponents.DotNetBar.SuperGrid.GridTextBoxXEditControl textcell;

        private string stringFind = string.Empty;

        #endregion

        #region « DECLARACIÓN DE DELEGADOS Y EVENTOS »

        public delegate void EventResultRowData(object sender, ResultRowDataEventArgs e);
        public event EventResultRowData ResultRowData;

        #endregion

        #region « PROPIEDADES »

        public object DataSource { get; set; }

        public string Flag { get; set; }

        public IList<DevComponents.DotNetBar.SuperGrid.GridColumn> Columns
        {
            get { return columns; }
        }

        public System.Drawing.Color GridBorderColorBottom
        {
            get { return SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor.Bottom; }
            set { SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor.Bottom = value; }
        }

        public System.Drawing.Color GridBorderColorTop
        {
            get { return SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor.Top; }
            set { SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor.Top = value; }
        }

        public System.Drawing.Color GridBorderColorLeft
        {
            get { return SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor.Left; }
            set { SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor.Left = value; }
        }

        public System.Drawing.Color GridBorderColorRight
        {
            get { return SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor.Right; }
            set { SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor.Right = value; }
        }

        public Font TitleFont
        {
            get { return this.CaptionFont; }
            set { this.CaptionFont = value; }
        }

        public System.Drawing.Color BackColorIni
        {
            get { return this.BackColor; }
            set { this.BackColor = value; }
        }


        #endregion

        #region « CONSTRUCTORES Y DESTRUCTORES »

        public FrmFilter()
        {
            InitializeComponent();
            rRows = new List<DevComponents.DotNetBar.SuperGrid.GridRow>();
            columns = new List<DevComponents.DotNetBar.SuperGrid.GridColumn>();
        }

        ~FrmFilter()
        {
            columns = null;
        }

        #endregion

        #region « PROCESOS PRIVADOS »

        protected virtual void OnEventResultRowData()
        {
            try
            {
                if (rRows.Count == 0) { return; }
                if (SgcDataX.PrimaryGrid.Rows.Count > 0)
                {
                    EventResultRowData tmp = ResultRowData;
                    if (tmp != null)
                    {
                        ResultRowDataEventArgs ee;
                        ee = new ResultRowDataEventArgs
                        {
                            Flag = Flag
                        };
                        for (int F = 0; F < rRows.Count; F++)
                        {
                            ResultRow rr;
                            rr = new ResultRow
                            {
                                IndexRow = RowIndex,
                                FieldsCount = SgcDataX.PrimaryGrid.Columns.Count - 1
                            };
                            int numberColIni = 0;
                            numberColIni = 0;
                            for (int C = numberColIni; C < SgcDataX.PrimaryGrid.Columns.Count; C++)
                            {
                                ResultField cc;
                                cc = new ResultField
                                {
                                    FieldName = SgcDataX.PrimaryGrid.Columns[C].DataPropertyName,
                                    HeardText = SgcDataX.PrimaryGrid.Columns[C].HeaderText,
                                    IndexField = C,
                                    Value = SgcDataX.PrimaryGrid.GetCell(RowIndex, C).Value.ToString()
                                };
                                rr.ResultField.Add(cc);
                            }
                            ee.Rows.Add(rr);
                        }
                        tmp(this, ee);
                    }
                    this.Visible = false;
                }
            }
            catch (Exception ex)
            { System.Windows.Forms.MessageBox.Show(ex.Message + ex.Source); }
        }

        private void LoadData()
        {
            try
            {
                bsData.DataSource = this.DataSource;
                for (int A = SgcDataX.PrimaryGrid.Columns.Count; A == 2; A--) { SgcDataX.PrimaryGrid.Columns.RemoveAt(A); }
                for (int B = 0; B < Columns.Count; B++)
                {
                    DevComponents.DotNetBar.SuperGrid.GridColumn col;
                    col = Columns[B];
                    SgcDataX.PrimaryGrid.Columns.Add(col);
                }
                SgcDataX.PerformLayout();
                bnData.BindingSource = bsData;
                SgcDataX.PrimaryGrid.DataSource = bsData;
            }
            catch (Exception ex)
            { System.Windows.Forms.MessageBox.Show(ex.Message); }
        }

        private void Seleccionar()
        {
            if (RowIndex != -1)
            {
                rRows.Add((DevComponents.DotNetBar.SuperGrid.GridRow)SgcDataX.PrimaryGrid.Rows[RowIndex]);
                OnEventResultRowData();
                this.Close();
            }
        }

        #endregion

        #region « EVENTOS DE FORMULARIO »

        private void FrmFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == System.Windows.Forms.Keys.Escape)
            { OnEventResultRowData(); }
        }

        private void FrmFilter_Shown(object sender, EventArgs e)
        {
            LoadData();
            for (int Z = 0; Z < columns.Count; Z++)
            { columns[Z].Name = "col" + Z.ToString(); }
            bnData.Top = 3;
            bnData.Left = 3;
            bnData.Width = this.Width - 22;
            bnData.Height = 40;
            bnData.GrabHandleStyle = DevComponents.DotNetBar.eGrabHandleStyle.StripeFlat;
            SgcDataX.PrimaryGrid.Filter.ActivateFilterEdit(SgcDataX.PrimaryGrid.Columns[0]);
            System.Windows.Forms.SendKeys.Send("{RIGHT}");
            System.Windows.Forms.SendKeys.Send("{LEFT}");
        }

        private void FrmFilter_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Cancel || e.KeyCode == System.Windows.Forms.Keys.Escape)
            { this.Close(); }
        }

        #endregion

        #region « EVENTOS DE GRILLA »

        private void RgvData_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Enter)
            { Seleccionar(); }
        }

        private void RgvData_CellDoubleClick(object sender, DevComponents.DotNetBar.SuperGrid.GridCellDoubleClickEventArgs e)
        { Seleccionar(); }

        private void SgcDataX_CellActivated(object sender, DevComponents.DotNetBar.SuperGrid.GridCellActivatedEventArgs e)
        {
            RowIndex = e.NewActiveCell.RowIndex;
            ColIndex = e.NewActiveCell.ColumnIndex;
            textcell = (DevComponents.DotNetBar.SuperGrid.GridTextBoxXEditControl)e.NewActiveCell.EditControl;
            if (!(textcell is null))
            {
                textcell.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Textcell_KeyDown);
                textcell.KeyPress += new System.Windows.Forms.KeyPressEventHandler(Textcell_KeyPress);
            }
        }

        private void SgcDataX_RowActivated(object sender, DevComponents.DotNetBar.SuperGrid.GridRowActivatedEventArgs e)
        {
            RowIndex = e.NewActiveRow.RowIndex;
            textcell = (DevComponents.DotNetBar.SuperGrid.GridTextBoxXEditControl)SgcDataX.PrimaryGrid.GetCell(e.NewActiveRow.RowIndex, 0).EditControl;
            if (!(textcell is null))
            {
                textcell.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Textcell_KeyDown);
                textcell.KeyPress += new System.Windows.Forms.KeyPressEventHandler(Textcell_KeyPress);
            }
        }

        #endregion

        #region « OBJETOS DE TEXTOS »

        private void Textcell_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Enter)
            { Seleccionar(); }
        }

        private void Textcell_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)System.Windows.Forms.Keys.Enter)
            { Seleccionar(); }
        }

        #endregion

    }

    #region « CLASES ANEXAS »

    public class ResultRowDataEventArgs : EventArgs
    {

        public ResultRowDataEventArgs()
        { Rows = new List<ResultRow>(); }

        public IList<ResultRow> Rows { get; set; }

        public string Flag { get; set; }

    }

    public class ResultField
    {
        public string FieldName { get; set; }
        public string HeardText { get; set; }
        public object Value { get; set; }
        public int IndexField { get; set; }
    }

    public class ResultRow
    {
        public ResultRow()
        { ResultField = new List<ResultField>(); }

        ~ResultRow()
        { ResultField = null; }

        public IList<ResultField> ResultField { get; set; }
        public int FieldsCount { get; set; }
        public int IndexRow { get; set; }
    }

    #endregion

}
