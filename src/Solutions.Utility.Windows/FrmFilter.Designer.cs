using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solutions.Utility.Windows
{
    partial class FrmFilter
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFilter));
            DevComponents.DotNetBar.SuperGrid.Style.Background background1 = new DevComponents.DotNetBar.SuperGrid.Style.Background();
            DevComponents.DotNetBar.SuperGrid.Style.Background background2 = new DevComponents.DotNetBar.SuperGrid.Style.Background();
            DevComponents.DotNetBar.SuperGrid.Style.Background background3 = new DevComponents.DotNetBar.SuperGrid.Style.Background();
            DevComponents.DotNetBar.SuperGrid.Style.Background background4 = new DevComponents.DotNetBar.SuperGrid.Style.Background();
            DevComponents.DotNetBar.SuperGrid.Style.BorderColor borderColor1 = new DevComponents.DotNetBar.SuperGrid.Style.BorderColor();
            DevComponents.DotNetBar.SuperGrid.Style.Background background5 = new DevComponents.DotNetBar.SuperGrid.Style.Background();
            this.bnData = new DevComponents.DotNetBar.Controls.BindingNavigatorEx(this.components);
            this.bindingNavigatorCountItem1 = new DevComponents.DotNetBar.LabelItem();
            this.bindingNavigatorMoveFirstItem1 = new DevComponents.DotNetBar.ButtonItem();
            this.bindingNavigatorMovePreviousItem1 = new DevComponents.DotNetBar.ButtonItem();
            this.bindingNavigatorPositionItem1 = new DevComponents.DotNetBar.TextBoxItem();
            this.bindingNavigatorMoveNextItem1 = new DevComponents.DotNetBar.ButtonItem();
            this.bindingNavigatorMoveLastItem1 = new DevComponents.DotNetBar.ButtonItem();
            this.bsData = new System.Windows.Forms.BindingSource(this.components);
            this.hlFind = new DevComponents.DotNetBar.Validator.Highlighter();
            this.label1 = new System.Windows.Forms.Label();
            this.SgcDataX = new DevComponents.DotNetBar.SuperGrid.SuperGridControl();
            ((System.ComponentModel.ISupportInitialize)(this.bnData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsData)).BeginInit();
            this.SuspendLayout();
            // 
            // bnData
            // 
            this.bnData.AccessibleDescription = "DotNetBar Bar (bnData)";
            this.bnData.AccessibleName = "DotNetBar Bar";
            this.bnData.AccessibleRole = System.Windows.Forms.AccessibleRole.ToolBar;
            this.bnData.AntiAlias = true;
            this.bnData.CountLabel = this.bindingNavigatorCountItem1;
            this.bnData.CountLabelFormat = "de {0}";
            this.bnData.Dock = System.Windows.Forms.DockStyle.Top;
            this.bnData.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bnData.GrabHandleStyle = DevComponents.DotNetBar.eGrabHandleStyle.Office2003;
            this.bnData.IsMaximized = false;
            this.bnData.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.bindingNavigatorMoveFirstItem1,
            this.bindingNavigatorMovePreviousItem1,
            this.bindingNavigatorPositionItem1,
            this.bindingNavigatorCountItem1,
            this.bindingNavigatorMoveNextItem1,
            this.bindingNavigatorMoveLastItem1});
            this.bnData.ItemSpacing = 5;
            this.bnData.Location = new System.Drawing.Point(2, 2);
            this.bnData.MoveFirstButton = this.bindingNavigatorMoveFirstItem1;
            this.bnData.MoveLastButton = this.bindingNavigatorMoveLastItem1;
            this.bnData.MoveNextButton = this.bindingNavigatorMoveNextItem1;
            this.bnData.MovePreviousButton = this.bindingNavigatorMovePreviousItem1;
            this.bnData.Name = "bnData";
            this.bnData.PositionTextBox = this.bindingNavigatorPositionItem1;
            this.bnData.RoundCorners = false;
            this.bnData.Size = new System.Drawing.Size(543, 25);
            this.bnData.Stretch = true;
            this.bnData.Style = DevComponents.DotNetBar.eDotNetBarStyle.Office2003;
            this.bnData.TabIndex = 110;
            this.bnData.TabStop = false;
            this.bnData.Text = "bindingNavigatorEx1";
            // 
            // bindingNavigatorCountItem1
            // 
            this.bindingNavigatorCountItem1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bindingNavigatorCountItem1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.bindingNavigatorCountItem1.Name = "bindingNavigatorCountItem1";
            this.bindingNavigatorCountItem1.Text = "de {0}";
            // 
            // bindingNavigatorMoveFirstItem1
            // 
            this.bindingNavigatorMoveFirstItem1.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.bindingNavigatorMoveFirstItem1.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem1.Image")));
            this.bindingNavigatorMoveFirstItem1.Name = "bindingNavigatorMoveFirstItem1";
            this.bindingNavigatorMoveFirstItem1.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor();
            this.bindingNavigatorMoveFirstItem1.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem1
            // 
            this.bindingNavigatorMovePreviousItem1.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.bindingNavigatorMovePreviousItem1.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem1.Image")));
            this.bindingNavigatorMovePreviousItem1.Name = "bindingNavigatorMovePreviousItem1";
            this.bindingNavigatorMovePreviousItem1.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor();
            this.bindingNavigatorMovePreviousItem1.Text = "Move previous";
            // 
            // bindingNavigatorPositionItem1
            // 
            this.bindingNavigatorPositionItem1.AccessibleName = "Position";
            this.bindingNavigatorPositionItem1.BeginGroup = true;
            this.bindingNavigatorPositionItem1.Name = "bindingNavigatorPositionItem1";
            this.bindingNavigatorPositionItem1.Text = "0";
            this.bindingNavigatorPositionItem1.TextBoxWidth = 54;
            this.bindingNavigatorPositionItem1.WatermarkColor = System.Drawing.SystemColors.GrayText;
            // 
            // bindingNavigatorMoveNextItem1
            // 
            this.bindingNavigatorMoveNextItem1.BeginGroup = true;
            this.bindingNavigatorMoveNextItem1.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.bindingNavigatorMoveNextItem1.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem1.Image")));
            this.bindingNavigatorMoveNextItem1.Name = "bindingNavigatorMoveNextItem1";
            this.bindingNavigatorMoveNextItem1.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor();
            this.bindingNavigatorMoveNextItem1.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem1
            // 
            this.bindingNavigatorMoveLastItem1.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.bindingNavigatorMoveLastItem1.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem1.Image")));
            this.bindingNavigatorMoveLastItem1.Name = "bindingNavigatorMoveLastItem1";
            this.bindingNavigatorMoveLastItem1.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor();
            this.bindingNavigatorMoveLastItem1.Text = "Move last";
            // 
            // hlFind
            // 
            this.hlFind.CustomHighlightColors = new System.Drawing.Color[] {
        System.Drawing.Color.Transparent,
        System.Drawing.Color.LightSteelBlue,
        System.Drawing.Color.RoyalBlue};
            this.hlFind.FocusHighlightColor = DevComponents.DotNetBar.Validator.eHighlightColor.Custom;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Location = new System.Drawing.Point(2, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(543, 1);
            this.label1.TabIndex = 112;
            // 
            // SgcDataX
            // 
            this.SgcDataX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SgcDataX.FilterExprColors.SysFunction = System.Drawing.Color.DarkRed;
            this.SgcDataX.Location = new System.Drawing.Point(2, 28);
            this.SgcDataX.Name = "SgcDataX";
            // 
            // 
            // 
            this.SgcDataX.PrimaryGrid.AllowEdit = false;
            this.SgcDataX.PrimaryGrid.ColumnGroupHeaderClickBehavior = DevComponents.DotNetBar.SuperGrid.ColumnHeaderClickBehavior.None;
            this.SgcDataX.PrimaryGrid.ColumnHeaderClickBehavior = DevComponents.DotNetBar.SuperGrid.ColumnHeaderClickBehavior.None;
            background1.Color1 = System.Drawing.Color.White;
            background1.Color2 = System.Drawing.Color.White;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.CellStyles.Default.Background = background1;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.CellStyles.Default.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.CellStyles.Default.TextColor = System.Drawing.Color.Black;
            background2.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(125)))));
            background2.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(125)))));
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.CellStyles.Selected.Background = background2;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.CellStyles.Selected.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.CellStyles.Selected.TextColor = System.Drawing.Color.White;
            background3.Color1 = System.Drawing.Color.LightGray;
            background3.Color2 = System.Drawing.Color.Silver;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.ColumnHeaderStyles.Default.Background = background3;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.ColumnHeaderStyles.Default.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.ColumnHeaderStyles.Default.TextColor = System.Drawing.Color.Black;
            background4.Color1 = System.Drawing.Color.LightCyan;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.FilterColumnHeaderStyles.Default.Background = background4;
            borderColor1.Bottom = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(125)))));
            borderColor1.Left = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(125)))));
            borderColor1.Right = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(125)))));
            borderColor1.Top = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(125)))));
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.BorderColor = borderColor1;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.HeaderLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.HorizontalLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.GridPanelStyle.VerticalLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            background5.Color1 = System.Drawing.Color.LightGray;
            background5.Color2 = System.Drawing.Color.Silver;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.RowStyles.Default.RowHeaderStyle.Background = background5;
            this.SgcDataX.PrimaryGrid.DefaultVisualStyles.RowStyles.Default.RowHeaderStyle.TextColor = System.Drawing.Color.Black;
            this.SgcDataX.PrimaryGrid.EnableColumnFiltering = true;
            this.SgcDataX.PrimaryGrid.EnableFiltering = true;
            this.SgcDataX.PrimaryGrid.EnableRowFiltering = true;
            this.SgcDataX.PrimaryGrid.EnterKeySelectsNextRow = false;
            // 
            // 
            // 
            this.SgcDataX.PrimaryGrid.Filter.Visible = true;
            this.SgcDataX.PrimaryGrid.InitialSelection = DevComponents.DotNetBar.SuperGrid.RelativeSelection.Row;
            this.SgcDataX.PrimaryGrid.MultiSelect = false;
            this.SgcDataX.PrimaryGrid.RowHeaderWidth = 45;
            this.SgcDataX.PrimaryGrid.RowWhitespaceClickBehavior = DevComponents.DotNetBar.SuperGrid.RowWhitespaceClickBehavior.None;
            this.SgcDataX.PrimaryGrid.SelectionGranularity = DevComponents.DotNetBar.SuperGrid.SelectionGranularity.RowWithCellHighlight;
            this.SgcDataX.PrimaryGrid.WhitespaceClickBehavior = DevComponents.DotNetBar.SuperGrid.WhitespaceClickBehavior.None;
            this.SgcDataX.Size = new System.Drawing.Size(543, 316);
            this.SgcDataX.TabIndex = 113;
            this.SgcDataX.Text = "superGridControl1";
            this.SgcDataX.CellActivated += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridCellActivatedEventArgs>(this.SgcDataX_CellActivated);
            this.SgcDataX.CellDoubleClick += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridCellDoubleClickEventArgs>(this.RgvData_CellDoubleClick);
            this.SgcDataX.RowActivated += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridRowActivatedEventArgs>(this.SgcDataX_RowActivated);
            this.SgcDataX.KeyDown += new System.Windows.Forms.KeyEventHandler(this.RgvData_KeyDown);
            // 
            // FrmFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.BottomLeftCornerSize = 0;
            this.BottomRightCornerSize = 0;
            this.ClientSize = new System.Drawing.Size(547, 346);
            this.Controls.Add(this.SgcDataX);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bnData);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmFilter";
            this.Padding = new System.Windows.Forms.Padding(2);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmFilter";
            this.TopLeftCornerSize = 0;
            this.TopRightCornerSize = 0;
            this.Shown += new System.EventHandler(this.FrmFilter_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmFilter_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.FrmFilter_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.bnData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsData)).EndInit();
            this.ResumeLayout(false);

        }
        private DevComponents.DotNetBar.Controls.BindingNavigatorEx bnData;
        private DevComponents.DotNetBar.LabelItem bindingNavigatorCountItem1;
        private DevComponents.DotNetBar.ButtonItem bindingNavigatorMoveFirstItem1;
        private DevComponents.DotNetBar.ButtonItem bindingNavigatorMovePreviousItem1;
        private DevComponents.DotNetBar.TextBoxItem bindingNavigatorPositionItem1;
        private DevComponents.DotNetBar.ButtonItem bindingNavigatorMoveNextItem1;
        private DevComponents.DotNetBar.ButtonItem bindingNavigatorMoveLastItem1;
        private System.Windows.Forms.BindingSource bsData;
        private DevComponents.DotNetBar.Validator.Highlighter hlFind;
        private System.Windows.Forms.Label label1;
        private DevComponents.DotNetBar.SuperGrid.SuperGridControl SgcDataX;

        #endregion
        //private Telerik.WinControls.UI.RadGridView RgvData;
    }
}
