namespace TallerMecanico.UI.Forms;

/// <summary>Parte de <see cref="CsvImportForm"/> generada por el Diseñador de Windows Forms: controles y su distribución.</summary>
partial class CsvImportForm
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
        this.flpFile = new System.Windows.Forms.FlowLayoutPanel();
        this.btnBrowse = new System.Windows.Forms.Button();
        this.txtFilePath = new System.Windows.Forms.TextBox();
        this.lblSummary = new System.Windows.Forms.Label();
        this.tabImport = new System.Windows.Forms.TabControl();
        this.tabPreview = new System.Windows.Forms.TabPage();
        this.dgvPreview = new System.Windows.Forms.DataGridView();
        this.colLine = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colItemType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCurrentPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tabLog = new System.Windows.Forms.TabPage();
        this.dgvLog = new System.Windows.Forms.DataGridView();
        this.colLogLine = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLogSeverity = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLogMessage = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.flpImportButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnClose = new System.Windows.Forms.Button();
        this.btnApplyImport = new System.Windows.Forms.Button();
        this.ofdCsv = new System.Windows.Forms.OpenFileDialog();
        this.ttpHelp = new System.Windows.Forms.ToolTip(this.components);
        this.flpFile.SuspendLayout();
        this.tabImport.SuspendLayout();
        this.tabPreview.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
        this.tabLog.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
        this.flpImportButtons.SuspendLayout();
        this.SuspendLayout();
        //
        // flpFile
        //
        this.flpFile.AutoSize = true;
        this.flpFile.Controls.Add(this.btnBrowse);
        this.flpFile.Controls.Add(this.txtFilePath);
        this.flpFile.Dock = System.Windows.Forms.DockStyle.Top;
        this.flpFile.Name = "flpFile";
        this.flpFile.TabIndex = 0;
        //
        // btnBrowse
        //
        this.btnBrowse.AutoSize = true;
        this.btnBrowse.Name = "btnBrowse";
        this.btnBrowse.TabIndex = 0;
        this.btnBrowse.Text = "&Seleccionar archivo...";
        this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
        //
        // txtFilePath
        //
        this.txtFilePath.Name = "txtFilePath";
        this.txtFilePath.ReadOnly = true;
        this.txtFilePath.Size = new System.Drawing.Size(700, 30);
        this.txtFilePath.TabStop = false;
        //
        // lblSummary
        //
        this.lblSummary.AutoSize = true;
        this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblSummary.Name = "lblSummary";
        this.lblSummary.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
        //
        // tabImport
        //
        this.tabImport.Controls.Add(this.tabPreview);
        this.tabImport.Controls.Add(this.tabLog);
        this.tabImport.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabImport.Name = "tabImport";
        this.tabImport.SelectedIndex = 0;
        this.tabImport.TabIndex = 1;
        //
        // tabPreview
        //
        this.tabPreview.Controls.Add(this.dgvPreview);
        this.tabPreview.Name = "tabPreview";
        this.tabPreview.Padding = new System.Windows.Forms.Padding(6);
        this.tabPreview.Text = "Previsualización";
        //
        // dgvPreview
        //
        this.dgvPreview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colLine, this.colCode, this.colDescription, this.colItemType, this.colUnitPrice, this.colCurrentPrice, this.colStock, this.colAction });
        this.dgvPreview.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvPreview.Name = "dgvPreview";
        this.dgvPreview.ReadOnly = true;
        this.dgvPreview.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPreview_CellFormatting);
        //
        // colLine
        //
        this.colLine.DataPropertyName = "LineNumber";
        this.colLine.HeaderText = "Línea";
        this.colLine.Name = "colLine";
        this.colLine.Width = 60;
        //
        // colCode
        //
        this.colCode.DataPropertyName = "Code";
        this.colCode.HeaderText = "Código";
        this.colCode.Name = "colCode";
        this.colCode.Width = 110;
        //
        // colDescription
        //
        this.colDescription.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colDescription.DataPropertyName = "Description";
        this.colDescription.HeaderText = "Descripción";
        this.colDescription.Name = "colDescription";
        //
        // colItemType
        //
        this.colItemType.DataPropertyName = "ItemType";
        this.colItemType.HeaderText = "Tipo";
        this.colItemType.Name = "colItemType";
        this.colItemType.Width = 120;
        //
        // colUnitPrice
        //
        this.colUnitPrice.DataPropertyName = "UnitPrice";
        this.colUnitPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colUnitPrice.HeaderText = "Precio nuevo";
        this.colUnitPrice.Name = "colUnitPrice";
        this.colUnitPrice.Width = 130;
        //
        // colCurrentPrice
        //
        this.colCurrentPrice.DataPropertyName = "CurrentPrice";
        this.colCurrentPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colCurrentPrice.HeaderText = "Precio actual";
        this.colCurrentPrice.Name = "colCurrentPrice";
        this.colCurrentPrice.Width = 130;
        //
        // colStock
        //
        this.colStock.DataPropertyName = "Stock";
        this.colStock.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colStock.HeaderText = "Existencia";
        this.colStock.Name = "colStock";
        this.colStock.Width = 90;
        //
        // colAction
        //
        this.colAction.DataPropertyName = "Action";
        this.colAction.HeaderText = "Acción";
        this.colAction.Name = "colAction";
        this.colAction.Width = 120;
        //
        // tabLog
        //
        this.tabLog.Controls.Add(this.dgvLog);
        this.tabLog.Name = "tabLog";
        this.tabLog.Padding = new System.Windows.Forms.Padding(6);
        this.tabLog.Text = "Bitácora de errores";
        //
        // dgvLog
        //
        this.dgvLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colLogLine, this.colLogSeverity, this.colLogMessage });
        this.dgvLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvLog.Name = "dgvLog";
        this.dgvLog.ReadOnly = true;
        this.dgvLog.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLog_CellFormatting);
        //
        // colLogLine
        //
        this.colLogLine.DataPropertyName = "LineNumber";
        this.colLogLine.HeaderText = "Línea";
        this.colLogLine.Name = "colLogLine";
        this.colLogLine.Width = 70;
        //
        // colLogSeverity
        //
        this.colLogSeverity.DataPropertyName = "Severity";
        this.colLogSeverity.HeaderText = "Severidad";
        this.colLogSeverity.Name = "colLogSeverity";
        this.colLogSeverity.Width = 110;
        //
        // colLogMessage
        //
        this.colLogMessage.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colLogMessage.DataPropertyName = "MessageKey";
        this.colLogMessage.HeaderText = "Mensaje";
        this.colLogMessage.Name = "colLogMessage";
        //
        // flpImportButtons
        //
        this.flpImportButtons.AutoSize = true;
        this.flpImportButtons.Controls.Add(this.btnClose);
        this.flpImportButtons.Controls.Add(this.btnApplyImport);
        this.flpImportButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.flpImportButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpImportButtons.Name = "flpImportButtons";
        this.flpImportButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.flpImportButtons.TabIndex = 2;
        //
        // btnClose
        //
        this.btnClose.AutoSize = true;
        this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnClose.Name = "btnClose";
        this.btnClose.TabIndex = 1;
        this.btnClose.Text = "Cerrar";
        //
        // btnApplyImport
        //
        this.btnApplyImport.AutoSize = true;
        this.btnApplyImport.Enabled = false;
        this.btnApplyImport.Name = "btnApplyImport";
        this.btnApplyImport.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnApplyImport.TabIndex = 0;
        this.btnApplyImport.Text = "&Sincronizar con la base de datos";
        this.btnApplyImport.Click += new System.EventHandler(this.btnApplyImport_Click);
        //
        // ofdCsv
        //
        this.ofdCsv.Filter = "CSV (*.csv)|*.csv|Texto (*.txt)|*.txt";
        //
        // CsvImportForm
        //
        this.CancelButton = this.btnClose;
        this.ClientSize = new System.Drawing.Size(1100, 640);
        this.Controls.Add(this.tabImport);
        this.Controls.Add(this.lblSummary);
        this.Controls.Add(this.flpFile);
        this.Controls.Add(this.flpImportButtons);
        this.MinimizeBox = false;
        this.Name = "CsvImportForm";
        this.Padding = new System.Windows.Forms.Padding(10);
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Importar catálogo desde CSV";
        this.flpFile.ResumeLayout(false);
        this.flpFile.PerformLayout();
        this.tabImport.ResumeLayout(false);
        this.tabPreview.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();
        this.tabLog.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
        this.flpImportButtons.ResumeLayout(false);
        this.flpImportButtons.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel flpFile;
    private System.Windows.Forms.Button btnBrowse;
    private System.Windows.Forms.TextBox txtFilePath;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.TabControl tabImport;
    private System.Windows.Forms.TabPage tabPreview;
    private System.Windows.Forms.DataGridView dgvPreview;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLine;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItemType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCurrentPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAction;
    private System.Windows.Forms.TabPage tabLog;
    private System.Windows.Forms.DataGridView dgvLog;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLogLine;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLogSeverity;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLogMessage;
    private System.Windows.Forms.FlowLayoutPanel flpImportButtons;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnApplyImport;
    private System.Windows.Forms.OpenFileDialog ofdCsv;
    private System.Windows.Forms.ToolTip ttpHelp;
}
