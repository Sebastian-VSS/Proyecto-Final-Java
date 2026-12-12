namespace TallerMecanico.UI.Forms;

/// <summary>Parte de <see cref="SettingsForm"/> generada por el Diseñador de Windows Forms: controles y su distribución.</summary>
partial class SettingsForm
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
        this.tabSettings = new System.Windows.Forms.TabControl();
        this.tabGeneral = new System.Windows.Forms.TabPage();
        this.tlpGeneral = new System.Windows.Forms.TableLayoutPanel();
        this.lblBusinessName = new System.Windows.Forms.Label();
        this.txtBusinessName = new System.Windows.Forms.TextBox();
        this.lblTaxRate = new System.Windows.Forms.Label();
        this.nudTaxRate = new System.Windows.Forms.NumericUpDown();
        this.lblOpeningTime = new System.Windows.Forms.Label();
        this.dtpOpeningTime = new System.Windows.Forms.DateTimePicker();
        this.lblClosingTime = new System.Windows.Forms.Label();
        this.dtpClosingTime = new System.Windows.Forms.DateTimePicker();
        this.lblCurrency = new System.Windows.Forms.Label();
        this.cmbCurrency = new System.Windows.Forms.ComboBox();
        this.lblDefaultLanguage = new System.Windows.Forms.Label();
        this.cmbDefaultLanguage = new System.Windows.Forms.ComboBox();
        this.lblDefaultDuration = new System.Windows.Forms.Label();
        this.nudDefaultDuration = new System.Windows.Forms.NumericUpDown();
        this.tabPricing = new System.Windows.Forms.TabPage();
        this.tlpPricing = new System.Windows.Forms.TableLayoutPanel();
        this.lblExpressSurcharge = new System.Windows.Forms.Label();
        this.nudExpressSurcharge = new System.Windows.Forms.NumericUpDown();
        this.lblAfterHoursSurcharge = new System.Windows.Forms.Label();
        this.nudAfterHoursSurcharge = new System.Windows.Forms.NumericUpDown();
        this.lblMemberDiscount = new System.Windows.Forms.Label();
        this.nudMemberDiscount = new System.Windows.Forms.NumericUpDown();
        this.lblWarrantyLabor = new System.Windows.Forms.Label();
        this.nudWarrantyLabor = new System.Windows.Forms.NumericUpDown();
        this.lblWarrantyParts = new System.Windows.Forms.Label();
        this.nudWarrantyParts = new System.Windows.Forms.NumericUpDown();
        this.lblMaxDiscount = new System.Windows.Forms.Label();
        this.nudMaxDiscount = new System.Windows.Forms.NumericUpDown();
        this.lblVolumeTiers = new System.Windows.Forms.Label();
        this.dgvTiers = new System.Windows.Forms.DataGridView();
        this.colMinQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTierRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tabDatabase = new System.Windows.Forms.TabPage();
        this.tlpDatabase = new System.Windows.Forms.TableLayoutPanel();
        this.lblConnectionString = new System.Windows.Forms.Label();
        this.txtConnectionString = new System.Windows.Forms.TextBox();
        this.btnTestConnection = new System.Windows.Forms.Button();
        this.lblConnectionResult = new System.Windows.Forms.Label();
        this.lblSettingsFile = new System.Windows.Forms.Label();
        this.txtSettingsFilePath = new System.Windows.Forms.TextBox();
        this.flpSettingsButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnCancel = new System.Windows.Forms.Button();
        this.btnSaveSettings = new System.Windows.Forms.Button();
        this.errValidation = new System.Windows.Forms.ErrorProvider(this.components);
        this.ttpHelp = new System.Windows.Forms.ToolTip(this.components);
        this.tabSettings.SuspendLayout();
        this.tabGeneral.SuspendLayout();
        this.tlpGeneral.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudTaxRate)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudDefaultDuration)).BeginInit();
        this.tabPricing.SuspendLayout();
        this.tlpPricing.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudExpressSurcharge)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudAfterHoursSurcharge)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMemberDiscount)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudWarrantyLabor)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudWarrantyParts)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMaxDiscount)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvTiers)).BeginInit();
        this.tabDatabase.SuspendLayout();
        this.tlpDatabase.SuspendLayout();
        this.flpSettingsButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errValidation)).BeginInit();
        this.SuspendLayout();
        //
        // tabSettings
        //
        this.tabSettings.Controls.Add(this.tabGeneral);
        this.tabSettings.Controls.Add(this.tabPricing);
        this.tabSettings.Controls.Add(this.tabDatabase);
        this.tabSettings.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabSettings.Name = "tabSettings";
        this.tabSettings.SelectedIndex = 0;
        this.tabSettings.TabIndex = 0;
        //
        // tabGeneral
        //
        this.tabGeneral.Controls.Add(this.tlpGeneral);
        this.tabGeneral.Name = "tabGeneral";
        this.tabGeneral.Padding = new System.Windows.Forms.Padding(12);
        this.tabGeneral.Text = "Negocio";
        //
        // tlpGeneral
        //
        this.tlpGeneral.ColumnCount = 2;
        this.tlpGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpGeneral.Controls.Add(this.lblBusinessName, 0, 0);
        this.tlpGeneral.Controls.Add(this.txtBusinessName, 1, 0);
        this.tlpGeneral.Controls.Add(this.lblTaxRate, 0, 1);
        this.tlpGeneral.Controls.Add(this.nudTaxRate, 1, 1);
        this.tlpGeneral.Controls.Add(this.lblOpeningTime, 0, 2);
        this.tlpGeneral.Controls.Add(this.dtpOpeningTime, 1, 2);
        this.tlpGeneral.Controls.Add(this.lblClosingTime, 0, 3);
        this.tlpGeneral.Controls.Add(this.dtpClosingTime, 1, 3);
        this.tlpGeneral.Controls.Add(this.lblCurrency, 0, 4);
        this.tlpGeneral.Controls.Add(this.cmbCurrency, 1, 4);
        this.tlpGeneral.Controls.Add(this.lblDefaultLanguage, 0, 5);
        this.tlpGeneral.Controls.Add(this.cmbDefaultLanguage, 1, 5);
        this.tlpGeneral.Controls.Add(this.lblDefaultDuration, 0, 6);
        this.tlpGeneral.Controls.Add(this.nudDefaultDuration, 1, 6);
        this.tlpGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpGeneral.Name = "tlpGeneral";
        this.tlpGeneral.RowCount = 8;
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        //
        // lblBusinessName
        //
        this.lblBusinessName.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblBusinessName.AutoSize = true;
        this.lblBusinessName.Name = "lblBusinessName";
        this.lblBusinessName.Text = "&Nombre comercial:";
        //
        // txtBusinessName
        //
        this.txtBusinessName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtBusinessName.MaxLength = 100;
        this.txtBusinessName.Name = "txtBusinessName";
        this.txtBusinessName.TabIndex = 0;
        //
        // lblTaxRate
        //
        this.lblTaxRate.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTaxRate.AutoSize = true;
        this.lblTaxRate.Name = "lblTaxRate";
        this.lblTaxRate.Text = "&Impuesto (%):";
        //
        // nudTaxRate
        //
        this.nudTaxRate.DecimalPlaces = 2;
        this.nudTaxRate.Name = "nudTaxRate";
        this.nudTaxRate.Size = new System.Drawing.Size(100, 30);
        this.nudTaxRate.TabIndex = 1;
        //
        // lblOpeningTime
        //
        this.lblOpeningTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblOpeningTime.AutoSize = true;
        this.lblOpeningTime.Name = "lblOpeningTime";
        this.lblOpeningTime.Text = "Hora de &apertura:";
        //
        // dtpOpeningTime
        //
        this.dtpOpeningTime.CustomFormat = "HH:mm";
        this.dtpOpeningTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpOpeningTime.Name = "dtpOpeningTime";
        this.dtpOpeningTime.ShowUpDown = true;
        this.dtpOpeningTime.Size = new System.Drawing.Size(100, 30);
        this.dtpOpeningTime.TabIndex = 2;
        //
        // lblClosingTime
        //
        this.lblClosingTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblClosingTime.AutoSize = true;
        this.lblClosingTime.Name = "lblClosingTime";
        this.lblClosingTime.Text = "Hora de &cierre:";
        //
        // dtpClosingTime
        //
        this.dtpClosingTime.CustomFormat = "HH:mm";
        this.dtpClosingTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpClosingTime.Name = "dtpClosingTime";
        this.dtpClosingTime.ShowUpDown = true;
        this.dtpClosingTime.Size = new System.Drawing.Size(100, 30);
        this.dtpClosingTime.TabIndex = 3;
        //
        // lblCurrency
        //
        this.lblCurrency.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblCurrency.AutoSize = true;
        this.lblCurrency.Name = "lblCurrency";
        this.lblCurrency.Text = "&Moneda:";
        //
        // cmbCurrency
        //
        this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCurrency.Items.AddRange(new object[] { "MXN", "USD", "EUR", "CAD" });
        this.cmbCurrency.Name = "cmbCurrency";
        this.cmbCurrency.Size = new System.Drawing.Size(100, 31);
        this.cmbCurrency.TabIndex = 4;
        //
        // lblDefaultLanguage
        //
        this.lblDefaultLanguage.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblDefaultLanguage.AutoSize = true;
        this.lblDefaultLanguage.Name = "lblDefaultLanguage";
        this.lblDefaultLanguage.Text = "Idioma por &defecto:";
        //
        // cmbDefaultLanguage
        //
        this.cmbDefaultLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbDefaultLanguage.Name = "cmbDefaultLanguage";
        this.cmbDefaultLanguage.Size = new System.Drawing.Size(160, 31);
        this.cmbDefaultLanguage.TabIndex = 5;
        //
        // lblDefaultDuration
        //
        this.lblDefaultDuration.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblDefaultDuration.AutoSize = true;
        this.lblDefaultDuration.Name = "lblDefaultDuration";
        this.lblDefaultDuration.Text = "Duración predeterminada (min):";
        //
        // nudDefaultDuration
        //
        this.nudDefaultDuration.Increment = new decimal(new int[] { 15, 0, 0, 0 });
        this.nudDefaultDuration.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
        this.nudDefaultDuration.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
        this.nudDefaultDuration.Name = "nudDefaultDuration";
        this.nudDefaultDuration.Size = new System.Drawing.Size(100, 30);
        this.nudDefaultDuration.TabIndex = 6;
        this.nudDefaultDuration.Value = new decimal(new int[] { 60, 0, 0, 0 });
        //
        // tabPricing
        //
        this.tabPricing.Controls.Add(this.tlpPricing);
        this.tabPricing.Name = "tabPricing";
        this.tabPricing.Padding = new System.Windows.Forms.Padding(12);
        this.tabPricing.Text = "Reglas de cálculo";
        //
        // tlpPricing
        //
        this.tlpPricing.ColumnCount = 2;
        this.tlpPricing.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpPricing.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpPricing.Controls.Add(this.lblExpressSurcharge, 0, 0);
        this.tlpPricing.Controls.Add(this.nudExpressSurcharge, 1, 0);
        this.tlpPricing.Controls.Add(this.lblAfterHoursSurcharge, 0, 1);
        this.tlpPricing.Controls.Add(this.nudAfterHoursSurcharge, 1, 1);
        this.tlpPricing.Controls.Add(this.lblMemberDiscount, 0, 2);
        this.tlpPricing.Controls.Add(this.nudMemberDiscount, 1, 2);
        this.tlpPricing.Controls.Add(this.lblWarrantyLabor, 0, 3);
        this.tlpPricing.Controls.Add(this.nudWarrantyLabor, 1, 3);
        this.tlpPricing.Controls.Add(this.lblWarrantyParts, 0, 4);
        this.tlpPricing.Controls.Add(this.nudWarrantyParts, 1, 4);
        this.tlpPricing.Controls.Add(this.lblMaxDiscount, 0, 5);
        this.tlpPricing.Controls.Add(this.nudMaxDiscount, 1, 5);
        this.tlpPricing.Controls.Add(this.lblVolumeTiers, 0, 6);
        this.tlpPricing.Controls.Add(this.dgvTiers, 0, 7);
        this.tlpPricing.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpPricing.Name = "tlpPricing";
        this.tlpPricing.RowCount = 8;
        this.tlpPricing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpPricing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpPricing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpPricing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpPricing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpPricing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpPricing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpPricing.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        //
        // lblExpressSurcharge
        //
        this.lblExpressSurcharge.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblExpressSurcharge.AutoSize = true;
        this.lblExpressSurcharge.Name = "lblExpressSurcharge";
        this.lblExpressSurcharge.Text = "Recargo servicio express (%):";
        //
        // nudExpressSurcharge
        //
        this.nudExpressSurcharge.DecimalPlaces = 2;
        this.nudExpressSurcharge.Name = "nudExpressSurcharge";
        this.nudExpressSurcharge.Size = new System.Drawing.Size(100, 30);
        this.nudExpressSurcharge.TabIndex = 0;
        //
        // lblAfterHoursSurcharge
        //
        this.lblAfterHoursSurcharge.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblAfterHoursSurcharge.AutoSize = true;
        this.lblAfterHoursSurcharge.Name = "lblAfterHoursSurcharge";
        this.lblAfterHoursSurcharge.Text = "Recargo fuera de horario (%):";
        //
        // nudAfterHoursSurcharge
        //
        this.nudAfterHoursSurcharge.DecimalPlaces = 2;
        this.nudAfterHoursSurcharge.Name = "nudAfterHoursSurcharge";
        this.nudAfterHoursSurcharge.Size = new System.Drawing.Size(100, 30);
        this.nudAfterHoursSurcharge.TabIndex = 1;
        //
        // lblMemberDiscount
        //
        this.lblMemberDiscount.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblMemberDiscount.AutoSize = true;
        this.lblMemberDiscount.Name = "lblMemberDiscount";
        this.lblMemberDiscount.Text = "Descuento por membresía (%):";
        //
        // nudMemberDiscount
        //
        this.nudMemberDiscount.DecimalPlaces = 2;
        this.nudMemberDiscount.Name = "nudMemberDiscount";
        this.nudMemberDiscount.Size = new System.Drawing.Size(100, 30);
        this.nudMemberDiscount.TabIndex = 2;
        //
        // lblWarrantyLabor
        //
        this.lblWarrantyLabor.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblWarrantyLabor.AutoSize = true;
        this.lblWarrantyLabor.Name = "lblWarrantyLabor";
        this.lblWarrantyLabor.Text = "Garantía: cobertura de mano de obra (%):";
        //
        // nudWarrantyLabor
        //
        this.nudWarrantyLabor.DecimalPlaces = 2;
        this.nudWarrantyLabor.Name = "nudWarrantyLabor";
        this.nudWarrantyLabor.Size = new System.Drawing.Size(100, 30);
        this.nudWarrantyLabor.TabIndex = 3;
        //
        // lblWarrantyParts
        //
        this.lblWarrantyParts.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblWarrantyParts.AutoSize = true;
        this.lblWarrantyParts.Name = "lblWarrantyParts";
        this.lblWarrantyParts.Text = "Garantía: cobertura de refacciones (%):";
        //
        // nudWarrantyParts
        //
        this.nudWarrantyParts.DecimalPlaces = 2;
        this.nudWarrantyParts.Name = "nudWarrantyParts";
        this.nudWarrantyParts.Size = new System.Drawing.Size(100, 30);
        this.nudWarrantyParts.TabIndex = 4;
        //
        // lblMaxDiscount
        //
        this.lblMaxDiscount.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblMaxDiscount.AutoSize = true;
        this.lblMaxDiscount.Name = "lblMaxDiscount";
        this.lblMaxDiscount.Text = "Tope de descuento acumulado (%):";
        //
        // nudMaxDiscount
        //
        this.nudMaxDiscount.DecimalPlaces = 2;
        this.nudMaxDiscount.Name = "nudMaxDiscount";
        this.nudMaxDiscount.Size = new System.Drawing.Size(100, 30);
        this.nudMaxDiscount.TabIndex = 5;
        //
        // lblVolumeTiers
        //
        this.lblVolumeTiers.AutoSize = true;
        this.tlpPricing.SetColumnSpan(this.lblVolumeTiers, 2);
        this.lblVolumeTiers.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
        this.lblVolumeTiers.Name = "lblVolumeTiers";
        this.lblVolumeTiers.Text = "Descuentos escalonados por volumen de refacciones:";
        //
        // dgvTiers
        //
        this.dgvTiers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMinQuantity, this.colTierRate });
        this.tlpPricing.SetColumnSpan(this.dgvTiers, 2);
        this.dgvTiers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvTiers.Name = "dgvTiers";
        this.dgvTiers.TabIndex = 6;
        //
        // colMinQuantity
        //
        this.colMinQuantity.HeaderText = "Desde (piezas)";
        this.colMinQuantity.Name = "colMinQuantity";
        this.colMinQuantity.Width = 160;
        //
        // colTierRate
        //
        this.colTierRate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colTierRate.HeaderText = "Descuento (%)";
        this.colTierRate.Name = "colTierRate";
        //
        // tabDatabase
        //
        this.tabDatabase.Controls.Add(this.tlpDatabase);
        this.tabDatabase.Name = "tabDatabase";
        this.tabDatabase.Padding = new System.Windows.Forms.Padding(12);
        this.tabDatabase.Text = "Base de datos";
        //
        // tlpDatabase
        //
        this.tlpDatabase.ColumnCount = 1;
        this.tlpDatabase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpDatabase.Controls.Add(this.lblConnectionString, 0, 0);
        this.tlpDatabase.Controls.Add(this.txtConnectionString, 0, 1);
        this.tlpDatabase.Controls.Add(this.btnTestConnection, 0, 2);
        this.tlpDatabase.Controls.Add(this.lblConnectionResult, 0, 3);
        this.tlpDatabase.Controls.Add(this.lblSettingsFile, 0, 4);
        this.tlpDatabase.Controls.Add(this.txtSettingsFilePath, 0, 5);
        this.tlpDatabase.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpDatabase.Name = "tlpDatabase";
        this.tlpDatabase.RowCount = 7;
        this.tlpDatabase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDatabase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tlpDatabase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDatabase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDatabase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDatabase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpDatabase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        //
        // lblConnectionString
        //
        this.lblConnectionString.AutoSize = true;
        this.lblConnectionString.Name = "lblConnectionString";
        this.lblConnectionString.Text = "Cadena de conexión a SQL Server:";
        //
        // txtConnectionString
        //
        this.txtConnectionString.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtConnectionString.Font = new System.Drawing.Font("Consolas", 10F);
        this.txtConnectionString.Multiline = true;
        this.txtConnectionString.Name = "txtConnectionString";
        this.txtConnectionString.TabIndex = 0;
        //
        // btnTestConnection
        //
        this.btnTestConnection.AutoSize = true;
        this.btnTestConnection.Name = "btnTestConnection";
        this.btnTestConnection.TabIndex = 1;
        this.btnTestConnection.Text = "&Probar conexión";
        this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
        //
        // lblConnectionResult
        //
        this.lblConnectionResult.AutoSize = true;
        this.lblConnectionResult.MaximumSize = new System.Drawing.Size(640, 0);
        this.lblConnectionResult.Name = "lblConnectionResult";
        //
        // lblSettingsFile
        //
        this.lblSettingsFile.AutoSize = true;
        this.lblSettingsFile.Margin = new System.Windows.Forms.Padding(3, 16, 3, 3);
        this.lblSettingsFile.Name = "lblSettingsFile";
        this.lblSettingsFile.Text = "Archivo de configuración:";
        //
        // txtSettingsFilePath
        //
        this.txtSettingsFilePath.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtSettingsFilePath.Name = "txtSettingsFilePath";
        this.txtSettingsFilePath.ReadOnly = true;
        this.txtSettingsFilePath.TabStop = false;
        //
        // flpSettingsButtons
        //
        this.flpSettingsButtons.AutoSize = true;
        this.flpSettingsButtons.Controls.Add(this.btnCancel);
        this.flpSettingsButtons.Controls.Add(this.btnSaveSettings);
        this.flpSettingsButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.flpSettingsButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpSettingsButtons.Name = "flpSettingsButtons";
        this.flpSettingsButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.flpSettingsButtons.TabIndex = 1;
        //
        // btnCancel
        //
        this.btnCancel.AutoSize = true;
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.TabIndex = 1;
        this.btnCancel.Text = "Cancelar";
        //
        // btnSaveSettings
        //
        this.btnSaveSettings.AutoSize = true;
        this.btnSaveSettings.Name = "btnSaveSettings";
        this.btnSaveSettings.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnSaveSettings.TabIndex = 0;
        this.btnSaveSettings.Text = "&Guardar en appsettings.json";
        this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
        //
        // errValidation
        //
        this.errValidation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errValidation.ContainerControl = this;
        //
        // SettingsForm
        //
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(720, 600);
        this.Controls.Add(this.tabSettings);
        this.Controls.Add(this.flpSettingsButtons);
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.MinimumSize = new System.Drawing.Size(640, 560);
        this.Name = "SettingsForm";
        this.Padding = new System.Windows.Forms.Padding(10);
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Configuración";
        this.Load += new System.EventHandler(this.SettingsForm_Load);
        this.tabSettings.ResumeLayout(false);
        this.tabGeneral.ResumeLayout(false);
        this.tlpGeneral.ResumeLayout(false);
        this.tlpGeneral.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudTaxRate)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudDefaultDuration)).EndInit();
        this.tabPricing.ResumeLayout(false);
        this.tlpPricing.ResumeLayout(false);
        this.tlpPricing.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudExpressSurcharge)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudAfterHoursSurcharge)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMemberDiscount)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudWarrantyLabor)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudWarrantyParts)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMaxDiscount)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvTiers)).EndInit();
        this.tabDatabase.ResumeLayout(false);
        this.tlpDatabase.ResumeLayout(false);
        this.tlpDatabase.PerformLayout();
        this.flpSettingsButtons.ResumeLayout(false);
        this.flpSettingsButtons.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errValidation)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TabControl tabSettings;
    private System.Windows.Forms.TabPage tabGeneral;
    private System.Windows.Forms.TableLayoutPanel tlpGeneral;
    private System.Windows.Forms.Label lblBusinessName;
    private System.Windows.Forms.TextBox txtBusinessName;
    private System.Windows.Forms.Label lblTaxRate;
    private System.Windows.Forms.NumericUpDown nudTaxRate;
    private System.Windows.Forms.Label lblOpeningTime;
    private System.Windows.Forms.DateTimePicker dtpOpeningTime;
    private System.Windows.Forms.Label lblClosingTime;
    private System.Windows.Forms.DateTimePicker dtpClosingTime;
    private System.Windows.Forms.Label lblCurrency;
    private System.Windows.Forms.ComboBox cmbCurrency;
    private System.Windows.Forms.Label lblDefaultLanguage;
    private System.Windows.Forms.ComboBox cmbDefaultLanguage;
    private System.Windows.Forms.Label lblDefaultDuration;
    private System.Windows.Forms.NumericUpDown nudDefaultDuration;
    private System.Windows.Forms.TabPage tabPricing;
    private System.Windows.Forms.TableLayoutPanel tlpPricing;
    private System.Windows.Forms.Label lblExpressSurcharge;
    private System.Windows.Forms.NumericUpDown nudExpressSurcharge;
    private System.Windows.Forms.Label lblAfterHoursSurcharge;
    private System.Windows.Forms.NumericUpDown nudAfterHoursSurcharge;
    private System.Windows.Forms.Label lblMemberDiscount;
    private System.Windows.Forms.NumericUpDown nudMemberDiscount;
    private System.Windows.Forms.Label lblWarrantyLabor;
    private System.Windows.Forms.NumericUpDown nudWarrantyLabor;
    private System.Windows.Forms.Label lblWarrantyParts;
    private System.Windows.Forms.NumericUpDown nudWarrantyParts;
    private System.Windows.Forms.Label lblMaxDiscount;
    private System.Windows.Forms.NumericUpDown nudMaxDiscount;
    private System.Windows.Forms.Label lblVolumeTiers;
    private System.Windows.Forms.DataGridView dgvTiers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMinQuantity;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTierRate;
    private System.Windows.Forms.TabPage tabDatabase;
    private System.Windows.Forms.TableLayoutPanel tlpDatabase;
    private System.Windows.Forms.Label lblConnectionString;
    private System.Windows.Forms.TextBox txtConnectionString;
    private System.Windows.Forms.Button btnTestConnection;
    private System.Windows.Forms.Label lblConnectionResult;
    private System.Windows.Forms.Label lblSettingsFile;
    private System.Windows.Forms.TextBox txtSettingsFilePath;
    private System.Windows.Forms.FlowLayoutPanel flpSettingsButtons;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnSaveSettings;
    private System.Windows.Forms.ErrorProvider errValidation;
    private System.Windows.Forms.ToolTip ttpHelp;
}
