namespace TallerMecanico.UI.Forms;

/// <summary>Parte de <see cref="VehicleDialog"/> generada por el Diseñador de Windows Forms: controles y su distribución.</summary>
partial class VehicleDialog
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
        this.tlpVehicle = new System.Windows.Forms.TableLayoutPanel();
        this.lblPlate = new System.Windows.Forms.Label();
        this.txtPlate = new System.Windows.Forms.TextBox();
        this.lblMake = new System.Windows.Forms.Label();
        this.txtMake = new System.Windows.Forms.TextBox();
        this.lblModel = new System.Windows.Forms.Label();
        this.txtModel = new System.Windows.Forms.TextBox();
        this.lblYear = new System.Windows.Forms.Label();
        this.nudYear = new System.Windows.Forms.NumericUpDown();
        this.lblVin = new System.Windows.Forms.Label();
        this.txtVin = new System.Windows.Forms.TextBox();
        this.lblColor = new System.Windows.Forms.Label();
        this.txtColor = new System.Windows.Forms.TextBox();
        this.flpDialogButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnCancel = new System.Windows.Forms.Button();
        this.btnAccept = new System.Windows.Forms.Button();
        this.errValidation = new System.Windows.Forms.ErrorProvider(this.components);
        this.ttpHelp = new System.Windows.Forms.ToolTip(this.components);
        this.tlpVehicle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
        this.flpDialogButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errValidation)).BeginInit();
        this.SuspendLayout();
        //
        // tlpVehicle
        //
        this.tlpVehicle.AutoSize = true;
        this.tlpVehicle.ColumnCount = 2;
        this.tlpVehicle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpVehicle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpVehicle.Controls.Add(this.lblPlate, 0, 0);
        this.tlpVehicle.Controls.Add(this.txtPlate, 1, 0);
        this.tlpVehicle.Controls.Add(this.lblMake, 0, 1);
        this.tlpVehicle.Controls.Add(this.txtMake, 1, 1);
        this.tlpVehicle.Controls.Add(this.lblModel, 0, 2);
        this.tlpVehicle.Controls.Add(this.txtModel, 1, 2);
        this.tlpVehicle.Controls.Add(this.lblYear, 0, 3);
        this.tlpVehicle.Controls.Add(this.nudYear, 1, 3);
        this.tlpVehicle.Controls.Add(this.lblVin, 0, 4);
        this.tlpVehicle.Controls.Add(this.txtVin, 1, 4);
        this.tlpVehicle.Controls.Add(this.lblColor, 0, 5);
        this.tlpVehicle.Controls.Add(this.txtColor, 1, 5);
        this.tlpVehicle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpVehicle.Name = "tlpVehicle";
        this.tlpVehicle.Padding = new System.Windows.Forms.Padding(12);
        this.tlpVehicle.RowCount = 7;
        this.tlpVehicle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpVehicle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpVehicle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpVehicle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpVehicle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpVehicle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpVehicle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpVehicle.TabIndex = 0;
        //
        // lblPlate
        //
        this.lblPlate.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPlate.AutoSize = true;
        this.lblPlate.Name = "lblPlate";
        this.lblPlate.Text = "&Placas:";
        //
        // txtPlate
        //
        this.txtPlate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
        this.txtPlate.MaxLength = 10;
        this.txtPlate.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
        this.txtPlate.Name = "txtPlate";
        this.txtPlate.Size = new System.Drawing.Size(150, 30);
        this.txtPlate.TabIndex = 0;
        //
        // lblMake
        //
        this.lblMake.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblMake.AutoSize = true;
        this.lblMake.Name = "lblMake";
        this.lblMake.Text = "&Marca:";
        //
        // txtMake
        //
        this.txtMake.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtMake.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
        this.txtMake.MaxLength = 50;
        this.txtMake.Name = "txtMake";
        this.txtMake.TabIndex = 1;
        //
        // lblModel
        //
        this.lblModel.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblModel.AutoSize = true;
        this.lblModel.Name = "lblModel";
        this.lblModel.Text = "M&odelo:";
        //
        // txtModel
        //
        this.txtModel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtModel.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
        this.txtModel.MaxLength = 50;
        this.txtModel.Name = "txtModel";
        this.txtModel.TabIndex = 2;
        //
        // lblYear
        //
        this.lblYear.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblYear.AutoSize = true;
        this.lblYear.Name = "lblYear";
        this.lblYear.Text = "&Año:";
        //
        // nudYear
        //
        this.nudYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        this.nudYear.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
        this.nudYear.Name = "nudYear";
        this.nudYear.Size = new System.Drawing.Size(100, 30);
        this.nudYear.TabIndex = 3;
        this.nudYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
        //
        // lblVin
        //
        this.lblVin.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblVin.AutoSize = true;
        this.lblVin.Name = "lblVin";
        this.lblVin.Text = "&VIN (opcional):";
        //
        // txtVin
        //
        this.txtVin.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
        this.txtVin.MaxLength = 17;
        this.txtVin.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
        this.txtVin.Name = "txtVin";
        this.txtVin.Size = new System.Drawing.Size(240, 30);
        this.txtVin.TabIndex = 4;
        //
        // lblColor
        //
        this.lblColor.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblColor.AutoSize = true;
        this.lblColor.Name = "lblColor";
        this.lblColor.Text = "&Color:";
        //
        // txtColor
        //
        this.txtColor.MaxLength = 30;
        this.txtColor.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
        this.txtColor.Name = "txtColor";
        this.txtColor.Size = new System.Drawing.Size(150, 30);
        this.txtColor.TabIndex = 5;
        //
        // flpDialogButtons
        //
        this.flpDialogButtons.AutoSize = true;
        this.flpDialogButtons.Controls.Add(this.btnCancel);
        this.flpDialogButtons.Controls.Add(this.btnAccept);
        this.flpDialogButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.flpDialogButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpDialogButtons.Name = "flpDialogButtons";
        this.flpDialogButtons.Padding = new System.Windows.Forms.Padding(12, 0, 12, 12);
        this.flpDialogButtons.TabIndex = 1;
        //
        // btnCancel
        //
        this.btnCancel.AutoSize = true;
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.TabIndex = 1;
        this.btnCancel.Text = "Cancelar";
        //
        // btnAccept
        //
        this.btnAccept.AutoSize = true;
        this.btnAccept.Name = "btnAccept";
        this.btnAccept.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnAccept.TabIndex = 0;
        this.btnAccept.Text = "&Guardar";
        this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
        //
        // errValidation
        //
        this.errValidation.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errValidation.ContainerControl = this;
        //
        // VehicleDialog
        //
        this.AcceptButton = this.btnAccept;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(480, 380);
        this.Controls.Add(this.tlpVehicle);
        this.Controls.Add(this.flpDialogButtons);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "VehicleDialog";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Vehículo";
        this.Load += new System.EventHandler(this.VehicleDialog_Load);
        this.tlpVehicle.ResumeLayout(false);
        this.tlpVehicle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
        this.flpDialogButtons.ResumeLayout(false);
        this.flpDialogButtons.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errValidation)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpVehicle;
    private System.Windows.Forms.Label lblPlate;
    private System.Windows.Forms.TextBox txtPlate;
    private System.Windows.Forms.Label lblMake;
    private System.Windows.Forms.TextBox txtMake;
    private System.Windows.Forms.Label lblModel;
    private System.Windows.Forms.TextBox txtModel;
    private System.Windows.Forms.Label lblYear;
    private System.Windows.Forms.NumericUpDown nudYear;
    private System.Windows.Forms.Label lblVin;
    private System.Windows.Forms.TextBox txtVin;
    private System.Windows.Forms.Label lblColor;
    private System.Windows.Forms.TextBox txtColor;
    private System.Windows.Forms.FlowLayoutPanel flpDialogButtons;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnAccept;
    private System.Windows.Forms.ErrorProvider errValidation;
    private System.Windows.Forms.ToolTip ttpHelp;
}
