namespace TallerMecanico.UI.Forms;

/// <summary>Parte de <see cref="MainForm"/> generada por el Diseñador de Windows Forms: controles y su distribución.</summary>
partial class MainForm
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
        this.mnuMain = new System.Windows.Forms.MenuStrip();
        this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuSettings = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuModules = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuNewOrder = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuCustomers = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuCatalog = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
        this.tlsMain = new System.Windows.Forms.ToolStrip();
        this.tsbNewOrder = new System.Windows.Forms.ToolStripButton();
        this.tsbCustomers = new System.Windows.Forms.ToolStripButton();
        this.tsbCatalog = new System.Windows.Forms.ToolStripButton();
        this.tsbReports = new System.Windows.Forms.ToolStripButton();
        this.tssSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
        this.tsbSettings = new System.Windows.Forms.ToolStripButton();
        this.cmbLanguage = new System.Windows.Forms.ToolStripComboBox();
        this.tslLanguage = new System.Windows.Forms.ToolStripLabel();
        this.flpFilters = new System.Windows.Forms.FlowLayoutPanel();
        this.lblView = new System.Windows.Forms.Label();
        this.cmbView = new System.Windows.Forms.ComboBox();
        this.dtpDay = new System.Windows.Forms.DateTimePicker();
        this.lblQuickFilter = new System.Windows.Forms.Label();
        this.txtQuickFilter = new System.Windows.Forms.TextBox();
        this.flpLegend = new System.Windows.Forms.FlowLayoutPanel();
        this.lblLegendTitle = new System.Windows.Forms.Label();
        this.lblLegendOverdue = new System.Windows.Forms.Label();
        this.lblLegendExpress = new System.Windows.Forms.Label();
        this.lblLegendInProgress = new System.Windows.Forms.Label();
        this.lblLegendSoon = new System.Windows.Forms.Label();
        this.lblLegendNormal = new System.Windows.Forms.Label();
        this.lblLegendDone = new System.Windows.Forms.Label();
        this.lblLegendCancelled = new System.Windows.Forms.Label();
        this.splMain = new System.Windows.Forms.SplitContainer();
        this.dgvOrders = new System.Windows.Forms.DataGridView();
        this.colOrderId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colScheduledStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colVehicle = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTechnician = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colServiceType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tlpDetail = new System.Windows.Forms.TableLayoutPanel();
        this.lblDetailTitle = new System.Windows.Forms.Label();
        this.lblDetailCustomer = new System.Windows.Forms.Label();
        this.lblDetailCustomerValue = new System.Windows.Forms.Label();
        this.lblDetailVehicle = new System.Windows.Forms.Label();
        this.lblDetailVehicleValue = new System.Windows.Forms.Label();
        this.lblDetailTechnician = new System.Windows.Forms.Label();
        this.lblDetailTechnicianValue = new System.Windows.Forms.Label();
        this.lblDetailSchedule = new System.Windows.Forms.Label();
        this.lblDetailScheduleValue = new System.Windows.Forms.Label();
        this.lblDetailServiceType = new System.Windows.Forms.Label();
        this.lblDetailServiceTypeValue = new System.Windows.Forms.Label();
        this.lblDetailStatus = new System.Windows.Forms.Label();
        this.lblDetailStatusValue = new System.Windows.Forms.Label();
        this.lblDetailDiagnosis = new System.Windows.Forms.Label();
        this.txtDetailDiagnosis = new System.Windows.Forms.TextBox();
        this.dgvDetailLines = new System.Windows.Forms.DataGridView();
        this.colLineDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLineQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblDetailTotals = new System.Windows.Forms.Label();
        this.lblDetailTotalsValue = new System.Windows.Forms.Label();
        this.flpDetailActions = new System.Windows.Forms.FlowLayoutPanel();
        this.btnEditOrder = new System.Windows.Forms.Button();
        this.btnStartOrder = new System.Windows.Forms.Button();
        this.btnCompleteOrder = new System.Windows.Forms.Button();
        this.btnCancelOrder = new System.Windows.Forms.Button();
        this.stsMain = new System.Windows.Forms.StatusStrip();
        this.tslStatusBusiness = new System.Windows.Forms.ToolStripStatusLabel();
        this.tslStatusOrders = new System.Windows.Forms.ToolStripStatusLabel();
        this.tslStatusClock = new System.Windows.Forms.ToolStripStatusLabel();
        this.tmrClock = new System.Windows.Forms.Timer(this.components);
        this.ttpHelp = new System.Windows.Forms.ToolTip(this.components);
        this.mnuMain.SuspendLayout();
        this.tlsMain.SuspendLayout();
        this.flpFilters.SuspendLayout();
        this.flpLegend.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.splMain)).BeginInit();
        this.splMain.Panel1.SuspendLayout();
        this.splMain.Panel2.SuspendLayout();
        this.splMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
        this.tlpDetail.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvDetailLines)).BeginInit();
        this.flpDetailActions.SuspendLayout();
        this.stsMain.SuspendLayout();
        this.SuspendLayout();
        //
        // mnuMain
        //
        this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuFile, this.mnuModules, this.mnuHelp });
        this.mnuMain.Name = "mnuMain";
        this.mnuMain.TabIndex = 0;
        //
        // mnuFile
        //
        this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuSettings, this.mnuSeparator1, this.mnuExit });
        this.mnuFile.Name = "mnuFile";
        this.mnuFile.Text = "&Archivo";
        //
        // mnuSettings
        //
        this.mnuSettings.Name = "mnuSettings";
        this.mnuSettings.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Oemcomma;
        this.mnuSettings.Text = "&Configuración...";
        this.mnuSettings.Click += new System.EventHandler(this.mnuSettings_Click);
        //
        // mnuSeparator1
        //
        this.mnuSeparator1.Name = "mnuSeparator1";
        //
        // mnuExit
        //
        this.mnuExit.Name = "mnuExit";
        this.mnuExit.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4;
        this.mnuExit.Text = "&Salir";
        this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
        //
        // mnuModules
        //
        this.mnuModules.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuNewOrder, this.mnuCustomers, this.mnuCatalog, this.mnuReports });
        this.mnuModules.Name = "mnuModules";
        this.mnuModules.Text = "&Módulos";
        //
        // mnuNewOrder
        //
        this.mnuNewOrder.Name = "mnuNewOrder";
        this.mnuNewOrder.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
        this.mnuNewOrder.Text = "&Nueva orden de servicio...";
        this.mnuNewOrder.Click += new System.EventHandler(this.NewOrder_Click);
        //
        // mnuCustomers
        //
        this.mnuCustomers.Name = "mnuCustomers";
        this.mnuCustomers.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.K;
        this.mnuCustomers.Text = "&Clientes y vehículos...";
        this.mnuCustomers.Click += new System.EventHandler(this.Customers_Click);
        //
        // mnuCatalog
        //
        this.mnuCatalog.Name = "mnuCatalog";
        this.mnuCatalog.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U;
        this.mnuCatalog.Text = "C&atálogo de servicios y refacciones...";
        this.mnuCatalog.Click += new System.EventHandler(this.Catalog_Click);
        //
        // mnuReports
        //
        this.mnuReports.Name = "mnuReports";
        this.mnuReports.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R;
        this.mnuReports.Text = "&Reportes y exportación...";
        this.mnuReports.Click += new System.EventHandler(this.Reports_Click);
        //
        // mnuHelp
        //
        this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuAbout });
        this.mnuHelp.Name = "mnuHelp";
        this.mnuHelp.Text = "A&yuda";
        //
        // mnuAbout
        //
        this.mnuAbout.Name = "mnuAbout";
        this.mnuAbout.ShortcutKeys = System.Windows.Forms.Keys.F1;
        this.mnuAbout.Text = "&Acerca de...";
        this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
        //
        // tlsMain
        //
        this.tlsMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
        this.tlsMain.ImageScalingSize = new System.Drawing.Size(20, 20);
        this.tlsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsbNewOrder, this.tsbCustomers, this.tsbCatalog, this.tsbReports, this.tssSeparator1, this.tsbRefresh, this.tsbSettings, this.cmbLanguage, this.tslLanguage });
        this.tlsMain.Name = "tlsMain";
        this.tlsMain.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.tlsMain.TabIndex = 1;
        //
        // tsbNewOrder
        //
        this.tsbNewOrder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbNewOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.tsbNewOrder.Name = "tsbNewOrder";
        this.tsbNewOrder.Text = "+ Nueva orden";
        this.tsbNewOrder.Click += new System.EventHandler(this.NewOrder_Click);
        //
        // tsbCustomers
        //
        this.tsbCustomers.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbCustomers.Name = "tsbCustomers";
        this.tsbCustomers.Text = "Clientes";
        this.tsbCustomers.Click += new System.EventHandler(this.Customers_Click);
        //
        // tsbCatalog
        //
        this.tsbCatalog.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbCatalog.Name = "tsbCatalog";
        this.tsbCatalog.Text = "Catálogo";
        this.tsbCatalog.Click += new System.EventHandler(this.Catalog_Click);
        //
        // tsbReports
        //
        this.tsbReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbReports.Name = "tsbReports";
        this.tsbReports.Text = "Reportes";
        this.tsbReports.Click += new System.EventHandler(this.Reports_Click);
        //
        // tssSeparator1
        //
        this.tssSeparator1.Name = "tssSeparator1";
        //
        // tsbRefresh
        //
        this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbRefresh.Name = "tsbRefresh";
        this.tsbRefresh.Text = "Actualizar (F5)";
        this.tsbRefresh.Click += new System.EventHandler(this.tsbRefresh_Click);
        //
        // tsbSettings
        //
        this.tsbSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbSettings.Name = "tsbSettings";
        this.tsbSettings.Text = "Configuración";
        this.tsbSettings.Click += new System.EventHandler(this.mnuSettings_Click);
        //
        // cmbLanguage
        //
        this.cmbLanguage.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
        this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbLanguage.Name = "cmbLanguage";
        this.cmbLanguage.Size = new System.Drawing.Size(120, 28);
        this.cmbLanguage.SelectedIndexChanged += new System.EventHandler(this.cmbLanguage_SelectedIndexChanged);
        //
        // tslLanguage
        //
        this.tslLanguage.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
        this.tslLanguage.Name = "tslLanguage";
        this.tslLanguage.Text = "Idioma:";
        //
        // flpFilters
        //
        this.flpFilters.AutoSize = true;
        this.flpFilters.Controls.Add(this.lblView);
        this.flpFilters.Controls.Add(this.cmbView);
        this.flpFilters.Controls.Add(this.dtpDay);
        this.flpFilters.Controls.Add(this.lblQuickFilter);
        this.flpFilters.Controls.Add(this.txtQuickFilter);
        this.flpFilters.Dock = System.Windows.Forms.DockStyle.Top;
        this.flpFilters.Name = "flpFilters";
        this.flpFilters.Padding = new System.Windows.Forms.Padding(8, 6, 8, 0);
        this.flpFilters.TabIndex = 2;
        this.flpFilters.WrapContents = true;
        //
        // lblView
        //
        this.lblView.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblView.AutoSize = true;
        this.lblView.Name = "lblView";
        this.lblView.Text = "&Mostrar:";
        //
        // cmbView
        //
        this.cmbView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbView.Name = "cmbView";
        this.cmbView.Size = new System.Drawing.Size(220, 31);
        this.cmbView.TabIndex = 0;
        this.cmbView.SelectedIndexChanged += new System.EventHandler(this.cmbView_SelectedIndexChanged);
        //
        // dtpDay
        //
        this.dtpDay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpDay.Name = "dtpDay";
        this.dtpDay.Size = new System.Drawing.Size(140, 30);
        this.dtpDay.TabIndex = 1;
        this.dtpDay.ValueChanged += new System.EventHandler(this.dtpDay_ValueChanged);
        //
        // lblQuickFilter
        //
        this.lblQuickFilter.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblQuickFilter.AutoSize = true;
        this.lblQuickFilter.Margin = new System.Windows.Forms.Padding(20, 0, 3, 0);
        this.lblQuickFilter.Name = "lblQuickFilter";
        this.lblQuickFilter.Text = "&Filtrar:";
        //
        // txtQuickFilter
        //
        this.txtQuickFilter.Name = "txtQuickFilter";
        this.txtQuickFilter.PlaceholderText = "Cliente, placas, técnico o folio";
        this.txtQuickFilter.Size = new System.Drawing.Size(280, 30);
        this.txtQuickFilter.TabIndex = 2;
        this.txtQuickFilter.TextChanged += new System.EventHandler(this.txtQuickFilter_TextChanged);
        //
        // flpLegend
        //
        this.flpLegend.AutoSize = true;
        this.flpLegend.Controls.Add(this.lblLegendTitle);
        this.flpLegend.Controls.Add(this.lblLegendOverdue);
        this.flpLegend.Controls.Add(this.lblLegendExpress);
        this.flpLegend.Controls.Add(this.lblLegendInProgress);
        this.flpLegend.Controls.Add(this.lblLegendSoon);
        this.flpLegend.Controls.Add(this.lblLegendNormal);
        this.flpLegend.Controls.Add(this.lblLegendDone);
        this.flpLegend.Controls.Add(this.lblLegendCancelled);
        this.flpLegend.Dock = System.Windows.Forms.DockStyle.Top;
        this.flpLegend.Name = "flpLegend";
        this.flpLegend.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.flpLegend.TabIndex = 3;
        //
        // lblLegendTitle
        //
        this.lblLegendTitle.AutoSize = true;
        this.lblLegendTitle.Margin = new System.Windows.Forms.Padding(3, 4, 6, 3);
        this.lblLegendTitle.Name = "lblLegendTitle";
        this.lblLegendTitle.Text = "Código de colores:";
        //
        // lblLegendOverdue
        //
        this.lblLegendOverdue.AutoSize = true;
        this.lblLegendOverdue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblLegendOverdue.Name = "lblLegendOverdue";
        this.lblLegendOverdue.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.lblLegendOverdue.Text = "Retrasada";
        //
        // lblLegendExpress
        //
        this.lblLegendExpress.AutoSize = true;
        this.lblLegendExpress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblLegendExpress.Name = "lblLegendExpress";
        this.lblLegendExpress.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.lblLegendExpress.Text = "Express";
        //
        // lblLegendInProgress
        //
        this.lblLegendInProgress.AutoSize = true;
        this.lblLegendInProgress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblLegendInProgress.Name = "lblLegendInProgress";
        this.lblLegendInProgress.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.lblLegendInProgress.Text = "En proceso";
        //
        // lblLegendSoon
        //
        this.lblLegendSoon.AutoSize = true;
        this.lblLegendSoon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblLegendSoon.Name = "lblLegendSoon";
        this.lblLegendSoon.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.lblLegendSoon.Text = "Inicia en < 1 h";
        //
        // lblLegendNormal
        //
        this.lblLegendNormal.AutoSize = true;
        this.lblLegendNormal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblLegendNormal.Name = "lblLegendNormal";
        this.lblLegendNormal.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.lblLegendNormal.Text = "Programada";
        //
        // lblLegendDone
        //
        this.lblLegendDone.AutoSize = true;
        this.lblLegendDone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblLegendDone.Name = "lblLegendDone";
        this.lblLegendDone.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.lblLegendDone.Text = "Finalizada";
        //
        // lblLegendCancelled
        //
        this.lblLegendCancelled.AutoSize = true;
        this.lblLegendCancelled.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblLegendCancelled.Name = "lblLegendCancelled";
        this.lblLegendCancelled.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.lblLegendCancelled.Text = "Cancelada";
        //
        // splMain
        //
        this.splMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
        this.splMain.Name = "splMain";
        this.splMain.Panel1.Controls.Add(this.dgvOrders);
        this.splMain.Panel1.Padding = new System.Windows.Forms.Padding(8, 4, 0, 8);
        this.splMain.Panel2.Controls.Add(this.tlpDetail);
        this.splMain.Panel2.Padding = new System.Windows.Forms.Padding(0, 4, 8, 8);
        this.splMain.Size = new System.Drawing.Size(1280, 560);
        this.splMain.SplitterDistance = 860;
        this.splMain.TabIndex = 4;
        //
        // dgvOrders
        //
        this.dgvOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colOrderId, this.colScheduledStart, this.colCustomer, this.colVehicle, this.colTechnician, this.colServiceType, this.colStatus, this.colTotal });
        this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvOrders.Name = "dgvOrders";
        this.dgvOrders.ReadOnly = true;
        this.dgvOrders.TabIndex = 0;
        this.dgvOrders.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrders_CellDoubleClick);
        this.dgvOrders.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvOrders_CellFormatting);
        this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);
        this.dgvOrders.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvOrders_KeyDown);
        //
        // colOrderId
        //
        this.colOrderId.DataPropertyName = "Id";
        this.colOrderId.HeaderText = "Folio";
        this.colOrderId.Name = "colOrderId";
        this.colOrderId.Width = 70;
        //
        // colScheduledStart
        //
        this.colScheduledStart.DataPropertyName = "ScheduledStart";
        this.colScheduledStart.DefaultCellStyle.Format = "g";
        this.colScheduledStart.HeaderText = "Programada";
        this.colScheduledStart.Name = "colScheduledStart";
        this.colScheduledStart.Width = 150;
        //
        // colCustomer
        //
        this.colCustomer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colCustomer.DataPropertyName = "CustomerName";
        this.colCustomer.HeaderText = "Cliente";
        this.colCustomer.Name = "colCustomer";
        //
        // colVehicle
        //
        this.colVehicle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colVehicle.DataPropertyName = "VehicleDescription";
        this.colVehicle.HeaderText = "Vehículo";
        this.colVehicle.Name = "colVehicle";
        //
        // colTechnician
        //
        this.colTechnician.DataPropertyName = "TechnicianName";
        this.colTechnician.HeaderText = "Técnico";
        this.colTechnician.Name = "colTechnician";
        this.colTechnician.Width = 160;
        //
        // colServiceType
        //
        this.colServiceType.DataPropertyName = "ServiceType";
        this.colServiceType.HeaderText = "Tipo";
        this.colServiceType.Name = "colServiceType";
        this.colServiceType.Width = 100;
        //
        // colStatus
        //
        this.colStatus.DataPropertyName = "Status";
        this.colStatus.HeaderText = "Estatus";
        this.colStatus.Name = "colStatus";
        this.colStatus.Width = 110;
        //
        // colTotal
        //
        this.colTotal.DataPropertyName = "Total";
        this.colTotal.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colTotal.HeaderText = "Total";
        this.colTotal.Name = "colTotal";
        this.colTotal.Width = 130;
        //
        // tlpDetail
        //
        this.tlpDetail.BackColor = System.Drawing.Color.White;
        this.tlpDetail.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.None;
        this.tlpDetail.ColumnCount = 2;
        this.tlpDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpDetail.Controls.Add(this.lblDetailTitle, 0, 0);
        this.tlpDetail.Controls.Add(this.lblDetailCustomer, 0, 1);
        this.tlpDetail.Controls.Add(this.lblDetailCustomerValue, 1, 1);
        this.tlpDetail.Controls.Add(this.lblDetailVehicle, 0, 2);
        this.tlpDetail.Controls.Add(this.lblDetailVehicleValue, 1, 2);
        this.tlpDetail.Controls.Add(this.lblDetailTechnician, 0, 3);
        this.tlpDetail.Controls.Add(this.lblDetailTechnicianValue, 1, 3);
        this.tlpDetail.Controls.Add(this.lblDetailSchedule, 0, 4);
        this.tlpDetail.Controls.Add(this.lblDetailScheduleValue, 1, 4);
        this.tlpDetail.Controls.Add(this.lblDetailServiceType, 0, 5);
        this.tlpDetail.Controls.Add(this.lblDetailServiceTypeValue, 1, 5);
        this.tlpDetail.Controls.Add(this.lblDetailStatus, 0, 6);
        this.tlpDetail.Controls.Add(this.lblDetailStatusValue, 1, 6);
        this.tlpDetail.Controls.Add(this.lblDetailDiagnosis, 0, 7);
        this.tlpDetail.Controls.Add(this.txtDetailDiagnosis, 0, 8);
        this.tlpDetail.Controls.Add(this.dgvDetailLines, 0, 9);
        this.tlpDetail.Controls.Add(this.lblDetailTotals, 0, 10);
        this.tlpDetail.Controls.Add(this.lblDetailTotalsValue, 1, 10);
        this.tlpDetail.Controls.Add(this.flpDetailActions, 0, 11);
        this.tlpDetail.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpDetail.Name = "tlpDetail";
        this.tlpDetail.Padding = new System.Windows.Forms.Padding(10);
        this.tlpDetail.RowCount = 12;
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDetail.TabIndex = 1;
        //
        // lblDetailTitle
        //
        this.lblDetailTitle.AutoSize = true;
        this.tlpDetail.SetColumnSpan(this.lblDetailTitle, 2);
        this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
        this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
        this.lblDetailTitle.Margin = new System.Windows.Forms.Padding(3, 0, 3, 10);
        this.lblDetailTitle.Name = "lblDetailTitle";
        this.lblDetailTitle.Text = "Detalle de la orden";
        //
        // lblDetailCustomer
        //
        this.lblDetailCustomer.AutoSize = true;
        this.lblDetailCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDetailCustomer.Name = "lblDetailCustomer";
        this.lblDetailCustomer.Text = "Cliente:";
        //
        // lblDetailCustomerValue
        //
        this.lblDetailCustomerValue.AutoSize = true;
        this.lblDetailCustomerValue.Name = "lblDetailCustomerValue";
        //
        // lblDetailVehicle
        //
        this.lblDetailVehicle.AutoSize = true;
        this.lblDetailVehicle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDetailVehicle.Name = "lblDetailVehicle";
        this.lblDetailVehicle.Text = "Vehículo:";
        //
        // lblDetailVehicleValue
        //
        this.lblDetailVehicleValue.AutoSize = true;
        this.lblDetailVehicleValue.Name = "lblDetailVehicleValue";
        //
        // lblDetailTechnician
        //
        this.lblDetailTechnician.AutoSize = true;
        this.lblDetailTechnician.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDetailTechnician.Name = "lblDetailTechnician";
        this.lblDetailTechnician.Text = "Técnico:";
        //
        // lblDetailTechnicianValue
        //
        this.lblDetailTechnicianValue.AutoSize = true;
        this.lblDetailTechnicianValue.Name = "lblDetailTechnicianValue";
        //
        // lblDetailSchedule
        //
        this.lblDetailSchedule.AutoSize = true;
        this.lblDetailSchedule.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDetailSchedule.Name = "lblDetailSchedule";
        this.lblDetailSchedule.Text = "Horario:";
        //
        // lblDetailScheduleValue
        //
        this.lblDetailScheduleValue.AutoSize = true;
        this.lblDetailScheduleValue.Name = "lblDetailScheduleValue";
        //
        // lblDetailServiceType
        //
        this.lblDetailServiceType.AutoSize = true;
        this.lblDetailServiceType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDetailServiceType.Name = "lblDetailServiceType";
        this.lblDetailServiceType.Text = "Tipo:";
        //
        // lblDetailServiceTypeValue
        //
        this.lblDetailServiceTypeValue.AutoSize = true;
        this.lblDetailServiceTypeValue.Name = "lblDetailServiceTypeValue";
        //
        // lblDetailStatus
        //
        this.lblDetailStatus.AutoSize = true;
        this.lblDetailStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDetailStatus.Name = "lblDetailStatus";
        this.lblDetailStatus.Text = "Estatus:";
        //
        // lblDetailStatusValue
        //
        this.lblDetailStatusValue.AutoSize = true;
        this.lblDetailStatusValue.Name = "lblDetailStatusValue";
        this.lblDetailStatusValue.Padding = new System.Windows.Forms.Padding(6, 1, 6, 1);
        //
        // lblDetailDiagnosis
        //
        this.lblDetailDiagnosis.AutoSize = true;
        this.tlpDetail.SetColumnSpan(this.lblDetailDiagnosis, 2);
        this.lblDetailDiagnosis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDetailDiagnosis.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
        this.lblDetailDiagnosis.Name = "lblDetailDiagnosis";
        this.lblDetailDiagnosis.Text = "Diagnóstico:";
        //
        // txtDetailDiagnosis
        //
        this.tlpDetail.SetColumnSpan(this.txtDetailDiagnosis, 2);
        this.txtDetailDiagnosis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtDetailDiagnosis.Multiline = true;
        this.txtDetailDiagnosis.Name = "txtDetailDiagnosis";
        this.txtDetailDiagnosis.ReadOnly = true;
        this.txtDetailDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDetailDiagnosis.TabStop = false;
        //
        // dgvDetailLines
        //
        this.dgvDetailLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colLineDescription, this.colLineQuantity, this.colLineTotal });
        this.tlpDetail.SetColumnSpan(this.dgvDetailLines, 2);
        this.dgvDetailLines.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvDetailLines.Name = "dgvDetailLines";
        this.dgvDetailLines.ReadOnly = true;
        this.dgvDetailLines.TabStop = false;
        this.dgvDetailLines.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDetailLines_CellFormatting);
        //
        // colLineDescription
        //
        this.colLineDescription.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colLineDescription.DataPropertyName = "Description";
        this.colLineDescription.HeaderText = "Concepto";
        this.colLineDescription.Name = "colLineDescription";
        //
        // colLineQuantity
        //
        this.colLineQuantity.DataPropertyName = "Quantity";
        this.colLineQuantity.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colLineQuantity.DefaultCellStyle.Format = "0.##";
        this.colLineQuantity.HeaderText = "Cant.";
        this.colLineQuantity.Name = "colLineQuantity";
        this.colLineQuantity.Width = 60;
        //
        // colLineTotal
        //
        this.colLineTotal.DataPropertyName = "LineTotal";
        this.colLineTotal.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colLineTotal.HeaderText = "Importe";
        this.colLineTotal.Name = "colLineTotal";
        this.colLineTotal.Width = 120;
        //
        // lblDetailTotals
        //
        this.lblDetailTotals.AutoSize = true;
        this.lblDetailTotals.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDetailTotals.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
        this.lblDetailTotals.Name = "lblDetailTotals";
        this.lblDetailTotals.Text = "Importes:";
        //
        // lblDetailTotalsValue
        //
        this.lblDetailTotalsValue.AutoSize = true;
        this.lblDetailTotalsValue.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
        this.lblDetailTotalsValue.Name = "lblDetailTotalsValue";
        //
        // flpDetailActions
        //
        this.flpDetailActions.AutoSize = true;
        this.tlpDetail.SetColumnSpan(this.flpDetailActions, 2);
        this.flpDetailActions.Controls.Add(this.btnEditOrder);
        this.flpDetailActions.Controls.Add(this.btnStartOrder);
        this.flpDetailActions.Controls.Add(this.btnCompleteOrder);
        this.flpDetailActions.Controls.Add(this.btnCancelOrder);
        this.flpDetailActions.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpDetailActions.Name = "flpDetailActions";
        //
        // btnEditOrder
        //
        this.btnEditOrder.AutoSize = true;
        this.btnEditOrder.Name = "btnEditOrder";
        this.btnEditOrder.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.btnEditOrder.TabIndex = 0;
        this.btnEditOrder.Text = "&Editar";
        this.btnEditOrder.Click += new System.EventHandler(this.btnEditOrder_Click);
        //
        // btnStartOrder
        //
        this.btnStartOrder.AutoSize = true;
        this.btnStartOrder.Name = "btnStartOrder";
        this.btnStartOrder.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.btnStartOrder.TabIndex = 1;
        this.btnStartOrder.Text = "&Iniciar";
        this.btnStartOrder.Click += new System.EventHandler(this.btnStartOrder_Click);
        //
        // btnCompleteOrder
        //
        this.btnCompleteOrder.AutoSize = true;
        this.btnCompleteOrder.Name = "btnCompleteOrder";
        this.btnCompleteOrder.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.btnCompleteOrder.TabIndex = 2;
        this.btnCompleteOrder.Text = "&Finalizar";
        this.btnCompleteOrder.Click += new System.EventHandler(this.btnCompleteOrder_Click);
        //
        // btnCancelOrder
        //
        this.btnCancelOrder.AutoSize = true;
        this.btnCancelOrder.Name = "btnCancelOrder";
        this.btnCancelOrder.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.btnCancelOrder.TabIndex = 3;
        this.btnCancelOrder.Text = "Ca&ncelar orden";
        this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
        //
        // stsMain
        //
        this.stsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tslStatusBusiness, this.tslStatusOrders, this.tslStatusClock });
        this.stsMain.Name = "stsMain";
        this.stsMain.TabIndex = 5;
        //
        // tslStatusBusiness
        //
        this.tslStatusBusiness.Name = "tslStatusBusiness";
        //
        // tslStatusOrders
        //
        this.tslStatusOrders.Name = "tslStatusOrders";
        this.tslStatusOrders.Spring = true;
        this.tslStatusOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // tslStatusClock
        //
        this.tslStatusClock.Name = "tslStatusClock";
        //
        // tmrClock
        //
        this.tmrClock.Interval = 30000;
        this.tmrClock.Tick += new System.EventHandler(this.tmrClock_Tick);
        //
        // MainForm
        //
        this.ClientSize = new System.Drawing.Size(1360, 800);
        this.Controls.Add(this.splMain);
        this.Controls.Add(this.flpLegend);
        this.Controls.Add(this.flpFilters);
        this.Controls.Add(this.tlsMain);
        this.Controls.Add(this.stsMain);
        this.Controls.Add(this.mnuMain);
        this.MainMenuStrip = this.mnuMain;
        this.MinimumSize = new System.Drawing.Size(1024, 640);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Tablero de órdenes";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.Shown += new System.EventHandler(this.MainForm_Shown);
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
        this.mnuMain.ResumeLayout(false);
        this.mnuMain.PerformLayout();
        this.tlsMain.ResumeLayout(false);
        this.tlsMain.PerformLayout();
        this.flpFilters.ResumeLayout(false);
        this.flpFilters.PerformLayout();
        this.flpLegend.ResumeLayout(false);
        this.flpLegend.PerformLayout();
        this.splMain.Panel1.ResumeLayout(false);
        this.splMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splMain)).EndInit();
        this.splMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
        this.tlpDetail.ResumeLayout(false);
        this.tlpDetail.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvDetailLines)).EndInit();
        this.flpDetailActions.ResumeLayout(false);
        this.flpDetailActions.PerformLayout();
        this.stsMain.ResumeLayout(false);
        this.stsMain.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip mnuMain;
    private System.Windows.Forms.ToolStripMenuItem mnuFile;
    private System.Windows.Forms.ToolStripMenuItem mnuSettings;
    private System.Windows.Forms.ToolStripSeparator mnuSeparator1;
    private System.Windows.Forms.ToolStripMenuItem mnuExit;
    private System.Windows.Forms.ToolStripMenuItem mnuModules;
    private System.Windows.Forms.ToolStripMenuItem mnuNewOrder;
    private System.Windows.Forms.ToolStripMenuItem mnuCustomers;
    private System.Windows.Forms.ToolStripMenuItem mnuCatalog;
    private System.Windows.Forms.ToolStripMenuItem mnuReports;
    private System.Windows.Forms.ToolStripMenuItem mnuHelp;
    private System.Windows.Forms.ToolStripMenuItem mnuAbout;
    private System.Windows.Forms.ToolStrip tlsMain;
    private System.Windows.Forms.ToolStripButton tsbNewOrder;
    private System.Windows.Forms.ToolStripButton tsbCustomers;
    private System.Windows.Forms.ToolStripButton tsbCatalog;
    private System.Windows.Forms.ToolStripButton tsbReports;
    private System.Windows.Forms.ToolStripSeparator tssSeparator1;
    private System.Windows.Forms.ToolStripButton tsbRefresh;
    private System.Windows.Forms.ToolStripButton tsbSettings;
    private System.Windows.Forms.ToolStripComboBox cmbLanguage;
    private System.Windows.Forms.ToolStripLabel tslLanguage;
    private System.Windows.Forms.FlowLayoutPanel flpFilters;
    private System.Windows.Forms.Label lblView;
    private System.Windows.Forms.ComboBox cmbView;
    private System.Windows.Forms.DateTimePicker dtpDay;
    private System.Windows.Forms.Label lblQuickFilter;
    private System.Windows.Forms.TextBox txtQuickFilter;
    private System.Windows.Forms.FlowLayoutPanel flpLegend;
    private System.Windows.Forms.Label lblLegendTitle;
    private System.Windows.Forms.Label lblLegendOverdue;
    private System.Windows.Forms.Label lblLegendExpress;
    private System.Windows.Forms.Label lblLegendInProgress;
    private System.Windows.Forms.Label lblLegendSoon;
    private System.Windows.Forms.Label lblLegendNormal;
    private System.Windows.Forms.Label lblLegendDone;
    private System.Windows.Forms.Label lblLegendCancelled;
    private System.Windows.Forms.SplitContainer splMain;
    private System.Windows.Forms.DataGridView dgvOrders;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOrderId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colScheduledStart;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
    private System.Windows.Forms.DataGridViewTextBoxColumn colVehicle;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTechnician;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    private System.Windows.Forms.TableLayoutPanel tlpDetail;
    private System.Windows.Forms.Label lblDetailTitle;
    private System.Windows.Forms.Label lblDetailCustomer;
    private System.Windows.Forms.Label lblDetailCustomerValue;
    private System.Windows.Forms.Label lblDetailVehicle;
    private System.Windows.Forms.Label lblDetailVehicleValue;
    private System.Windows.Forms.Label lblDetailTechnician;
    private System.Windows.Forms.Label lblDetailTechnicianValue;
    private System.Windows.Forms.Label lblDetailSchedule;
    private System.Windows.Forms.Label lblDetailScheduleValue;
    private System.Windows.Forms.Label lblDetailServiceType;
    private System.Windows.Forms.Label lblDetailServiceTypeValue;
    private System.Windows.Forms.Label lblDetailStatus;
    private System.Windows.Forms.Label lblDetailStatusValue;
    private System.Windows.Forms.Label lblDetailDiagnosis;
    private System.Windows.Forms.TextBox txtDetailDiagnosis;
    private System.Windows.Forms.DataGridView dgvDetailLines;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineDescription;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineQuantity;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineTotal;
    private System.Windows.Forms.Label lblDetailTotals;
    private System.Windows.Forms.Label lblDetailTotalsValue;
    private System.Windows.Forms.FlowLayoutPanel flpDetailActions;
    private System.Windows.Forms.Button btnEditOrder;
    private System.Windows.Forms.Button btnStartOrder;
    private System.Windows.Forms.Button btnCompleteOrder;
    private System.Windows.Forms.Button btnCancelOrder;
    private System.Windows.Forms.StatusStrip stsMain;
    private System.Windows.Forms.ToolStripStatusLabel tslStatusBusiness;
    private System.Windows.Forms.ToolStripStatusLabel tslStatusOrders;
    private System.Windows.Forms.ToolStripStatusLabel tslStatusClock;
    private System.Windows.Forms.Timer tmrClock;
    private System.Windows.Forms.ToolTip ttpHelp;
}
