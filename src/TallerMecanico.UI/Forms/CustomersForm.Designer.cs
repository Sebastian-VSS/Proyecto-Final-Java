namespace TallerMecanico.UI.Forms;

/// <summary>Parte de <see cref="CustomersForm"/> generada por el Diseñador de Windows Forms: controles y su distribución.</summary>
partial class CustomersForm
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
        this.splCustomers = new System.Windows.Forms.SplitContainer();
        this.dgvCustomers = new System.Windows.Forms.DataGridView();
        this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colIsMember = new System.Windows.Forms.DataGridViewCheckBoxColumn();
        this.colVehicleCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colIsActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
        this.flpSearch = new System.Windows.Forms.FlowLayoutPanel();
        this.lblSearch = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.chkIncludeInactive = new System.Windows.Forms.CheckBox();
        this.btnNewCustomer = new System.Windows.Forms.Button();
        this.tlpRight = new System.Windows.Forms.TableLayoutPanel();
        this.grpCustomer = new System.Windows.Forms.GroupBox();
        this.tlpCustomerFields = new System.Windows.Forms.TableLayoutPanel();
        this.lblFullName = new System.Windows.Forms.Label();
        this.txtFullName = new System.Windows.Forms.TextBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this.txtPhone = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblAddress = new System.Windows.Forms.Label();
        this.txtAddress = new System.Windows.Forms.TextBox();
        this.chkIsMember = new System.Windows.Forms.CheckBox();
        this.flpCustomerActions = new System.Windows.Forms.FlowLayoutPanel();
        this.btnSaveCustomer = new System.Windows.Forms.Button();
        this.btnCancelEdit = new System.Windows.Forms.Button();
        this.btnDeactivateCustomer = new System.Windows.Forms.Button();
        this.grpVehicles = new System.Windows.Forms.GroupBox();
        this.dgvVehicles = new System.Windows.Forms.DataGridView();
        this.colPlate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colMake = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.flpVehicleActions = new System.Windows.Forms.FlowLayoutPanel();
        this.btnAddVehicle = new System.Windows.Forms.Button();
        this.btnEditVehicle = new System.Windows.Forms.Button();
        this.btnDeactivateVehicle = new System.Windows.Forms.Button();
        this.errValidation = new System.Windows.Forms.ErrorProvider(this.components);
        this.ttpHelp = new System.Windows.Forms.ToolTip(this.components);
        this.tmrSearch = new System.Windows.Forms.Timer(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.splCustomers)).BeginInit();
        this.splCustomers.Panel1.SuspendLayout();
        this.splCustomers.Panel2.SuspendLayout();
        this.splCustomers.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
        this.flpSearch.SuspendLayout();
        this.tlpRight.SuspendLayout();
        this.grpCustomer.SuspendLayout();
        this.tlpCustomerFields.SuspendLayout();
        this.flpCustomerActions.SuspendLayout();
        this.grpVehicles.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).BeginInit();
        this.flpVehicleActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errValidation)).BeginInit();
        this.SuspendLayout();
        //
        // splCustomers
        //
        this.splCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splCustomers.Name = "splCustomers";
        this.splCustomers.Panel1.Controls.Add(this.dgvCustomers);
        this.splCustomers.Panel1.Controls.Add(this.flpSearch);
        this.splCustomers.Panel1.Padding = new System.Windows.Forms.Padding(8);
        this.splCustomers.Panel2.Controls.Add(this.tlpRight);
        this.splCustomers.Panel2.Padding = new System.Windows.Forms.Padding(0, 8, 8, 8);
        this.splCustomers.Size = new System.Drawing.Size(1200, 700);
        this.splCustomers.SplitterDistance = 620;
        this.splCustomers.TabIndex = 0;
        //
        // dgvCustomers
        //
        this.dgvCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colFullName, this.colPhone, this.colEmail, this.colIsMember, this.colVehicleCount, this.colIsActive });
        this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvCustomers.Name = "dgvCustomers";
        this.dgvCustomers.ReadOnly = true;
        this.dgvCustomers.TabIndex = 1;
        this.dgvCustomers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCustomers_CellFormatting);
        this.dgvCustomers.SelectionChanged += new System.EventHandler(this.dgvCustomers_SelectionChanged);
        //
        // colFullName
        //
        this.colFullName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colFullName.DataPropertyName = "FullName";
        this.colFullName.HeaderText = "Nombre";
        this.colFullName.Name = "colFullName";
        //
        // colPhone
        //
        this.colPhone.DataPropertyName = "Phone";
        this.colPhone.HeaderText = "Teléfono";
        this.colPhone.Name = "colPhone";
        this.colPhone.Width = 110;
        //
        // colEmail
        //
        this.colEmail.DataPropertyName = "Email";
        this.colEmail.HeaderText = "Correo";
        this.colEmail.Name = "colEmail";
        this.colEmail.Width = 170;
        //
        // colIsMember
        //
        this.colIsMember.DataPropertyName = "IsMember";
        this.colIsMember.HeaderText = "Membresía";
        this.colIsMember.Name = "colIsMember";
        this.colIsMember.Width = 90;
        //
        // colVehicleCount
        //
        this.colVehicleCount.DataPropertyName = "VehicleCount";
        this.colVehicleCount.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        this.colVehicleCount.HeaderText = "Vehículos";
        this.colVehicleCount.Name = "colVehicleCount";
        this.colVehicleCount.Width = 80;
        //
        // colIsActive
        //
        this.colIsActive.DataPropertyName = "IsActive";
        this.colIsActive.HeaderText = "Activo";
        this.colIsActive.Name = "colIsActive";
        this.colIsActive.Width = 60;
        //
        // flpSearch
        //
        this.flpSearch.AutoSize = true;
        this.flpSearch.Controls.Add(this.lblSearch);
        this.flpSearch.Controls.Add(this.txtSearch);
        this.flpSearch.Controls.Add(this.chkIncludeInactive);
        this.flpSearch.Controls.Add(this.btnNewCustomer);
        this.flpSearch.Dock = System.Windows.Forms.DockStyle.Top;
        this.flpSearch.Name = "flpSearch";
        this.flpSearch.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
        this.flpSearch.TabIndex = 0;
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
        this.txtSearch.PlaceholderText = "Nombre, teléfono, correo o placas";
        this.txtSearch.Size = new System.Drawing.Size(260, 30);
        this.txtSearch.TabIndex = 0;
        this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
        this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
        //
        // chkIncludeInactive
        //
        this.chkIncludeInactive.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkIncludeInactive.AutoSize = true;
        this.chkIncludeInactive.Name = "chkIncludeInactive";
        this.chkIncludeInactive.TabIndex = 1;
        this.chkIncludeInactive.Text = "Incluir dados de baja";
        this.chkIncludeInactive.CheckedChanged += new System.EventHandler(this.chkIncludeInactive_CheckedChanged);
        //
        // btnNewCustomer
        //
        this.btnNewCustomer.AutoSize = true;
        this.btnNewCustomer.Name = "btnNewCustomer";
        this.btnNewCustomer.TabIndex = 2;
        this.btnNewCustomer.Text = "&Nuevo cliente";
        this.btnNewCustomer.Click += new System.EventHandler(this.btnNewCustomer_Click);
        //
        // tlpRight
        //
        this.tlpRight.ColumnCount = 1;
        this.tlpRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRight.Controls.Add(this.grpCustomer, 0, 0);
        this.tlpRight.Controls.Add(this.grpVehicles, 0, 1);
        this.tlpRight.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpRight.Name = "tlpRight";
        this.tlpRight.RowCount = 2;
        this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRight.TabIndex = 1;
        //
        // grpCustomer
        //
        this.grpCustomer.AutoSize = true;
        this.grpCustomer.Controls.Add(this.tlpCustomerFields);
        this.grpCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpCustomer.Name = "grpCustomer";
        this.grpCustomer.Padding = new System.Windows.Forms.Padding(10);
        this.grpCustomer.TabIndex = 0;
        this.grpCustomer.TabStop = false;
        this.grpCustomer.Text = "Datos del cliente";
        //
        // tlpCustomerFields
        //
        this.tlpCustomerFields.AutoSize = true;
        this.tlpCustomerFields.ColumnCount = 2;
        this.tlpCustomerFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCustomerFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpCustomerFields.Controls.Add(this.lblFullName, 0, 0);
        this.tlpCustomerFields.Controls.Add(this.txtFullName, 1, 0);
        this.tlpCustomerFields.Controls.Add(this.lblPhone, 0, 1);
        this.tlpCustomerFields.Controls.Add(this.txtPhone, 1, 1);
        this.tlpCustomerFields.Controls.Add(this.lblEmail, 0, 2);
        this.tlpCustomerFields.Controls.Add(this.txtEmail, 1, 2);
        this.tlpCustomerFields.Controls.Add(this.lblAddress, 0, 3);
        this.tlpCustomerFields.Controls.Add(this.txtAddress, 1, 3);
        this.tlpCustomerFields.Controls.Add(this.chkIsMember, 1, 4);
        this.tlpCustomerFields.Controls.Add(this.flpCustomerActions, 1, 5);
        this.tlpCustomerFields.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpCustomerFields.Name = "tlpCustomerFields";
        this.tlpCustomerFields.RowCount = 6;
        this.tlpCustomerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCustomerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCustomerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCustomerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCustomerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCustomerFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCustomerFields.TabIndex = 0;
        //
        // lblFullName
        //
        this.lblFullName.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblFullName.AutoSize = true;
        this.lblFullName.Name = "lblFullName";
        this.lblFullName.Text = "Nombre &completo:";
        //
        // txtFullName
        //
        this.txtFullName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtFullName.MaxLength = 120;
        this.txtFullName.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
        this.txtFullName.Name = "txtFullName";
        this.txtFullName.TabIndex = 0;
        this.txtFullName.TextChanged += new System.EventHandler(this.EditField_Changed);
        //
        // lblPhone
        //
        this.lblPhone.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPhone.AutoSize = true;
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Text = "&Teléfono:";
        //
        // txtPhone
        //
        this.txtPhone.MaxLength = 10;
        this.txtPhone.Name = "txtPhone";
        this.txtPhone.Size = new System.Drawing.Size(160, 30);
        this.txtPhone.TabIndex = 1;
        this.txtPhone.TextChanged += new System.EventHandler(this.EditField_Changed);
        this.txtPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
        //
        // lblEmail
        //
        this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblEmail.AutoSize = true;
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Text = "C&orreo:";
        //
        // txtEmail
        //
        this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
        this.txtEmail.MaxLength = 120;
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.TabIndex = 2;
        this.txtEmail.TextChanged += new System.EventHandler(this.EditField_Changed);
        //
        // lblAddress
        //
        this.lblAddress.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblAddress.AutoSize = true;
        this.lblAddress.Name = "lblAddress";
        this.lblAddress.Text = "&Domicilio:";
        //
        // txtAddress
        //
        this.txtAddress.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtAddress.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
        this.txtAddress.MaxLength = 200;
        this.txtAddress.Name = "txtAddress";
        this.txtAddress.TabIndex = 3;
        this.txtAddress.TextChanged += new System.EventHandler(this.EditField_Changed);
        //
        // chkIsMember
        //
        this.chkIsMember.AutoSize = true;
        this.chkIsMember.Name = "chkIsMember";
        this.chkIsMember.TabIndex = 4;
        this.chkIsMember.Text = "Cliente con &membresía (descuento)";
        this.chkIsMember.CheckedChanged += new System.EventHandler(this.EditField_Changed);
        //
        // flpCustomerActions
        //
        this.flpCustomerActions.AutoSize = true;
        this.flpCustomerActions.Controls.Add(this.btnSaveCustomer);
        this.flpCustomerActions.Controls.Add(this.btnCancelEdit);
        this.flpCustomerActions.Controls.Add(this.btnDeactivateCustomer);
        this.flpCustomerActions.Name = "flpCustomerActions";
        this.flpCustomerActions.TabIndex = 5;
        //
        // btnSaveCustomer
        //
        this.btnSaveCustomer.AutoSize = true;
        this.btnSaveCustomer.Name = "btnSaveCustomer";
        this.btnSaveCustomer.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnSaveCustomer.TabIndex = 0;
        this.btnSaveCustomer.Text = "&Guardar";
        this.btnSaveCustomer.Click += new System.EventHandler(this.btnSaveCustomer_Click);
        //
        // btnCancelEdit
        //
        this.btnCancelEdit.AutoSize = true;
        this.btnCancelEdit.Name = "btnCancelEdit";
        this.btnCancelEdit.TabIndex = 1;
        this.btnCancelEdit.Text = "Deshacer cambios";
        this.btnCancelEdit.Click += new System.EventHandler(this.btnCancelEdit_Click);
        //
        // btnDeactivateCustomer
        //
        this.btnDeactivateCustomer.AutoSize = true;
        this.btnDeactivateCustomer.Name = "btnDeactivateCustomer";
        this.btnDeactivateCustomer.TabIndex = 2;
        this.btnDeactivateCustomer.Text = "Dar de &baja";
        this.btnDeactivateCustomer.Click += new System.EventHandler(this.btnDeactivateCustomer_Click);
        //
        // grpVehicles
        //
        this.grpVehicles.Controls.Add(this.dgvVehicles);
        this.grpVehicles.Controls.Add(this.flpVehicleActions);
        this.grpVehicles.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpVehicles.Name = "grpVehicles";
        this.grpVehicles.Padding = new System.Windows.Forms.Padding(10);
        this.grpVehicles.TabIndex = 1;
        this.grpVehicles.TabStop = false;
        this.grpVehicles.Text = "Vehículos del cliente";
        //
        // dgvVehicles
        //
        this.dgvVehicles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colPlate, this.colMake, this.colModel, this.colYear, this.colColor });
        this.dgvVehicles.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvVehicles.Name = "dgvVehicles";
        this.dgvVehicles.ReadOnly = true;
        this.dgvVehicles.TabIndex = 1;
        this.dgvVehicles.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVehicles_CellDoubleClick);
        //
        // colPlate
        //
        this.colPlate.DataPropertyName = "Plate";
        this.colPlate.HeaderText = "Placas";
        this.colPlate.Name = "colPlate";
        this.colPlate.Width = 100;
        //
        // colMake
        //
        this.colMake.DataPropertyName = "Make";
        this.colMake.HeaderText = "Marca";
        this.colMake.Name = "colMake";
        this.colMake.Width = 120;
        //
        // colModel
        //
        this.colModel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colModel.DataPropertyName = "Model";
        this.colModel.HeaderText = "Modelo";
        this.colModel.Name = "colModel";
        //
        // colYear
        //
        this.colYear.DataPropertyName = "Year";
        this.colYear.HeaderText = "Año";
        this.colYear.Name = "colYear";
        this.colYear.Width = 70;
        //
        // colColor
        //
        this.colColor.DataPropertyName = "Color";
        this.colColor.HeaderText = "Color";
        this.colColor.Name = "colColor";
        this.colColor.Width = 90;
        //
        // flpVehicleActions
        //
        this.flpVehicleActions.AutoSize = true;
        this.flpVehicleActions.Controls.Add(this.btnAddVehicle);
        this.flpVehicleActions.Controls.Add(this.btnEditVehicle);
        this.flpVehicleActions.Controls.Add(this.btnDeactivateVehicle);
        this.flpVehicleActions.Dock = System.Windows.Forms.DockStyle.Top;
        this.flpVehicleActions.Name = "flpVehicleActions";
        this.flpVehicleActions.TabIndex = 0;
        //
        // btnAddVehicle
        //
        this.btnAddVehicle.AutoSize = true;
        this.btnAddVehicle.Name = "btnAddVehicle";
        this.btnAddVehicle.TabIndex = 0;
        this.btnAddVehicle.Text = "&Agregar vehículo";
        this.btnAddVehicle.Click += new System.EventHandler(this.btnAddVehicle_Click);
        //
        // btnEditVehicle
        //
        this.btnEditVehicle.AutoSize = true;
        this.btnEditVehicle.Name = "btnEditVehicle";
        this.btnEditVehicle.TabIndex = 1;
        this.btnEditVehicle.Text = "&Editar vehículo";
        this.btnEditVehicle.Click += new System.EventHandler(this.btnEditVehicle_Click);
        //
        // btnDeactivateVehicle
        //
        this.btnDeactivateVehicle.AutoSize = true;
        this.btnDeactivateVehicle.Name = "btnDeactivateVehicle";
        this.btnDeactivateVehicle.TabIndex = 2;
        this.btnDeactivateVehicle.Text = "Baja de vehículo";
        this.btnDeactivateVehicle.Click += new System.EventHandler(this.btnDeactivateVehicle_Click);
        //
        // errValidation
        //
        this.errValidation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errValidation.ContainerControl = this;
        //
        // tmrSearch
        //
        this.tmrSearch.Interval = 300;
        this.tmrSearch.Tick += new System.EventHandler(this.tmrSearch_Tick);
        //
        // CustomersForm
        //
        this.ClientSize = new System.Drawing.Size(1200, 700);
        this.Controls.Add(this.splCustomers);
        this.MinimizeBox = false;
        this.MinimumSize = new System.Drawing.Size(1000, 600);
        this.Name = "CustomersForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Clientes y vehículos";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CustomersForm_FormClosing);
        this.Load += new System.EventHandler(this.CustomersForm_Load);
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CustomersForm_KeyDown);
        this.splCustomers.Panel1.ResumeLayout(false);
        this.splCustomers.Panel1.PerformLayout();
        this.splCustomers.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splCustomers)).EndInit();
        this.splCustomers.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
        this.flpSearch.ResumeLayout(false);
        this.flpSearch.PerformLayout();
        this.tlpRight.ResumeLayout(false);
        this.tlpRight.PerformLayout();
        this.grpCustomer.ResumeLayout(false);
        this.grpCustomer.PerformLayout();
        this.tlpCustomerFields.ResumeLayout(false);
        this.tlpCustomerFields.PerformLayout();
        this.flpCustomerActions.ResumeLayout(false);
        this.flpCustomerActions.PerformLayout();
        this.grpVehicles.ResumeLayout(false);
        this.grpVehicles.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).EndInit();
        this.flpVehicleActions.ResumeLayout(false);
        this.flpVehicleActions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errValidation)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.SplitContainer splCustomers;
    private System.Windows.Forms.DataGridView dgvCustomers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
    private System.Windows.Forms.DataGridViewCheckBoxColumn colIsMember;
    private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleCount;
    private System.Windows.Forms.DataGridViewCheckBoxColumn colIsActive;
    private System.Windows.Forms.FlowLayoutPanel flpSearch;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.CheckBox chkIncludeInactive;
    private System.Windows.Forms.Button btnNewCustomer;
    private System.Windows.Forms.TableLayoutPanel tlpRight;
    private System.Windows.Forms.GroupBox grpCustomer;
    private System.Windows.Forms.TableLayoutPanel tlpCustomerFields;
    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblAddress;
    private System.Windows.Forms.TextBox txtAddress;
    private System.Windows.Forms.CheckBox chkIsMember;
    private System.Windows.Forms.FlowLayoutPanel flpCustomerActions;
    private System.Windows.Forms.Button btnSaveCustomer;
    private System.Windows.Forms.Button btnCancelEdit;
    private System.Windows.Forms.Button btnDeactivateCustomer;
    private System.Windows.Forms.GroupBox grpVehicles;
    private System.Windows.Forms.DataGridView dgvVehicles;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPlate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMake;
    private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYear;
    private System.Windows.Forms.DataGridViewTextBoxColumn colColor;
    private System.Windows.Forms.FlowLayoutPanel flpVehicleActions;
    private System.Windows.Forms.Button btnAddVehicle;
    private System.Windows.Forms.Button btnEditVehicle;
    private System.Windows.Forms.Button btnDeactivateVehicle;
    private System.Windows.Forms.ErrorProvider errValidation;
    private System.Windows.Forms.ToolTip ttpHelp;
    private System.Windows.Forms.Timer tmrSearch;
}
