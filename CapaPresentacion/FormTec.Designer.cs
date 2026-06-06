namespace CapaPresentacion
{
    partial class FormTec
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTec));
            this.tabDiagnostico = new System.Windows.Forms.TabControl();
            this.tabEquipos = new System.Windows.Forms.TabPage();
            this.btnNuevoC = new System.Windows.Forms.Button();
            this.btnAct = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtBuscarEID = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.dgv1 = new System.Windows.Forms.DataGridView();
            this.nudIdEquipo = new System.Windows.Forms.NumericUpDown();
            this.txtTipo = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.nudIdCliente = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblIdEquipo = new System.Windows.Forms.Label();
            this.Diagnostico = new System.Windows.Forms.TabPage();
            this.dtpD = new System.Windows.Forms.DateTimePicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtBuscarDID = new System.Windows.Forms.TextBox();
            this.ActualizarD = new System.Windows.Forms.Button();
            this.dgv2 = new System.Windows.Forms.DataGridView();
            this.nudIdDiag = new System.Windows.Forms.NumericUpDown();
            this.txtFecha = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.nudIdEquipoD = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEstatus = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtObserv = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnNuevoD = new System.Windows.Forms.Button();
            this.GuardarD = new System.Windows.Forms.Button();
            this.tabServicio = new System.Windows.Forms.TabPage();
            this.dgv4 = new System.Windows.Forms.DataGridView();
            this.btnActualizarS = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtBuscarSID = new System.Windows.Forms.TextBox();
            this.nudIdEquipoS = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.nudId_Serv = new System.Windows.Forms.NumericUpDown();
            this.txtDescripServ = new System.Windows.Forms.TextBox();
            this.lblDescrip = new System.Windows.Forms.Label();
            this.txtCosto = new System.Windows.Forms.TextBox();
            this.lblCosto = new System.Windows.Forms.Label();
            this.lblId_Serv = new System.Windows.Forms.Label();
            this.btnNuevoS = new System.Windows.Forms.Button();
            this.btnGuardarS = new System.Windows.Forms.Button();
            this.Cerrar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.tabDiagnostico.SuspendLayout();
            this.tabEquipos.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEquipo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdCliente)).BeginInit();
            this.Diagnostico.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdDiag)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEquipoD)).BeginInit();
            this.tabServicio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv4)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEquipoS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudId_Serv)).BeginInit();
            this.SuspendLayout();
            // 
            // tabDiagnostico
            // 
            this.tabDiagnostico.Controls.Add(this.tabEquipos);
            this.tabDiagnostico.Controls.Add(this.Diagnostico);
            this.tabDiagnostico.Controls.Add(this.tabServicio);
            this.tabDiagnostico.Location = new System.Drawing.Point(29, 27);
            this.tabDiagnostico.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabDiagnostico.Name = "tabDiagnostico";
            this.tabDiagnostico.RightToLeftLayout = true;
            this.tabDiagnostico.SelectedIndex = 0;
            this.tabDiagnostico.Size = new System.Drawing.Size(988, 586);
            this.tabDiagnostico.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabDiagnostico.TabIndex = 1;
            // 
            // tabEquipos
            // 
            this.tabEquipos.BackColor = System.Drawing.Color.Black;
            this.tabEquipos.BackgroundImage = global::CapaPresentacion.Properties.Resources.Picsart_23_10_24_10_49_32_351_ico;
            this.tabEquipos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.tabEquipos.Controls.Add(this.btnNuevoC);
            this.tabEquipos.Controls.Add(this.btnAct);
            this.tabEquipos.Controls.Add(this.groupBox1);
            this.tabEquipos.Controls.Add(this.dgv1);
            this.tabEquipos.Controls.Add(this.nudIdEquipo);
            this.tabEquipos.Controls.Add(this.txtTipo);
            this.tabEquipos.Controls.Add(this.lblTipo);
            this.tabEquipos.Controls.Add(this.nudIdCliente);
            this.tabEquipos.Controls.Add(this.label4);
            this.tabEquipos.Controls.Add(this.txtMarca);
            this.tabEquipos.Controls.Add(this.label2);
            this.tabEquipos.Controls.Add(this.txtModelo);
            this.tabEquipos.Controls.Add(this.label3);
            this.tabEquipos.Controls.Add(this.lblIdEquipo);
            this.tabEquipos.Location = new System.Drawing.Point(4, 25);
            this.tabEquipos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabEquipos.Name = "tabEquipos";
            this.tabEquipos.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabEquipos.Size = new System.Drawing.Size(980, 557);
            this.tabEquipos.TabIndex = 0;
            this.tabEquipos.Text = "Equipos";
            // 
            // btnNuevoC
            // 
            this.btnNuevoC.BackColor = System.Drawing.Color.Black;
            this.btnNuevoC.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnNuevoC.Location = new System.Drawing.Point(48, 357);
            this.btnNuevoC.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNuevoC.Name = "btnNuevoC";
            this.btnNuevoC.Size = new System.Drawing.Size(91, 32);
            this.btnNuevoC.TabIndex = 37;
            this.btnNuevoC.Text = "Nuevo";
            this.btnNuevoC.UseVisualStyleBackColor = false;
            this.btnNuevoC.Click += new System.EventHandler(this.btnNuevoC_Click);
            // 
            // btnAct
            // 
            this.btnAct.BackColor = System.Drawing.Color.Black;
            this.btnAct.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAct.Location = new System.Drawing.Point(193, 357);
            this.btnAct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAct.Name = "btnAct";
            this.btnAct.Size = new System.Drawing.Size(104, 32);
            this.btnAct.TabIndex = 36;
            this.btnAct.Text = "Actualizar";
            this.btnAct.UseVisualStyleBackColor = false;
            this.btnAct.Click += new System.EventHandler(this.btnAct_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Black;
            this.groupBox1.Controls.Add(this.txtBuscarEID);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Location = new System.Drawing.Point(48, 433);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(273, 100);
            this.groupBox1.TabIndex = 35;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Buscar";
            // 
            // txtBuscarEID
            // 
            this.txtBuscarEID.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtBuscarEID.ForeColor = System.Drawing.SystemColors.Window;
            this.txtBuscarEID.Location = new System.Drawing.Point(12, 57);
            this.txtBuscarEID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBuscarEID.Name = "txtBuscarEID";
            this.txtBuscarEID.Size = new System.Drawing.Size(236, 22);
            this.txtBuscarEID.TabIndex = 31;
            this.txtBuscarEID.TextChanged += new System.EventHandler(this.txtBuscarEID_TextChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label14.Location = new System.Drawing.Point(8, 32);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 22);
            this.label14.TabIndex = 30;
            this.label14.Text = "ID Equipo:";
            // 
            // dgv1
            // 
            this.dgv1.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv1.Location = new System.Drawing.Point(359, 20);
            this.dgv1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv1.Name = "dgv1";
            this.dgv1.RowTemplate.Height = 24;
            this.dgv1.Size = new System.Drawing.Size(603, 468);
            this.dgv1.TabIndex = 16;
            this.dgv1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv1_CellContentClick);
            // 
            // nudIdEquipo
            // 
            this.nudIdEquipo.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.nudIdEquipo.Enabled = false;
            this.nudIdEquipo.ForeColor = System.Drawing.SystemColors.Window;
            this.nudIdEquipo.Location = new System.Drawing.Point(177, 65);
            this.nudIdEquipo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudIdEquipo.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudIdEquipo.Name = "nudIdEquipo";
            this.nudIdEquipo.Size = new System.Drawing.Size(120, 22);
            this.nudIdEquipo.TabIndex = 15;
            // 
            // txtTipo
            // 
            this.txtTipo.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtTipo.ForeColor = System.Drawing.SystemColors.Window;
            this.txtTipo.Location = new System.Drawing.Point(177, 116);
            this.txtTipo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTipo.Name = "txtTipo";
            this.txtTipo.Size = new System.Drawing.Size(143, 22);
            this.txtTipo.TabIndex = 14;
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblTipo.Location = new System.Drawing.Point(44, 117);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(56, 22);
            this.lblTipo.TabIndex = 13;
            this.lblTipo.Text = "Tipo: ";
            // 
            // nudIdCliente
            // 
            this.nudIdCliente.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.nudIdCliente.ForeColor = System.Drawing.SystemColors.Window;
            this.nudIdCliente.Location = new System.Drawing.Point(177, 287);
            this.nudIdCliente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudIdCliente.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudIdCliente.Name = "nudIdCliente";
            this.nudIdCliente.Size = new System.Drawing.Size(120, 22);
            this.nudIdCliente.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label4.Location = new System.Drawing.Point(44, 287);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 22);
            this.label4.TabIndex = 11;
            this.label4.Text = "Id_Cliente:  ";
            // 
            // txtMarca
            // 
            this.txtMarca.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtMarca.ForeColor = System.Drawing.SystemColors.Window;
            this.txtMarca.Location = new System.Drawing.Point(177, 170);
            this.txtMarca.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(143, 22);
            this.txtMarca.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Location = new System.Drawing.Point(44, 171);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 22);
            this.label2.TabIndex = 9;
            this.label2.Text = "Marca: ";
            // 
            // txtModelo
            // 
            this.txtModelo.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtModelo.ForeColor = System.Drawing.SystemColors.Window;
            this.txtModelo.Location = new System.Drawing.Point(177, 231);
            this.txtModelo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(143, 22);
            this.txtModelo.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label3.Location = new System.Drawing.Point(44, 231);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 22);
            this.label3.TabIndex = 7;
            this.label3.Text = "Modelo: ";
            // 
            // lblIdEquipo
            // 
            this.lblIdEquipo.AutoSize = true;
            this.lblIdEquipo.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdEquipo.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblIdEquipo.Location = new System.Drawing.Point(44, 65);
            this.lblIdEquipo.Name = "lblIdEquipo";
            this.lblIdEquipo.Size = new System.Drawing.Size(99, 22);
            this.lblIdEquipo.TabIndex = 3;
            this.lblIdEquipo.Text = "Id_Equipo: ";
            // 
            // Diagnostico
            // 
            this.Diagnostico.BackColor = System.Drawing.Color.Black;
            this.Diagnostico.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Diagnostico.BackgroundImage")));
            this.Diagnostico.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.Diagnostico.Controls.Add(this.dtpD);
            this.Diagnostico.Controls.Add(this.groupBox2);
            this.Diagnostico.Controls.Add(this.ActualizarD);
            this.Diagnostico.Controls.Add(this.dgv2);
            this.Diagnostico.Controls.Add(this.nudIdDiag);
            this.Diagnostico.Controls.Add(this.txtFecha);
            this.Diagnostico.Controls.Add(this.label1);
            this.Diagnostico.Controls.Add(this.nudIdEquipoD);
            this.Diagnostico.Controls.Add(this.label5);
            this.Diagnostico.Controls.Add(this.txtEstatus);
            this.Diagnostico.Controls.Add(this.label6);
            this.Diagnostico.Controls.Add(this.txtObserv);
            this.Diagnostico.Controls.Add(this.label7);
            this.Diagnostico.Controls.Add(this.label8);
            this.Diagnostico.Controls.Add(this.btnNuevoD);
            this.Diagnostico.Controls.Add(this.GuardarD);
            this.Diagnostico.Location = new System.Drawing.Point(4, 25);
            this.Diagnostico.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Diagnostico.Name = "Diagnostico";
            this.Diagnostico.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Diagnostico.Size = new System.Drawing.Size(980, 557);
            this.Diagnostico.TabIndex = 2;
            this.Diagnostico.Text = "Diagnostico";
            // 
            // dtpD
            // 
            this.dtpD.Location = new System.Drawing.Point(173, 153);
            this.dtpD.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpD.Name = "dtpD";
            this.dtpD.Size = new System.Drawing.Size(148, 22);
            this.dtpD.TabIndex = 37;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Black;
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txtBuscarDID);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox2.Location = new System.Drawing.Point(27, 436);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(291, 100);
            this.groupBox2.TabIndex = 36;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Buscar";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label12.Location = new System.Drawing.Point(20, 31);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(94, 22);
            this.label12.TabIndex = 32;
            this.label12.Text = "ID Equipo:";
            // 
            // txtBuscarDID
            // 
            this.txtBuscarDID.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtBuscarDID.ForeColor = System.Drawing.SystemColors.Window;
            this.txtBuscarDID.Location = new System.Drawing.Point(24, 55);
            this.txtBuscarDID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBuscarDID.Name = "txtBuscarDID";
            this.txtBuscarDID.Size = new System.Drawing.Size(221, 22);
            this.txtBuscarDID.TabIndex = 31;
            this.txtBuscarDID.TextChanged += new System.EventHandler(this.txtBuscarDID_TextChanged);
            // 
            // ActualizarD
            // 
            this.ActualizarD.BackColor = System.Drawing.Color.Black;
            this.ActualizarD.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.ActualizarD.Location = new System.Drawing.Point(219, 363);
            this.ActualizarD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ActualizarD.Name = "ActualizarD";
            this.ActualizarD.Size = new System.Drawing.Size(104, 32);
            this.ActualizarD.TabIndex = 32;
            this.ActualizarD.Text = "Actualizar";
            this.ActualizarD.UseVisualStyleBackColor = false;
            this.ActualizarD.Click += new System.EventHandler(this.ActualizarD_Click);
            // 
            // dgv2
            // 
            this.dgv2.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgv2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv2.Location = new System.Drawing.Point(403, 20);
            this.dgv2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv2.Name = "dgv2";
            this.dgv2.RowTemplate.Height = 24;
            this.dgv2.Size = new System.Drawing.Size(563, 496);
            this.dgv2.TabIndex = 31;
            this.dgv2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv2_CellContentClick_1);
            // 
            // nudIdDiag
            // 
            this.nudIdDiag.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.nudIdDiag.Enabled = false;
            this.nudIdDiag.ForeColor = System.Drawing.SystemColors.Window;
            this.nudIdDiag.Location = new System.Drawing.Point(173, 54);
            this.nudIdDiag.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudIdDiag.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudIdDiag.Name = "nudIdDiag";
            this.nudIdDiag.Size = new System.Drawing.Size(120, 22);
            this.nudIdDiag.TabIndex = 30;
            // 
            // txtFecha
            // 
            this.txtFecha.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtFecha.ForeColor = System.Drawing.SystemColors.Window;
            this.txtFecha.Location = new System.Drawing.Point(173, 153);
            this.txtFecha.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtFecha.Name = "txtFecha";
            this.txtFecha.Size = new System.Drawing.Size(143, 22);
            this.txtFecha.TabIndex = 29;
            this.txtFecha.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(23, 153);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 22);
            this.label1.TabIndex = 28;
            this.label1.Text = "Fecha: ";
            // 
            // nudIdEquipoD
            // 
            this.nudIdEquipoD.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.nudIdEquipoD.ForeColor = System.Drawing.SystemColors.Window;
            this.nudIdEquipoD.Location = new System.Drawing.Point(173, 103);
            this.nudIdEquipoD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudIdEquipoD.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudIdEquipoD.Name = "nudIdEquipoD";
            this.nudIdEquipoD.Size = new System.Drawing.Size(120, 22);
            this.nudIdEquipoD.TabIndex = 27;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label5.Location = new System.Drawing.Point(23, 103);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 22);
            this.label5.TabIndex = 26;
            this.label5.Text = "Id_Equipo:  ";
            // 
            // txtEstatus
            // 
            this.txtEstatus.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtEstatus.ForeColor = System.Drawing.SystemColors.Window;
            this.txtEstatus.Location = new System.Drawing.Point(173, 206);
            this.txtEstatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEstatus.Name = "txtEstatus";
            this.txtEstatus.Size = new System.Drawing.Size(143, 22);
            this.txtEstatus.TabIndex = 25;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label6.Location = new System.Drawing.Point(23, 207);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 22);
            this.label6.TabIndex = 24;
            this.label6.Text = "Estatus: ";
            // 
            // txtObserv
            // 
            this.txtObserv.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtObserv.ForeColor = System.Drawing.SystemColors.Window;
            this.txtObserv.Location = new System.Drawing.Point(173, 267);
            this.txtObserv.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtObserv.Name = "txtObserv";
            this.txtObserv.Size = new System.Drawing.Size(207, 22);
            this.txtObserv.TabIndex = 23;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label7.Location = new System.Drawing.Point(23, 267);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(134, 22);
            this.label7.TabIndex = 22;
            this.label7.Text = "Observaciones: ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label8.Location = new System.Drawing.Point(23, 54);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(138, 22);
            this.label8.TabIndex = 21;
            this.label8.Text = "Id_Diagnostico: ";
            // 
            // btnNuevoD
            // 
            this.btnNuevoD.BackColor = System.Drawing.Color.Black;
            this.btnNuevoD.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnNuevoD.Location = new System.Drawing.Point(27, 363);
            this.btnNuevoD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNuevoD.Name = "btnNuevoD";
            this.btnNuevoD.Size = new System.Drawing.Size(91, 32);
            this.btnNuevoD.TabIndex = 20;
            this.btnNuevoD.Text = "Nuevo";
            this.btnNuevoD.UseVisualStyleBackColor = false;
            this.btnNuevoD.Click += new System.EventHandler(this.btnNuevoD_Click);
            // 
            // GuardarD
            // 
            this.GuardarD.BackColor = System.Drawing.Color.Black;
            this.GuardarD.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.GuardarD.Location = new System.Drawing.Point(123, 363);
            this.GuardarD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.GuardarD.Name = "GuardarD";
            this.GuardarD.Size = new System.Drawing.Size(91, 32);
            this.GuardarD.TabIndex = 18;
            this.GuardarD.Text = "Guardar";
            this.GuardarD.UseVisualStyleBackColor = false;
            this.GuardarD.Click += new System.EventHandler(this.button8_Click);
            // 
            // tabServicio
            // 
            this.tabServicio.BackColor = System.Drawing.Color.Black;
            this.tabServicio.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tabServicio.BackgroundImage")));
            this.tabServicio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.tabServicio.Controls.Add(this.dgv4);
            this.tabServicio.Controls.Add(this.btnActualizarS);
            this.tabServicio.Controls.Add(this.groupBox3);
            this.tabServicio.Controls.Add(this.nudIdEquipoS);
            this.tabServicio.Controls.Add(this.label9);
            this.tabServicio.Controls.Add(this.nudId_Serv);
            this.tabServicio.Controls.Add(this.txtDescripServ);
            this.tabServicio.Controls.Add(this.lblDescrip);
            this.tabServicio.Controls.Add(this.txtCosto);
            this.tabServicio.Controls.Add(this.lblCosto);
            this.tabServicio.Controls.Add(this.lblId_Serv);
            this.tabServicio.Controls.Add(this.btnNuevoS);
            this.tabServicio.Controls.Add(this.btnGuardarS);
            this.tabServicio.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.tabServicio.Location = new System.Drawing.Point(4, 25);
            this.tabServicio.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabServicio.Name = "tabServicio";
            this.tabServicio.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabServicio.Size = new System.Drawing.Size(980, 557);
            this.tabServicio.TabIndex = 1;
            this.tabServicio.Text = "Servcio";
            // 
            // dgv4
            // 
            this.dgv4.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgv4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv4.Location = new System.Drawing.Point(361, 26);
            this.dgv4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv4.Name = "dgv4";
            this.dgv4.RowTemplate.Height = 24;
            this.dgv4.Size = new System.Drawing.Size(603, 468);
            this.dgv4.TabIndex = 38;
            this.dgv4.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv4_CellContentClick);
            // 
            // btnActualizarS
            // 
            this.btnActualizarS.BackColor = System.Drawing.Color.Black;
            this.btnActualizarS.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnActualizarS.Location = new System.Drawing.Point(221, 313);
            this.btnActualizarS.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnActualizarS.Name = "btnActualizarS";
            this.btnActualizarS.Size = new System.Drawing.Size(104, 32);
            this.btnActualizarS.TabIndex = 37;
            this.btnActualizarS.Text = "Actualizar";
            this.btnActualizarS.UseVisualStyleBackColor = false;
            this.btnActualizarS.Click += new System.EventHandler(this.btnActualizarS_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Black;
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.txtBuscarSID);
            this.groupBox3.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox3.Location = new System.Drawing.Point(29, 414);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Size = new System.Drawing.Size(305, 100);
            this.groupBox3.TabIndex = 36;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Buscar";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label10.Location = new System.Drawing.Point(12, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(94, 22);
            this.label10.TabIndex = 39;
            this.label10.Text = "ID Equipo:";
            // 
            // txtBuscarSID
            // 
            this.txtBuscarSID.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtBuscarSID.ForeColor = System.Drawing.SystemColors.Window;
            this.txtBuscarSID.Location = new System.Drawing.Point(16, 55);
            this.txtBuscarSID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBuscarSID.Name = "txtBuscarSID";
            this.txtBuscarSID.Size = new System.Drawing.Size(271, 22);
            this.txtBuscarSID.TabIndex = 31;
            this.txtBuscarSID.TextChanged += new System.EventHandler(this.txtBuscarSID_TextChanged);
            // 
            // nudIdEquipoS
            // 
            this.nudIdEquipoS.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.nudIdEquipoS.ForeColor = System.Drawing.SystemColors.Window;
            this.nudIdEquipoS.Location = new System.Drawing.Point(173, 110);
            this.nudIdEquipoS.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudIdEquipoS.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudIdEquipoS.Name = "nudIdEquipoS";
            this.nudIdEquipoS.Size = new System.Drawing.Size(120, 22);
            this.nudIdEquipoS.TabIndex = 34;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label9.Location = new System.Drawing.Point(41, 108);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(104, 22);
            this.label9.TabIndex = 33;
            this.label9.Text = "Id_Equipo:  ";
            // 
            // nudId_Serv
            // 
            this.nudId_Serv.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.nudId_Serv.Enabled = false;
            this.nudId_Serv.ForeColor = System.Drawing.SystemColors.InactiveCaption;
            this.nudId_Serv.Location = new System.Drawing.Point(173, 59);
            this.nudId_Serv.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudId_Serv.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudId_Serv.Name = "nudId_Serv";
            this.nudId_Serv.Size = new System.Drawing.Size(120, 22);
            this.nudId_Serv.TabIndex = 28;
            // 
            // txtDescripServ
            // 
            this.txtDescripServ.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtDescripServ.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtDescripServ.Location = new System.Drawing.Point(173, 160);
            this.txtDescripServ.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDescripServ.Name = "txtDescripServ";
            this.txtDescripServ.Size = new System.Drawing.Size(143, 22);
            this.txtDescripServ.TabIndex = 27;
            // 
            // lblDescrip
            // 
            this.lblDescrip.AutoSize = true;
            this.lblDescrip.BackColor = System.Drawing.Color.Transparent;
            this.lblDescrip.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrip.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblDescrip.Location = new System.Drawing.Point(41, 161);
            this.lblDescrip.Name = "lblDescrip";
            this.lblDescrip.Size = new System.Drawing.Size(113, 22);
            this.lblDescrip.TabIndex = 26;
            this.lblDescrip.Text = "Descripción: ";
            // 
            // txtCosto
            // 
            this.txtCosto.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtCosto.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtCosto.Location = new System.Drawing.Point(173, 214);
            this.txtCosto.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCosto.Name = "txtCosto";
            this.txtCosto.Size = new System.Drawing.Size(143, 22);
            this.txtCosto.TabIndex = 23;
            // 
            // lblCosto
            // 
            this.lblCosto.AutoSize = true;
            this.lblCosto.BackColor = System.Drawing.Color.Transparent;
            this.lblCosto.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCosto.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblCosto.Location = new System.Drawing.Point(41, 215);
            this.lblCosto.Name = "lblCosto";
            this.lblCosto.Size = new System.Drawing.Size(65, 22);
            this.lblCosto.TabIndex = 22;
            this.lblCosto.Text = "Costo: ";
            // 
            // lblId_Serv
            // 
            this.lblId_Serv.AutoSize = true;
            this.lblId_Serv.BackColor = System.Drawing.Color.Transparent;
            this.lblId_Serv.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId_Serv.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblId_Serv.Location = new System.Drawing.Point(41, 59);
            this.lblId_Serv.Name = "lblId_Serv";
            this.lblId_Serv.Size = new System.Drawing.Size(106, 22);
            this.lblId_Serv.TabIndex = 19;
            this.lblId_Serv.Text = "Id_Servicio: ";
            // 
            // btnNuevoS
            // 
            this.btnNuevoS.BackColor = System.Drawing.Color.Black;
            this.btnNuevoS.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnNuevoS.Location = new System.Drawing.Point(29, 313);
            this.btnNuevoS.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNuevoS.Name = "btnNuevoS";
            this.btnNuevoS.Size = new System.Drawing.Size(91, 32);
            this.btnNuevoS.TabIndex = 18;
            this.btnNuevoS.Text = "Nuevo";
            this.btnNuevoS.UseVisualStyleBackColor = false;
            this.btnNuevoS.Click += new System.EventHandler(this.btnNuevoS_Click);
            // 
            // btnGuardarS
            // 
            this.btnGuardarS.BackColor = System.Drawing.Color.Black;
            this.btnGuardarS.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnGuardarS.Location = new System.Drawing.Point(125, 313);
            this.btnGuardarS.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGuardarS.Name = "btnGuardarS";
            this.btnGuardarS.Size = new System.Drawing.Size(91, 32);
            this.btnGuardarS.TabIndex = 16;
            this.btnGuardarS.Text = "Guardar";
            this.btnGuardarS.UseVisualStyleBackColor = false;
            this.btnGuardarS.Click += new System.EventHandler(this.btnGuardarS_Click);
            // 
            // Cerrar
            // 
            this.Cerrar.BackColor = System.Drawing.Color.Black;
            this.Cerrar.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cerrar.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.Cerrar.Location = new System.Drawing.Point(29, 619);
            this.Cerrar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Cerrar.Name = "Cerrar";
            this.Cerrar.Size = new System.Drawing.Size(104, 36);
            this.Cerrar.TabIndex = 38;
            this.Cerrar.Text = "Inicio";
            this.Cerrar.UseVisualStyleBackColor = false;
            this.Cerrar.Click += new System.EventHandler(this.Cerrar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.Black;
            this.btnCerrar.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnCerrar.Location = new System.Drawing.Point(915, 619);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(104, 36);
            this.btnCerrar.TabIndex = 39;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // FormTec
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1045, 667);
            this.ControlBox = false;
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.Cerrar);
            this.Controls.Add(this.tabDiagnostico);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormTec";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reballing_Tecnico";
            this.Load += new System.EventHandler(this.FormTec_Load);
            this.tabDiagnostico.ResumeLayout(false);
            this.tabEquipos.ResumeLayout(false);
            this.tabEquipos.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEquipo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdCliente)).EndInit();
            this.Diagnostico.ResumeLayout(false);
            this.Diagnostico.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdDiag)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEquipoD)).EndInit();
            this.tabServicio.ResumeLayout(false);
            this.tabServicio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv4)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEquipoS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudId_Serv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabDiagnostico;
        private System.Windows.Forms.TabPage tabEquipos;
        private System.Windows.Forms.DataGridView dgv1;
        private System.Windows.Forms.NumericUpDown nudIdEquipo;
        private System.Windows.Forms.TextBox txtTipo;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.NumericUpDown nudIdCliente;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblIdEquipo;
        private System.Windows.Forms.TabPage Diagnostico;
        private System.Windows.Forms.Button ActualizarD;
        private System.Windows.Forms.DataGridView dgv2;
        private System.Windows.Forms.NumericUpDown nudIdDiag;
        private System.Windows.Forms.TextBox txtFecha;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudIdEquipoD;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtEstatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtObserv;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnNuevoD;
        private System.Windows.Forms.Button GuardarD;
        private System.Windows.Forms.TabPage tabServicio;
        private System.Windows.Forms.NumericUpDown nudIdEquipoS;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudId_Serv;
        private System.Windows.Forms.TextBox txtDescripServ;
        private System.Windows.Forms.Label lblDescrip;
        private System.Windows.Forms.TextBox txtCosto;
        private System.Windows.Forms.Label lblCosto;
        private System.Windows.Forms.Label lblId_Serv;
        private System.Windows.Forms.Button btnNuevoS;
        private System.Windows.Forms.Button btnGuardarS;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtBuscarEID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtBuscarDID;
        private System.Windows.Forms.Button btnActualizarS;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtBuscarSID;
        private System.Windows.Forms.Button btnAct;
        private System.Windows.Forms.Button btnNuevoC;
        private System.Windows.Forms.DataGridView dgv4;
        private System.Windows.Forms.Button Cerrar;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.DateTimePicker dtpD;
    }
}