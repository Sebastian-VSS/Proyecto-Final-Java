namespace TallerMecanico.UI.Forms;

/// <summary>Parte de <see cref="ReportsForm"/> generada por el Diseñador de Windows Forms: controles y su distribución.</summary>
partial class ReportsForm
{
    /// <summary>Contenedor de componentes del diseñador.</summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>Libera los recursos usados.</summary>
    /// <param name="disposing"><c>true</c> para liberar recursos administrados.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Código generado por el Diseñador de Windows Forms

    /// <summary>Crea, configura y acomoda los controles. Código generado por el Diseñador; no se edita a mano.</summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.flpReportOptions = new System.Windows.Forms.FlowLayoutPanel();
        this.rbClosedOrders = new System.Windows.Forms.RadioButton();
        this.rbCashCut = new System.Windows.Forms.RadioButton();
        this.lblFrom = new System.Windows.Forms.Label();
        this.dtpFrom = new System.Windows.Forms.DateTimePicker();
        this.lblTo = new System.Windows.Forms.Label();
        this.dtpTo = new System.Windows.Forms.DateTimePicker();
        this.btnGenerate = new System.Windows.Forms.Button();
        this.dgvReport = new System.Windows.Forms.DataGridView();
        this.lblReportTotal = new System.Windows.Forms.Label();
        this.flpReportButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnClose = new System.Windows.Forms.Button();
        this.btnExportCsv = new System.Windows.Forms.Button();
        this.sfdExport = new System.Windows.Forms.SaveFileDialog();
        this.ttpHelp = new System.Windows.Forms.ToolTip(this.components);
        this.flpReportOptions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
        this.flpReportButtons.SuspendLayout();
        this.SuspendLayout();
        //
        // flpReportOptions
        //
        this.flpReportOptions.AutoSize = true;
        this.flpReportOptions.Controls.Add(this.rbClosedOrders);
        this.flpReportOptions.Controls.Add(this.rbCashCut);
        this.flpReportOptions.Controls.Add(this.lblFrom);
        this.flpReportOptions.Controls.Add(this.dtpFrom);
        this.flpReportOptions.Controls.Add(this.lblTo);
        this.flpReportOptions.Controls.Add(this.dtpTo);
        this.flpReportOptions.Controls.Add(this.btnGenerate);
        this.flpReportOptions.Dock = System.Windows.Forms.DockStyle.Top;
        this.flpReportOptions.Name = "flpReportOptions";
        this.flpReportOptions.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
        this.flpReportOptions.TabIndex = 0;
        //
        // rbClosedOrders
        //
        this.rbClosedOrders.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.rbClosedOrders.AutoSize = true;
        this.rbClosedOrders.Checked = true;
        this.rbClosedOrders.Name = "rbClosedOrders";
        this.rbClosedOrders.TabIndex = 0;
        this.rbClosedOrders.TabStop = true;
        this.rbClosedOrders.Text = "Órdenes cerradas";
        this.rbClosedOrders.CheckedChanged += new System.EventHandler(this.ReportType_CheckedChanged);
        //
        // rbCashCut
        //
        this.rbCashCut.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.rbCashCut.AutoSize = true;
        this.rbCashCut.Name = "rbCashCut";
        this.rbCashCut.TabIndex = 1;
        this.rbCashCut.Text = "Corte de caja del día";
        this.rbCashCut.CheckedChanged += new System.EventHandler(this.ReportType_CheckedChanged);
        //
        // lblFrom
        //
        this.lblFrom.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblFrom.AutoSize = true;
        this.lblFrom.Margin = new System.Windows.Forms.Padding(20, 0, 3, 0);
        this.lblFrom.Name = "lblFrom";
        this.lblFrom.Text = "&Desde:";
        //
        // dtpFrom
        //
        this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpFrom.Name = "dtpFrom";
        this.dtpFrom.Size = new System.Drawing.Size(140, 30);
        this.dtpFrom.TabIndex = 2;
        //
        // lblTo
        //
        this.lblTo.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTo.AutoSize = true;
        this.lblTo.Name = "lblTo";
        this.lblTo.Text = "&Hasta:";
        //
        // dtpTo
        //
        this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpTo.Name = "dtpTo";
        this.dtpTo.Size = new System.Drawing.Size(140, 30);
        this.dtpTo.TabIndex = 3;
        //
        // btnGenerate
        //
        this.btnGenerate.AutoSize = true;
        this.btnGenerate.Margin = new System.Windows.Forms.Padding(20, 3, 3, 3);
        this.btnGenerate.Name = "btnGenerate";
        this.btnGenerate.TabIndex = 4;
        this.btnGenerate.Text = "&Generar";
        this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
        //
        // dgvReport
        //
        this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvReport.Name = "dgvReport";
        this.dgvReport.ReadOnly = true;
        this.dgvReport.TabIndex = 1;
        this.dgvReport.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvReport_CellFormatting);
        //
        // lblReportTotal
        //
        this.lblReportTotal.AutoSize = true;
        this.lblReportTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblReportTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblReportTotal.Name = "lblReportTotal";
        this.lblReportTotal.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        //
        // flpReportButtons
        //
        this.flpReportButtons.AutoSize = true;
        this.flpReportButtons.Controls.Add(this.btnClose);
        this.flpReportButtons.Controls.Add(this.btnExportCsv);
        this.flpReportButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.flpReportButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpReportButtons.Name = "flpReportButtons";
        this.flpReportButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.flpReportButtons.TabIndex = 2;
        //
        // btnClose
        //
        this.btnClose.AutoSize = true;
        this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnClose.Name = "btnClose";
        this.btnClose.TabIndex = 1;
        this.btnClose.Text = "Cerrar";
        //
        // btnExportCsv
        //
        this.btnExportCsv.AutoSize = true;
        this.btnExportCsv.Enabled = false;
        this.btnExportCsv.Name = "btnExportCsv";
        this.btnExportCsv.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnExportCsv.TabIndex = 0;
        this.btnExportCsv.Text = "&Exportar a CSV...";
        this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
        //
        // sfdExport
        //
        this.sfdExport.DefaultExt = "csv";
        this.sfdExport.Filter = "CSV (*.csv)|*.csv";
        //
        // ReportsForm
        //
        this.AcceptButton = this.btnGenerate;
        this.CancelButton = this.btnClose;
        this.ClientSize = new System.Drawing.Size(1200, 640);
        this.Controls.Add(this.dgvReport);
        this.Controls.Add(this.lblReportTotal);
        this.Controls.Add(this.flpReportOptions);
        this.Controls.Add(this.flpReportButtons);
        this.MinimizeBox = false;
        this.Name = "ReportsForm";
        this.Padding = new System.Windows.Forms.Padding(10);
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Reportes y exportación";
        this.Load += new System.EventHandler(this.ReportsForm_Load);
        this.flpReportOptions.ResumeLayout(false);
        this.flpReportOptions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
        this.flpReportButtons.ResumeLayout(false);
        this.flpReportButtons.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel flpReportOptions;
    private System.Windows.Forms.RadioButton rbClosedOrders;
    private System.Windows.Forms.RadioButton rbCashCut;
    private System.Windows.Forms.Label lblFrom;
    private System.Windows.Forms.DateTimePicker dtpFrom;
    private System.Windows.Forms.Label lblTo;
    private System.Windows.Forms.DateTimePicker dtpTo;
    private System.Windows.Forms.Button btnGenerate;
    private System.Windows.Forms.DataGridView dgvReport;
    private System.Windows.Forms.Label lblReportTotal;
    private System.Windows.Forms.FlowLayoutPanel flpReportButtons;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnExportCsv;
    private System.Windows.Forms.SaveFileDialog sfdExport;
    private System.Windows.Forms.ToolTip ttpHelp;
}
