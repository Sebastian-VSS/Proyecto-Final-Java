namespace TallerMecanico.UI.Forms;

/// <summary>Parte de <see cref="CatalogForm"/> generada por el Diseñador de Windows Forms: controles y su distribución.</summary>
partial class CatalogForm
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
        this.flpCatalogTop = new System.Windows.Forms.FlowLayoutPanel();
        this.lblSearch = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.btnImportCsv = new System.Windows.Forms.Button();
        this.dgvCatalog = new System.Windows.Forms.DataGridView();
        this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colItemType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUpdatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblCatalogCount = new System.Windows.Forms.Label();
        this.tmrSearch = new System.Windows.Forms.Timer(this.components);
        this.ttpHelp = new System.Windows.Forms.ToolTip(this.components);
        this.flpCatalogTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvCatalog)).BeginInit();
        this.SuspendLayout();
        //
        // flpCatalogTop
        //
        this.flpCatalogTop.AutoSize = true;
        this.flpCatalogTop.Controls.Add(this.lblSearch);
        this.flpCatalogTop.Controls.Add(this.txtSearch);
        this.flpCatalogTop.Controls.Add(this.btnImportCsv);
        this.flpCatalogTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.flpCatalogTop.Name = "flpCatalogTop";
        this.flpCatalogTop.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
        this.flpCatalogTop.TabIndex = 0;
        //
        // lblSearch
        //
        this.lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSearch.AutoSize = true;
        this.lblSearch.Name = "lblSearch";
        this.lblSearch.Text = "&Buscar:";
        //
        // txtSearch
        //
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Código o descripción";
        this.txtSearch.Size = new System.Drawing.Size(300, 30);
        this.txtSearch.TabIndex = 0;
        this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
        //
        // btnImportCsv
        //
        this.btnImportCsv.AutoSize = true;
        this.btnImportCsv.Margin = new System.Windows.Forms.Padding(20, 3, 3, 3);
        this.btnImportCsv.Name = "btnImportCsv";
        this.btnImportCsv.TabIndex = 1;
        this.btnImportCsv.Text = "&Importar CSV...";
        this.btnImportCsv.Click += new System.EventHandler(this.btnImportCsv_Click);
        //
        // dgvCatalog
        //
        this.dgvCatalog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colCode, this.colDescription, this.colItemType, this.colUnitPrice, this.colStock, this.colUpdatedAt });
        this.dgvCatalog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvCatalog.Name = "dgvCatalog";
        this.dgvCatalog.ReadOnly = true;
        this.dgvCatalog.TabIndex = 1;
        this.dgvCatalog.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCatalog_CellFormatting);
        //
        // colCode
        //
        this.colCode.DataPropertyName = "Code";
        this.colCode.HeaderText = "Código";
        this.colCode.Name = "colCode";
        this.colCode.Width = 120;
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
        this.colItemType.Width = 130;
        //
        // colUnitPrice
        //
        this.colUnitPrice.DataPropertyName = "UnitPrice";
        this.colUnitPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colUnitPrice.HeaderText = "Precio";
        this.colUnitPrice.Name = "colUnitPrice";
        this.colUnitPrice.Width = 140;
        //
        // colStock
        //
        this.colStock.DataPropertyName = "Stock";
        this.colStock.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colStock.HeaderText = "Existencia";
        this.colStock.Name = "colStock";
        this.colStock.Width = 100;
        //
        // colUpdatedAt
        //
        this.colUpdatedAt.DataPropertyName = "UpdatedAt";
        this.colUpdatedAt.DefaultCellStyle.Format = "g";
        this.colUpdatedAt.HeaderText = "Actualizado";
        this.colUpdatedAt.Name = "colUpdatedAt";
        this.colUpdatedAt.Width = 160;
        //
        // lblCatalogCount
        //
        this.lblCatalogCount.AutoSize = true;
        this.lblCatalogCount.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblCatalogCount.Name = "lblCatalogCount";
        this.lblCatalogCount.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
        //
        // tmrSearch
        //
        this.tmrSearch.Interval = 300;
        this.tmrSearch.Tick += new System.EventHandler(this.tmrSearch_Tick);
        //
        // CatalogForm
        //
        this.ClientSize = new System.Drawing.Size(1000, 640);
        this.Controls.Add(this.dgvCatalog);
        this.Controls.Add(this.lblCatalogCount);
        this.Controls.Add(this.flpCatalogTop);
        this.MinimizeBox = false;
        this.Name = "CatalogForm";
        this.Padding = new System.Windows.Forms.Padding(10);
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Catálogo de servicios y refacciones";
        this.Load += new System.EventHandler(this.CatalogForm_Load);
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CatalogForm_KeyDown);
        this.flpCatalogTop.ResumeLayout(false);
        this.flpCatalogTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvCatalog)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel flpCatalogTop;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnImportCsv;
    private System.Windows.Forms.DataGridView dgvCatalog;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItemType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedAt;
    private System.Windows.Forms.Label lblCatalogCount;
    private System.Windows.Forms.Timer tmrSearch;
    private System.Windows.Forms.ToolTip ttpHelp;
}
