using System.Collections.Generic;

namespace Solutions.Utility.Windows
{

    public class ObjFilter
    {

        #region « DECLARACIÓN DE VARIABLES »

        FrmFilter formito;

        #endregion

        #region « DECLARACIÓN DE EVENTOS »

        public event FrmFilter.EventResultRowData ResultRowData;

        #endregion

        #region « CONSTRUCTORES Y DESTRUCTORES »

        public ObjFilter()
        {
            formito = new FrmFilter();
            formito.ResultRowData += Filter_ResultRowData;
        }

        ~ObjFilter()
        {
            formito.ResultRowData -= Filter_ResultRowData;
            formito = null;
        }

        #endregion

        #region « PROCESOS PRIVADOS »

        private void Filter_ResultRowData(object sender, ResultRowDataEventArgs e)
        { ResultRowData?.Invoke(sender, e); }

        public void ShowFind()
        { formito.ShowDialog(); }

        #endregion

        #region « PROPIEDADES »

        public object DataSource
        {
            get { return formito.DataSource; }
            set { formito.DataSource = value; }
        }

        public string Flag
        {
            get { return formito.Flag; }
            set { formito.Flag = value; }
        }

        public IList<DevComponents.DotNetBar.SuperGrid.GridColumn> Columns
        {
            get { return formito.Columns; }
        }

        public int Width
        {
            get { return formito.Width; }
            set { formito.Width = value; }
        }

        public int Height
        {
            get { return formito.Height; }
            set { formito.Height = value; }
        }

        public System.Drawing.Color GridBorderColorBottom
        {
            get { return formito.GridBorderColorBottom; }
            set { formito.GridBorderColorBottom = value; }
        }

        public System.Drawing.Color GridBorderColorTop
        {
            get { return formito.GridBorderColorTop; }
            set { formito.GridBorderColorTop = value; }
        }

        public System.Drawing.Color GridBorderColorLeft
        {
            get { return formito.GridBorderColorLeft; }
            set { formito.GridBorderColorLeft = value; }
        }

        public System.Drawing.Color GridBorderColorRight
        {
            get { return formito.GridBorderColorRight; }
            set { formito.GridBorderColorRight = value; }
        }

        public System.Drawing.Font TitleFont
        {
            get { return formito.TitleFont; }
            set { formito.TitleFont = value; }
        }

        public string TitleText
        {
            get { return formito.Text; }
            set { formito.Text = value; }
        }

        public System.Windows.Forms.FormStartPosition StartPosition
        {
            get { return formito.StartPosition; }
            set { formito.StartPosition = value; }
        }

        public bool TopMost
        {
            get { return formito.TopMost; }
            set { formito.TopMost = value; }
        }

        #endregion

    }

}
