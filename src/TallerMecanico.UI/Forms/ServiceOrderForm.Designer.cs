namespace TallerMecanico.UI.Forms;

/// <summary>Parte de <see cref="ServiceOrderForm"/> generada por el Diseñador de Windows Forms: controles y su distribución.</summary>
partial class ServiceOrderForm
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
        this.grpGeneral = new System.Windows.Forms.GroupBox();
        this.tlpGeneral = new System.Windows.Forms.TableLayoutPanel();
        this.lblCustomer = new System.Windows.Forms.Label();
        this.cmbCustomer = new System.Windows.Forms.ComboBox();
        this.lblVehicle = new System.Windows.Forms.Label();
        this.cmbVehicle = new System.Windows.Forms.ComboBox();
        this.lblTechnician = new System.Windows.Forms.Label();
        this.cmbTechnician = new System.Windows.Forms.ComboBox();
        this.lblServiceType = new System.Windows.Forms.Label();
        this.cmbServiceType = new System.Windows.Forms.ComboBox();
        this.lblDate = new System.Windows.Forms.Label();
        this.dtpDate = new System.Windows.Forms.DateTimePicker();
        this.lblStartTime = new System.Windows.Forms.Label();
        this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
        this.lblDuration = new System.Windows.Forms.Label();
        this.nudDuration = new System.Windows.Forms.NumericUpDown();
        this.lblEndTime = new System.Windows.Forms.Label();
        this.lblEndTimeValue = new System.Windows.Forms.Label();
        this.lblStatus = new System.Windows.Forms.Label();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.lblAvailability = new System.Windows.Forms.Label();
        this.lblDiagnosis = new System.Windows.Forms.Label();
        this.txtDiagnosis = new System.Windows.Forms.TextBox();
        this.grpLines = new System.Windows.Forms.GroupBox();
        this.dgvLines = new System.Windows.Forms.DataGridView();
        this.colLineCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLineDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLineType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLineQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLineUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.flpAddLine = new System.Windows.Forms.FlowLayoutPanel();
        this.lblCatalogItem = new System.Windows.Forms.Label();
        this.cmbCatalogItem = new System.Windows.Forms.ComboBox();
        this.lblQuantity = new System.Windows.Forms.Label();
        this.nudQuantity = new System.Windows.Forms.NumericUpDown();
        this.btnAddLine = new System.Windows.Forms.Button();
        this.btnRemoveLine = new System.Windows.Forms.Button();
        this.grpTotals = new System.Windows.Forms.GroupBox();
        this.tlpTotals = new System.Windows.Forms.TableLayoutPanel();
        this.lblSubtotal = new System.Windows.Forms.Label();
        this.lblSubtotalValue = new System.Windows.Forms.Label();
        this.lblDiscount = new System.Windows.Forms.Label();
        this.lblDiscountValue = new System.Windows.Forms.Label();
        this.lblSurcharge = new System.Windows.Forms.Label();
        this.lblSurchargeValue = new System.Windows.Forms.Label();
        this.lblTax = new System.Windows.Forms.Label();
        this.lblTaxValue = new System.Windows.Forms.Label();
        this.lblTotal = new System.Windows.Forms.Label();
        this.lblTotalValue = new System.Windows.Forms.Label();
        this.lblAppliedRules = new System.Windows.Forms.Label();
        this.lstAdjustments = new System.Windows.Forms.ListBox();
        this.flpOrderButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnClose = new System.Windows.Forms.Button();
        this.btnSaveOrder = new System.Windows.Forms.Button();
        this.errValidation = new System.Windows.Forms.ErrorProvider(this.components);
        this.ttpHelp = new System.Windows.Forms.ToolTip(this.components);
        this.tmrAvailability = new System.Windows.Forms.Timer(this.components);
        this.grpGeneral.SuspendLayout();
        this.tlpGeneral.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).BeginInit();
        this.grpLines.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
        this.flpAddLine.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
        this.grpTotals.SuspendLayout();
        this.tlpTotals.SuspendLayout();
        this.flpOrderButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errValidation)).BeginInit();
        this.SuspendLayout();
        //
        // grpGeneral
        //
        this.grpGeneral.AutoSize = true;
        this.grpGeneral.Controls.Add(this.tlpGeneral);
        this.grpGeneral.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpGeneral.Name = "grpGeneral";
        this.grpGeneral.Padding = new System.Windows.Forms.Padding(10);
        this.grpGeneral.TabIndex = 0;
        this.grpGeneral.TabStop = false;
        this.grpGeneral.Text = "Datos de la orden";
        //
        // tlpGeneral
        //
        this.tlpGeneral.AutoSize = true;
        this.tlpGeneral.ColumnCount = 4;
        this.tlpGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpGeneral.Controls.Add(this.lblCustomer, 0, 0);
        this.tlpGeneral.Controls.Add(this.cmbCustomer, 1, 0);
        this.tlpGeneral.Controls.Add(this.lblVehicle, 2, 0);
        this.tlpGeneral.Controls.Add(this.cmbVehicle, 3, 0);
        this.tlpGeneral.Controls.Add(this.lblTechnician, 0, 1);
        this.tlpGeneral.Controls.Add(this.cmbTechnician, 1, 1);
        this.tlpGeneral.Controls.Add(this.lblServiceType, 2, 1);
        this.tlpGeneral.Controls.Add(this.cmbServiceType, 3, 1);
        this.tlpGeneral.Controls.Add(this.lblDate, 0, 2);
        this.tlpGeneral.Controls.Add(this.dtpDate, 1, 2);
        this.tlpGeneral.Controls.Add(this.lblStartTime, 2, 2);
        this.tlpGeneral.Controls.Add(this.dtpStartTime, 3, 2);
        this.tlpGeneral.Controls.Add(this.lblDuration, 0, 3);
        this.tlpGeneral.Controls.Add(this.nudDuration, 1, 3);
        this.tlpGeneral.Controls.Add(this.lblEndTime, 2, 3);
        this.tlpGeneral.Controls.Add(this.lblEndTimeValue, 3, 3);
        this.tlpGeneral.Controls.Add(this.lblStatus, 0, 4);
        this.tlpGeneral.Controls.Add(this.cmbStatus, 1, 4);
        this.tlpGeneral.Controls.Add(this.lblAvailability, 2, 4);
        this.tlpGeneral.Controls.Add(this.lblDiagnosis, 0, 5);
        this.tlpGeneral.Controls.Add(this.txtDiagnosis, 1, 5);
        this.tlpGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpGeneral.Name = "tlpGeneral";
        this.tlpGeneral.RowCount = 6;
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
        this.tlpGeneral.TabIndex = 0;
        //
        // lblCustomer
        //
        this.lblCustomer.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblCustomer.AutoSize = true;
        this.lblCustomer.Name = "lblCustomer";
        this.lblCustomer.Text = "&Cliente:";
        //
        // cmbCustomer
        //
        this.cmbCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
        this.cmbCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        this.cmbCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbCustomer.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
        this.cmbCustomer.Name = "cmbCustomer";
        this.cmbCustomer.TabIndex = 0;
        this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
        //
        // lblVehicle
        //
        this.lblVehicle.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblVehicle.AutoSize = true;
        this.lblVehicle.Name = "lblVehicle";
        this.lblVehicle.Text = "&Vehículo:";
        //
        // cmbVehicle
        //
        this.cmbVehicle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbVehicle.Name = "cmbVehicle";
        this.cmbVehicle.TabIndex = 1;
        this.cmbVehicle.SelectedIndexChanged += new System.EventHandler(this.OrderField_Changed);
        //
        // lblTechnician
        //
        this.lblTechnician.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTechnician.AutoSize = true;
        this.lblTechnician.Name = "lblTechnician";
        this.lblTechnician.Text = "&Técnico:";
        //
        // cmbTechnician
        //
        this.cmbTechnician.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTechnician.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
        this.cmbTechnician.Name = "cmbTechnician";
        this.cmbTechnician.TabIndex = 2;
        this.cmbTechnician.SelectedIndexChanged += new System.EventHandler(this.ScheduleField_Changed);
        //
        // lblServiceType
        //
        this.lblServiceType.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblServiceType.AutoSize = true;
        this.lblServiceType.Name = "lblServiceType";
        this.lblServiceType.Text = "Tipo de &servicio:";
        //
        // cmbServiceType
        //
        this.cmbServiceType.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbServiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbServiceType.Name = "cmbServiceType";
        this.cmbServiceType.TabIndex = 3;
        this.cmbServiceType.SelectedIndexChanged += new System.EventHandler(this.ScheduleField_Changed);
        //
        // lblDate
        //
        this.lblDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblDate.AutoSize = true;
        this.lblDate.Name = "lblDate";
        this.lblDate.Text = "&Fecha:";
        //
        // dtpDate
        //
        this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
        this.dtpDate.Name = "dtpDate";
        this.dtpDate.Size = new System.Drawing.Size(300, 30);
        this.dtpDate.TabIndex = 4;
        this.dtpDate.ValueChanged += new System.EventHandler(this.ScheduleField_Changed);
        //
        // lblStartTime
        //
        this.lblStartTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblStartTime.AutoSize = true;
        this.lblStartTime.Name = "lblStartTime";
        this.lblStartTime.Text = "&Hora de inicio:";
        //
        // dtpStartTime
        //
        this.dtpStartTime.CustomFormat = "HH:mm";
        this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpStartTime.Name = "dtpStartTime";
        this.dtpStartTime.ShowUpDown = true;
        this.dtpStartTime.Size = new System.Drawing.Size(100, 30);
        this.dtpStartTime.TabIndex = 5;
        this.dtpStartTime.ValueChanged += new System.EventHandler(this.ScheduleField_Changed);
        //
        // lblDuration
        //
        this.lblDuration.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblDuration.AutoSize = true;
        this.lblDuration.Name = "lblDuration";
        this.lblDuration.Text = "&Duración (min):";
        //
        // nudDuration
        //
        this.nudDuration.Increment = new decimal(new int[] { 15, 0, 0, 0 });
        this.nudDuration.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
        this.nudDuration.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
        this.nudDuration.Name = "nudDuration";
        this.nudDuration.Size = new System.Drawing.Size(100, 30);
        this.nudDuration.TabIndex = 6;
        this.nudDuration.Value = new decimal(new int[] { 60, 0, 0, 0 });
        this.nudDuration.ValueChanged += new System.EventHandler(this.ScheduleField_Changed);
        //
        // lblEndTime
        //
        this.lblEndTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblEndTime.AutoSize = true;
        this.lblEndTime.Name = "lblEndTime";
        this.lblEndTime.Text = "Termina:";
        //
        // lblEndTimeValue
        //
        this.lblEndTimeValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblEndTimeValue.AutoSize = true;
        this.lblEndTimeValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblEndTimeValue.Name = "lblEndTimeValue";
        //
        // lblStatus
        //
        this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblStatus.AutoSize = true;
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Text = "&Estatus:";
        //
        // cmbStatus
        //
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new System.Drawing.Size(200, 31);
        this.cmbStatus.TabIndex = 7;
        this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.ScheduleField_Changed);
        //
        // lblAvailability
        //
        this.lblAvailability.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblAvailability.AutoSize = true;
        this.tlpGeneral.SetColumnSpan(this.lblAvailability, 2);
        this.lblAvailability.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblAvailability.Name = "lblAvailability";
        //
        // lblDiagnosis
        //
        this.lblDiagnosis.AutoSize = true;
        this.lblDiagnosis.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
        this.lblDiagnosis.Name = "lblDiagnosis";
        this.lblDiagnosis.Text = "Dia&gnóstico:";
        //
        // txtDiagnosis
        //
        this.tlpGeneral.SetColumnSpan(this.txtDiagnosis, 3);
        this.txtDiagnosis.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtDiagnosis.MaxLength = 1000;
        this.txtDiagnosis.Multiline = true;
        this.txtDiagnosis.Name = "txtDiagnosis";
        this.txtDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDiagnosis.TabIndex = 8;
        this.txtDiagnosis.TextChanged += new System.EventHandler(this.OrderField_Changed);
        //
        // grpLines
        //
        this.grpLines.Controls.Add(this.dgvLines);
        this.grpLines.Controls.Add(this.flpAddLine);
        this.grpLines.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpLines.Name = "grpLines";
        this.grpLines.Padding = new System.Windows.Forms.Padding(10);
        this.grpLines.TabIndex = 1;
        this.grpLines.TabStop = false;
        this.grpLines.Text = "Servicios y refacciones aplicados";
        //
        // dgvLines
        //
        this.dgvLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colLineCode, this.colLineDescription, this.colLineType, this.colLineQuantity, this.colLineUnitPrice, this.colLineTotal });
        this.dgvLines.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvLines.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystrokeOrF2;
        this.dgvLines.Name = "dgvLines";
        this.dgvLines.TabIndex = 1;
        this.dgvLines.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLines_CellEndEdit);
        this.dgvLines.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLines_CellFormatting);
        this.dgvLines.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvLines_CellValidating);
        this.dgvLines.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvLines_DataError);
        this.dgvLines.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvLines_KeyDown);
        //
        // colLineCode
        //
        this.colLineCode.DataPropertyName = "Code";
        this.colLineCode.HeaderText = "Código";
        this.colLineCode.Name = "colLineCode";
        this.colLineCode.ReadOnly = true;
        this.colLineCode.Width = 100;
        //
        // colLineDescription
        //
        this.colLineDescription.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colLineDescription.DataPropertyName = "Description";
        this.colLineDescription.HeaderText = "Concepto";
        this.colLineDescription.Name = "colLineDescription";
        this.colLineDescription.ReadOnly = true;
        //
        // colLineType
        //
        this.colLineType.DataPropertyName = "ItemType";
        this.colLineType.HeaderText = "Tipo";
        this.colLineType.Name = "colLineType";
        this.colLineType.ReadOnly = true;
        this.colLineType.Width = 110;
        //
        // colLineQuantity
        //
        this.colLineQuantity.DataPropertyName = "Quantity";
        this.colLineQuantity.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colLineQuantity.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 252, 230);
        this.colLineQuantity.DefaultCellStyle.Format = "0.##";
        this.colLineQuantity.HeaderText = "Cant.";
        this.colLineQuantity.Name = "colLineQuantity";
        this.colLineQuantity.Width = 80;
        //
        // colLineUnitPrice
        //
        this.colLineUnitPrice.DataPropertyName = "UnitPrice";
        this.colLineUnitPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colLineUnitPrice.HeaderText = "Precio unitario";
        this.colLineUnitPrice.Name = "colLineUnitPrice";
        this.colLineUnitPrice.ReadOnly = true;
        this.colLineUnitPrice.Width = 130;
        //
        // colLineTotal
        //
        this.colLineTotal.DataPropertyName = "LineTotal";
        this.colLineTotal.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colLineTotal.HeaderText = "Importe";
        this.colLineTotal.Name = "colLineTotal";
        this.colLineTotal.ReadOnly = true;
        this.colLineTotal.Width = 130;
        //
        // flpAddLine
        //
        this.flpAddLine.AutoSize = true;
        this.flpAddLine.Controls.Add(this.lblCatalogItem);
        this.flpAddLine.Controls.Add(this.cmbCatalogItem);
        this.flpAddLine.Controls.Add(this.lblQuantity);
        this.flpAddLine.Controls.Add(this.nudQuantity);
        this.flpAddLine.Controls.Add(this.btnAddLine);
        this.flpAddLine.Controls.Add(this.btnRemoveLine);
        this.flpAddLine.Dock = System.Windows.Forms.DockStyle.Top;
        this.flpAddLine.Name = "flpAddLine";
        this.flpAddLine.TabIndex = 0;
        //
        // lblCatalogItem
        //
        this.lblCatalogItem.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblCatalogItem.AutoSize = true;
        this.lblCatalogItem.Name = "lblCatalogItem";
        this.lblCatalogItem.Text = "Conce&pto:";
        //
        // cmbCatalogItem
        //
        this.cmbCatalogItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
        this.cmbCatalogItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        this.cmbCatalogItem.Name = "cmbCatalogItem";
        this.cmbCatalogItem.Size = new System.Drawing.Size(420, 31);
        this.cmbCatalogItem.TabIndex = 0;
        this.cmbCatalogItem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AddLineInput_KeyDown);
        //
        // lblQuantity
        //
        this.lblQuantity.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblQuantity.AutoSize = true;
        this.lblQuantity.Name = "lblQuantity";
        this.lblQuantity.Text = "Ca&ntidad:";
        //
        // nudQuantity
        //
        this.nudQuantity.DecimalPlaces = 2;
        this.nudQuantity.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
        this.nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        this.nudQuantity.Name = "nudQuantity";
        this.nudQuantity.Size = new System.Drawing.Size(90, 30);
        this.nudQuantity.TabIndex = 1;
        this.nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudQuantity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AddLineInput_KeyDown);
        //
        // btnAddLine
        //
        this.btnAddLine.AutoSize = true;
        this.btnAddLine.Name = "btnAddLine";
        this.btnAddLine.TabIndex = 2;
        this.btnAddLine.Text = "&Agregar";
        this.btnAddLine.Click += new System.EventHandler(this.btnAddLine_Click);
        //
        // btnRemoveLine
        //
        this.btnRemoveLine.AutoSize = true;
        this.btnRemoveLine.Name = "btnRemoveLine";
        this.btnRemoveLine.TabIndex = 3;
        this.btnRemoveLine.Text = "&Quitar";
        this.btnRemoveLine.Click += new System.EventHandler(this.btnRemoveLine_Click);
        //
        // grpTotals
        //
        this.grpTotals.Controls.Add(this.tlpTotals);
        this.grpTotals.Dock = System.Windows.Forms.DockStyle.Right;
        this.grpTotals.Name = "grpTotals";
        this.grpTotals.Padding = new System.Windows.Forms.Padding(10);
        this.grpTotals.Size = new System.Drawing.Size(380, 400);
        this.grpTotals.TabIndex = 2;
        this.grpTotals.TabStop = false;
        this.grpTotals.Text = "Cálculo del costo";
        //
        // tlpTotals
        //
        this.tlpTotals.ColumnCount = 2;
        this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tlpTotals.Controls.Add(this.lblSubtotal, 0, 0);
        this.tlpTotals.Controls.Add(this.lblSubtotalValue, 1, 0);
        this.tlpTotals.Controls.Add(this.lblDiscount, 0, 1);
        this.tlpTotals.Controls.Add(this.lblDiscountValue, 1, 1);
        this.tlpTotals.Controls.Add(this.lblSurcharge, 0, 2);
        this.tlpTotals.Controls.Add(this.lblSurchargeValue, 1, 2);
        this.tlpTotals.Controls.Add(this.lblTax, 0, 3);
        this.tlpTotals.Controls.Add(this.lblTaxValue, 1, 3);
        this.tlpTotals.Controls.Add(this.lblTotal, 0, 4);
        this.tlpTotals.Controls.Add(this.lblTotalValue, 1, 4);
        this.tlpTotals.Controls.Add(this.lblAppliedRules, 0, 5);
        this.tlpTotals.Controls.Add(this.lstAdjustments, 0, 6);
        this.tlpTotals.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpTotals.Name = "tlpTotals";
        this.tlpTotals.RowCount = 7;
        this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpTotals.TabIndex = 0;
        //
        // lblSubtotal
        //
        this.lblSubtotal.AutoSize = true;
        this.lblSubtotal.Name = "lblSubtotal";
        this.lblSubtotal.Text = "Subtotal:";
        //
        // lblSubtotalValue
        //
        this.lblSubtotalValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblSubtotalValue.AutoSize = true;
        this.lblSubtotalValue.Name = "lblSubtotalValue";
        //
        // lblDiscount
        //
        this.lblDiscount.AutoSize = true;
        this.lblDiscount.Name = "lblDiscount";
        this.lblDiscount.Text = "Descuentos:";
        //
        // lblDiscountValue
        //
        this.lblDiscountValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblDiscountValue.AutoSize = true;
        this.lblDiscountValue.ForeColor = System.Drawing.Color.FromArgb(25, 135, 84);
        this.lblDiscountValue.Name = "lblDiscountValue";
        //
        // lblSurcharge
        //
        this.lblSurcharge.AutoSize = true;
        this.lblSurcharge.Name = "lblSurcharge";
        this.lblSurcharge.Text = "Recargos:";
        //
        // lblSurchargeValue
        //
        this.lblSurchargeValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblSurchargeValue.AutoSize = true;
        this.lblSurchargeValue.ForeColor = System.Drawing.Color.FromArgb(176, 42, 55);
        this.lblSurchargeValue.Name = "lblSurchargeValue";
        //
        // lblTax
        //
        this.lblTax.AutoSize = true;
        this.lblTax.Name = "lblTax";
        this.lblTax.Text = "Impuestos:";
        //
        // lblTaxValue
        //
        this.lblTaxValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblTaxValue.AutoSize = true;
        this.lblTaxValue.Name = "lblTaxValue";
        //
        // lblTotal
        //
        this.lblTotal.AutoSize = true;
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblTotal.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Text = "TOTAL:";
        //
        // lblTotalValue
        //
        this.lblTotalValue.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblTotalValue.AutoSize = true;
        this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
        this.lblTotalValue.Name = "lblTotalValue";
        //
        // lblAppliedRules
        //
        this.lblAppliedRules.AutoSize = true;
        this.tlpTotals.SetColumnSpan(this.lblAppliedRules, 2);
        this.lblAppliedRules.Name = "lblAppliedRules";
        this.lblAppliedRules.Text = "Reglas aplicadas:";
        //
        // lstAdjustments
        //
        this.tlpTotals.SetColumnSpan(this.lstAdjustments, 2);
        this.lstAdjustments.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstAdjustments.IntegralHeight = false;
        this.lstAdjustments.Name = "lstAdjustments";
        this.lstAdjustments.TabStop = false;
        //
        // flpOrderButtons
        //
        this.flpOrderButtons.AutoSize = true;
        this.flpOrderButtons.Controls.Add(this.btnClose);
        this.flpOrderButtons.Controls.Add(this.btnSaveOrder);
        this.flpOrderButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.flpOrderButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpOrderButtons.Name = "flpOrderButtons";
        this.flpOrderButtons.Padding = new System.Windows.Forms.Padding(8);
        this.flpOrderButtons.TabIndex = 3;
        //
        // btnClose
        //
        this.btnClose.AutoSize = true;
        this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnClose.Name = "btnClose";
        this.btnClose.TabIndex = 1;
        this.btnClose.Text = "Cerrar";
        //
        // btnSaveOrder
        //
        this.btnSaveOrder.AutoSize = true;
        this.btnSaveOrder.Name = "btnSaveOrder";
        this.btnSaveOrder.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
        this.btnSaveOrder.TabIndex = 0;
        this.btnSaveOrder.Text = "&Guardar orden";
        this.btnSaveOrder.Click += new System.EventHandler(this.btnSaveOrder_Click);
        //
        // errValidation
        //
        this.errValidation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errValidation.ContainerControl = this;
        //
        // tmrAvailability
        //
        this.tmrAvailability.Interval = 400;
        this.tmrAvailability.Tick += new System.EventHandler(this.tmrAvailability_Tick);
        //
        // ServiceOrderForm
        //
        this.CancelButton = this.btnClose;
        this.ClientSize = new System.Drawing.Size(1240, 780);
        this.Controls.Add(this.grpLines);
        this.Controls.Add(this.grpTotals);
        this.Controls.Add(this.grpGeneral);
        this.Controls.Add(this.flpOrderButtons);
        this.MinimizeBox = false;
        this.MinimumSize = new System.Drawing.Size(1100, 700);
        this.Name = "ServiceOrderForm";
        this.Padding = new System.Windows.Forms.Padding(8);
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Orden de servicio";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ServiceOrderForm_FormClosing);
        this.Load += new System.EventHandler(this.ServiceOrderForm_Load);
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ServiceOrderForm_KeyDown);
        this.grpGeneral.ResumeLayout(false);
        this.grpGeneral.PerformLayout();
        this.tlpGeneral.ResumeLayout(false);
        this.tlpGeneral.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).EndInit();
        this.grpLines.ResumeLayout(false);
        this.grpLines.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).EndInit();
        this.flpAddLine.ResumeLayout(false);
        this.flpAddLine.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
        this.grpTotals.ResumeLayout(false);
        this.tlpTotals.ResumeLayout(false);
        this.tlpTotals.PerformLayout();
        this.flpOrderButtons.ResumeLayout(false);
        this.flpOrderButtons.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errValidation)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpGeneral;
    private System.Windows.Forms.TableLayoutPanel tlpGeneral;
    private System.Windows.Forms.Label lblCustomer;
    private System.Windows.Forms.ComboBox cmbCustomer;
    private System.Windows.Forms.Label lblVehicle;
    private System.Windows.Forms.ComboBox cmbVehicle;
    private System.Windows.Forms.Label lblTechnician;
    private System.Windows.Forms.ComboBox cmbTechnician;
    private System.Windows.Forms.Label lblServiceType;
    private System.Windows.Forms.ComboBox cmbServiceType;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Label lblStartTime;
    private System.Windows.Forms.DateTimePicker dtpStartTime;
    private System.Windows.Forms.Label lblDuration;
    private System.Windows.Forms.NumericUpDown nudDuration;
    private System.Windows.Forms.Label lblEndTime;
    private System.Windows.Forms.Label lblEndTimeValue;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.Label lblAvailability;
    private System.Windows.Forms.Label lblDiagnosis;
    private System.Windows.Forms.TextBox txtDiagnosis;
    private System.Windows.Forms.GroupBox grpLines;
    private System.Windows.Forms.DataGridView dgvLines;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineDescription;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineQuantity;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineUnitPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineTotal;
    private System.Windows.Forms.FlowLayoutPanel flpAddLine;
    private System.Windows.Forms.Label lblCatalogItem;
    private System.Windows.Forms.ComboBox cmbCatalogItem;
    private System.Windows.Forms.Label lblQuantity;
    private System.Windows.Forms.NumericUpDown nudQuantity;
    private System.Windows.Forms.Button btnAddLine;
    private System.Windows.Forms.Button btnRemoveLine;
    private System.Windows.Forms.GroupBox grpTotals;
    private System.Windows.Forms.TableLayoutPanel tlpTotals;
    private System.Windows.Forms.Label lblSubtotal;
    private System.Windows.Forms.Label lblSubtotalValue;
    private System.Windows.Forms.Label lblDiscount;
    private System.Windows.Forms.Label lblDiscountValue;
    private System.Windows.Forms.Label lblSurcharge;
    private System.Windows.Forms.Label lblSurchargeValue;
    private System.Windows.Forms.Label lblTax;
    private System.Windows.Forms.Label lblTaxValue;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Label lblTotalValue;
    private System.Windows.Forms.Label lblAppliedRules;
    private System.Windows.Forms.ListBox lstAdjustments;
    private System.Windows.Forms.FlowLayoutPanel flpOrderButtons;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnSaveOrder;
    private System.Windows.Forms.ErrorProvider errValidation;
    private System.Windows.Forms.ToolTip ttpHelp;
    private System.Windows.Forms.Timer tmrAvailability;
}
