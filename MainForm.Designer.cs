using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace AgroBadia

{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        
        private System.Windows.Forms.ToolStrip toolStripTop;
        private System.Windows.Forms.ToolStripButton tsbGuardar;
        private System.Windows.Forms.ToolStripButton tsbCancelar;

        
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageDatos;
        private System.Windows.Forms.TabPage tabPageAsociados;

        
        private System.Windows.Forms.Panel mainPanel;

        
        private System.Windows.Forms.GroupBox groupProductor;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.TextBox txtDireccion2;   
        private System.Windows.Forms.TextBox txtDireccion3;   
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;

        
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Button btnOtrasObs;

        
        private System.Windows.Forms.Label lblCupo;
        private System.Windows.Forms.TextBox txtCupo;
        private System.Windows.Forms.Label lblEntradas;
        private System.Windows.Forms.TextBox txtEntradas;
        private System.Windows.Forms.Label lblPend;
        private System.Windows.Forms.TextBox txtPend;

        
        private System.Windows.Forms.GroupBox groupLiquidacion;
        private System.Windows.Forms.Label lblLiquidKilos;
        private System.Windows.Forms.TextBox txtLiquidKilos;
        private System.Windows.Forms.Label lblLiquidFecha;
        private System.Windows.Forms.TextBox txtLiquidFecha;

        
        private System.Windows.Forms.GroupBox groupEntrega;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cbProducto;
        private System.Windows.Forms.Label lblSubProducto;
        private System.Windows.Forms.ComboBox cbSubProducto;
        private System.Windows.Forms.Label lblCertificacion;
        private System.Windows.Forms.ComboBox cbCertificacion;
        private System.Windows.Forms.RadioButton rbEntrada;
        private System.Windows.Forms.RadioButton rbSalida;
        private System.Windows.Forms.Label lblPlacaControl;
        private System.Windows.Forms.TextBox txtPlacaControl;
        private System.Windows.Forms.Label lblPlacaVeh;
        private System.Windows.Forms.TextBox txtPlacaVeh;
        private System.Windows.Forms.Label lblConduce;
        private System.Windows.Forms.TextBox txtConduce;
        private System.Windows.Forms.ComboBox cbConduceProducto; 
        private System.Windows.Forms.Label lblCajas;
        private System.Windows.Forms.TextBox txtCajas;
        private System.Windows.Forms.Label lblSacos;
        private System.Windows.Forms.TextBox txtSacos;
        private System.Windows.Forms.Label lblKilosVerde;
        private System.Windows.Forms.TextBox txtKilosVerde;
        private System.Windows.Forms.Label lblKilosSeco;
        private System.Windows.Forms.TextBox txtKilosSeco;
        private System.Windows.Forms.Label lblKilosProd;
        private System.Windows.Forms.TextBox txtKilosProd;
        private System.Windows.Forms.Label lblPesada;
        private System.Windows.Forms.TextBox txtPesada;

        
        private System.Windows.Forms.GroupBox groupUbicacion;
        private System.Windows.Forms.Label lblCalle;
        private System.Windows.Forms.TextBox txtCalle;
        private System.Windows.Forms.Label lblTunel;
        private System.Windows.Forms.TextBox txtTunel;
        private System.Windows.Forms.Label lblCaja;
        private System.Windows.Forms.TextBox txtCajaUbic;

        
        private System.Windows.Forms.Label lblImprimirDesde;
        private System.Windows.Forms.TextBox txtImprimirDesde;
        private System.Windows.Forms.Label lblImprimirHasta;
        private System.Windows.Forms.TextBox txtImprimirHasta;
        private System.Windows.Forms.Label lblEnviarA;
        private System.Windows.Forms.ComboBox cbEnviarA;
        private System.Windows.Forms.Button btnEnviar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            toolStripTop = new ToolStrip();
            tsbGuardar = new ToolStripButton();
            tsbCancelar = new ToolStripButton();
            tabControl1 = new TabControl();
            tabPageDatos = new TabPage();
            mainPanel = new Panel();
            groupProductor = new GroupBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNombres = new Label();
            txtNombres = new TextBox();
            lblApellidos = new Label();
            txtApellidos = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            txtDireccion2 = new TextBox();
            txtDireccion3 = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblObservaciones = new Label();
            btnOtrasObs = new Button();
            txtObservaciones = new TextBox();
            lblCupo = new Label();
            txtCupo = new TextBox();
            lblEntradas = new Label();
            txtEntradas = new TextBox();
            lblPend = new Label();
            txtPend = new TextBox();
            groupLiquidacion = new GroupBox();
            lblLiquidKilos = new Label();
            txtLiquidKilos = new TextBox();
            lblLiquidFecha = new Label();
            txtLiquidFecha = new TextBox();
            groupEntrega = new GroupBox();
            lblNumero = new Label();
            txtNumero = new TextBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblProducto = new Label();
            cbProducto = new ComboBox();
            lblSubProducto = new Label();
            cbSubProducto = new ComboBox();
            lblCertificacion = new Label();
            cbCertificacion = new ComboBox();
            rbEntrada = new RadioButton();
            rbSalida = new RadioButton();
            lblPlacaControl = new Label();
            txtPlacaControl = new TextBox();
            lblPlacaVeh = new Label();
            txtPlacaVeh = new TextBox();
            lblConduce = new Label();
            txtConduce = new TextBox();
            cbConduceProducto = new ComboBox();
            label1 = new Label();
            textBox1 = new TextBox();
            lblCajas = new Label();
            txtCajas = new TextBox();
            lblSacos = new Label();
            txtSacos = new TextBox();
            lblKilosVerde = new Label();
            txtKilosVerde = new TextBox();
            lblKilosSeco = new Label();
            txtKilosSeco = new TextBox();
            lblKilosProd = new Label();
            txtKilosProd = new TextBox();
            lblPesada = new Label();
            txtPesada = new TextBox();
            groupUbicacion = new GroupBox();
            lblCalle = new Label();
            txtCalle = new TextBox();
            lblTunel = new Label();
            txtTunel = new TextBox();
            lblCaja = new Label();
            txtCajaUbic = new TextBox();
            lblImprimirDesde = new Label();
            txtImprimirDesde = new TextBox();
            lblImprimirHasta = new Label();
            txtImprimirHasta = new TextBox();
            lblEnviarA = new Label();
            cbEnviarA = new ComboBox();
            btnEnviar = new Button();
            tabPageAsociados = new TabPage();
            toolStripTop.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPageDatos.SuspendLayout();
            mainPanel.SuspendLayout();
            groupProductor.SuspendLayout();
            groupLiquidacion.SuspendLayout();
            groupEntrega.SuspendLayout();
            groupUbicacion.SuspendLayout();
            SuspendLayout();
             
            toolStripTop.GripStyle = ToolStripGripStyle.Hidden;
            toolStripTop.ImageScalingSize = new Size(24, 24);
            toolStripTop.Items.AddRange(new ToolStripItem[] { tsbGuardar, tsbCancelar });
            toolStripTop.Location = new Point(0, 0);
            toolStripTop.Name = "toolStripTop";
            toolStripTop.Size = new Size(1183, 47);
            toolStripTop.TabIndex = 0;
             
            tsbGuardar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbGuardar.Font = new System.Drawing.Font("Segoe UI", 14F, FontStyle.Bold);
            tsbGuardar.ForeColor = Color.Green;
            tsbGuardar.Name = "tsbGuardar";
            tsbGuardar.Size = new Size(60, 42);
            tsbGuardar.Text = "✔";
            tsbGuardar.ToolTipText = "Grabar cambios";
            tsbGuardar.Click += btnGuardar_Click;
            
            tsbCancelar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbCancelar.Font = new System.Drawing.Font("Segoe UI", 14F, FontStyle.Bold);
            tsbCancelar.ForeColor = Color.Red;
            tsbCancelar.Name = "tsbCancelar";
            tsbCancelar.Size = new Size(60, 42);
            tsbCancelar.Text = "✖";
            tsbCancelar.ToolTipText = "Cancelar";
            tsbCancelar.Click += btnCancelar_Click;
             
            tabControl1.Controls.Add(tabPageDatos);
            tabControl1.Controls.Add(tabPageAsociados);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1183, 730);
            tabControl1.TabIndex = 1;
             
            tabPageDatos.Controls.Add(mainPanel);
            tabPageDatos.Location = new Point(4, 34);
            tabPageDatos.Name = "tabPageDatos";
            tabPageDatos.Size = new Size(1175, 692);
            tabPageDatos.TabIndex = 0;
            tabPageDatos.Text = "Datos";
            
            mainPanel.AutoScroll = true;
            mainPanel.Controls.Add(groupProductor);
            mainPanel.Controls.Add(lblObservaciones);
            mainPanel.Controls.Add(btnOtrasObs);
            mainPanel.Controls.Add(txtObservaciones);
            mainPanel.Controls.Add(lblCupo);
            mainPanel.Controls.Add(txtCupo);
            mainPanel.Controls.Add(lblEntradas);
            mainPanel.Controls.Add(txtEntradas);
            mainPanel.Controls.Add(lblPend);
            mainPanel.Controls.Add(txtPend);
            mainPanel.Controls.Add(groupLiquidacion);
            mainPanel.Controls.Add(groupEntrega);
            mainPanel.Controls.Add(groupUbicacion);
            mainPanel.Controls.Add(lblImprimirDesde);
            mainPanel.Controls.Add(txtImprimirDesde);
            mainPanel.Controls.Add(lblImprimirHasta);
            mainPanel.Controls.Add(txtImprimirHasta);
            mainPanel.Controls.Add(lblEnviarA);
            mainPanel.Controls.Add(cbEnviarA);
            mainPanel.Controls.Add(btnEnviar);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1175, 692);
            mainPanel.TabIndex = 0;
            
            groupProductor.Controls.Add(lblCodigo);
            groupProductor.Controls.Add(txtCodigo);
            groupProductor.Controls.Add(lblNombres);
            groupProductor.Controls.Add(txtNombres);
            groupProductor.Controls.Add(lblApellidos);
            groupProductor.Controls.Add(txtApellidos);
            groupProductor.Controls.Add(lblDireccion);
            groupProductor.Controls.Add(txtDireccion);
            groupProductor.Controls.Add(txtDireccion2);
            groupProductor.Controls.Add(txtDireccion3);
            groupProductor.Controls.Add(lblTelefono);
            groupProductor.Controls.Add(txtTelefono);
            groupProductor.Location = new Point(8, 28);
            groupProductor.Name = "groupProductor";
            groupProductor.Size = new Size(520, 314);
            groupProductor.TabIndex = 0;
            groupProductor.TabStop = false;
            groupProductor.Text = "Productor";
             
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(14, 43);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(71, 25);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código";
            
            txtCodigo.Location = new Point(95, 37);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(240, 31);
            txtCodigo.TabIndex = 1;
            
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(7, 74);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(86, 25);
            lblNombres.TabIndex = 3;
            lblNombres.Text = "Nombres";
             
            txtNombres.Location = new Point(95, 74);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(390, 31);
            txtNombres.TabIndex = 4;
             
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(7, 111);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(86, 25);
            lblApellidos.TabIndex = 5;
            lblApellidos.Text = "Apellidos";
             
            txtApellidos.Location = new Point(95, 111);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(390, 31);
            txtApellidos.TabIndex = 6;
            
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(7, 148);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(85, 25);
            lblDireccion.TabIndex = 7;
            lblDireccion.Text = "Dirección";
            
            txtDireccion.Location = new Point(95, 148);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(390, 31);
            txtDireccion.TabIndex = 8;
            
            txtDireccion2.Location = new Point(95, 170);
            txtDireccion2.Name = "txtDireccion2";
            txtDireccion2.Size = new Size(390, 31);
            txtDireccion2.TabIndex = 9;
            
            txtDireccion3.Location = new Point(95, 197);
            txtDireccion3.Name = "txtDireccion3";
            txtDireccion3.Size = new Size(390, 31);
            txtDireccion3.TabIndex = 10;
            
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(7, 238);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(79, 25);
            lblTelefono.TabIndex = 11;
            lblTelefono.Text = "Teléfono";
            
            txtTelefono.Location = new Point(97, 235);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(180, 31);
            txtTelefono.TabIndex = 12;
            
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(10, 349);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(128, 25);
            lblObservaciones.TabIndex = 1;
            lblObservaciones.Text = "Observaciones";
            
            btnOtrasObs.Location = new Point(330, 349);
            btnOtrasObs.Name = "btnOtrasObs";
            btnOtrasObs.Size = new Size(200, 32);
            btnOtrasObs.TabIndex = 2;
            btnOtrasObs.Text = "Otras observaciones";
            btnOtrasObs.Click += btnOtrasObs_Click;
            
            txtObservaciones.Location = new Point(10, 387);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.ScrollBars = ScrollBars.Vertical;
            txtObservaciones.Size = new Size(520, 100);
            txtObservaciones.TabIndex = 3;
            
            lblCupo.AutoSize = true;
            lblCupo.Location = new Point(15, 520);
            lblCupo.Name = "lblCupo";
            lblCupo.Size = new Size(55, 25);
            lblCupo.TabIndex = 4;
            lblCupo.Text = "Cupo";
            
            txtCupo.Location = new Point(76, 517);
            txtCupo.Name = "txtCupo";
            txtCupo.Size = new Size(80, 31);
            txtCupo.TabIndex = 5;
            
            lblEntradas.AutoSize = true;
            lblEntradas.Location = new Point(164, 520);
            lblEntradas.Name = "lblEntradas";
            lblEntradas.Size = new Size(80, 25);
            lblEntradas.TabIndex = 6;
            lblEntradas.Text = "Entradas";
            lblEntradas.Click += lblEntradas_Click;
            
            txtEntradas.Location = new Point(250, 517);
            txtEntradas.Name = "txtEntradas";
            txtEntradas.Size = new Size(80, 31);
            txtEntradas.TabIndex = 7;
            
            lblPend.AutoSize = true;
            lblPend.Location = new Point(352, 517);
            lblPend.Name = "lblPend";
            lblPend.Size = new Size(55, 25);
            lblPend.TabIndex = 8;
            lblPend.Text = "Pend.";
            lblPend.Click += lblPend_Click;
            
            txtPend.Location = new Point(413, 517);
            txtPend.Name = "txtPend";
            txtPend.Size = new Size(80, 31);
            txtPend.TabIndex = 9;
            
            groupLiquidacion.Controls.Add(lblLiquidKilos);
            groupLiquidacion.Controls.Add(txtLiquidKilos);
            groupLiquidacion.Controls.Add(lblLiquidFecha);
            groupLiquidacion.Controls.Add(txtLiquidFecha);
            groupLiquidacion.Location = new Point(19, 554);
            groupLiquidacion.Name = "groupLiquidacion";
            groupLiquidacion.Size = new Size(520, 80);
            groupLiquidacion.TabIndex = 10;
            groupLiquidacion.TabStop = false;
            groupLiquidacion.Text = "Liquidación";
             
            lblLiquidKilos.AutoSize = true;
            lblLiquidKilos.Location = new Point(23, 39);
            lblLiquidKilos.Name = "lblLiquidKilos";
            lblLiquidKilos.Size = new Size(49, 25);
            lblLiquidKilos.TabIndex = 0;
            lblLiquidKilos.Text = "Kilos";
            
            txtLiquidKilos.Location = new Point(78, 36);
            txtLiquidKilos.Name = "txtLiquidKilos";
            txtLiquidKilos.Size = new Size(130, 31);
            txtLiquidKilos.TabIndex = 1;
            
            lblLiquidFecha.AutoSize = true;
            lblLiquidFecha.Location = new Point(214, 39);
            lblLiquidFecha.Name = "lblLiquidFecha";
            lblLiquidFecha.Size = new Size(57, 25);
            lblLiquidFecha.TabIndex = 2;
            lblLiquidFecha.Text = "Fecha";
            lblLiquidFecha.Click += lblLiquidFecha_Click;
            
            txtLiquidFecha.Location = new Point(277, 36);
            txtLiquidFecha.Name = "txtLiquidFecha";
            txtLiquidFecha.Size = new Size(200, 31);
            txtLiquidFecha.TabIndex = 3;
            
            groupEntrega.Controls.Add(lblNumero);
            groupEntrega.Controls.Add(txtNumero);
            groupEntrega.Controls.Add(lblFecha);
            groupEntrega.Controls.Add(dtpFecha);
            groupEntrega.Controls.Add(lblProducto);
            groupEntrega.Controls.Add(cbProducto);
            groupEntrega.Controls.Add(lblSubProducto);
            groupEntrega.Controls.Add(cbSubProducto);
            groupEntrega.Controls.Add(lblCertificacion);
            groupEntrega.Controls.Add(cbCertificacion);
            groupEntrega.Controls.Add(rbEntrada);
            groupEntrega.Controls.Add(rbSalida);
            groupEntrega.Controls.Add(lblPlacaControl);
            groupEntrega.Controls.Add(txtPlacaControl);
            groupEntrega.Controls.Add(lblPlacaVeh);
            groupEntrega.Controls.Add(txtPlacaVeh);
            groupEntrega.Controls.Add(lblConduce);
            groupEntrega.Controls.Add(txtConduce);
            groupEntrega.Controls.Add(cbConduceProducto);
            groupEntrega.Controls.Add(label1);
            groupEntrega.Controls.Add(textBox1);
            groupEntrega.Controls.Add(lblCajas);
            groupEntrega.Controls.Add(txtCajas);
            groupEntrega.Controls.Add(lblSacos);
            groupEntrega.Controls.Add(txtSacos);
            groupEntrega.Controls.Add(lblKilosVerde);
            groupEntrega.Controls.Add(txtKilosVerde);
            groupEntrega.Controls.Add(lblKilosSeco);
            groupEntrega.Controls.Add(txtKilosSeco);
            groupEntrega.Controls.Add(lblKilosProd);
            groupEntrega.Controls.Add(txtKilosProd);
            groupEntrega.Controls.Add(lblPesada);
            groupEntrega.Controls.Add(txtPesada);
            groupEntrega.Location = new Point(545, 28);
            groupEntrega.Name = "groupEntrega";
            groupEntrega.Size = new Size(597, 499);
            groupEntrega.TabIndex = 11;
            groupEntrega.TabStop = false;
            groupEntrega.Text = "Entrega";
            groupEntrega.Enter += groupEntrega_Enter;
            
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(47, 36);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(77, 25);
            lblNumero.TabIndex = 2;
            lblNumero.Text = "Numero";
            
            txtNumero.Location = new Point(173, 30);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(169, 31);
            txtNumero.TabIndex = 3;
            txtNumero.TextChanged += txtNumero_TextChanged;
            
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(0, 77);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(124, 25);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha Emisión";
            
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(173, 71);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(170, 31);
            dtpFecha.TabIndex = 5;
            
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(39, 120);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(85, 25);
            lblProducto.TabIndex = 6;
            lblProducto.Text = "Producto";
            
            cbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProducto.Items.AddRange(new object[] { "CACAO", "CAFÉ", "OTRO" });
            cbProducto.Location = new Point(174, 112);
            cbProducto.Name = "cbProducto";
            cbProducto.Size = new Size(377, 33);
            cbProducto.TabIndex = 7;
            
            lblSubProducto.AutoSize = true;
            lblSubProducto.Location = new Point(0, 154);
            lblSubProducto.Name = "lblSubProducto";
            lblSubProducto.Size = new Size(124, 25);
            lblSubProducto.TabIndex = 8;
            lblSubProducto.Text = "Sub-producto";
             
            cbSubProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSubProducto.Items.AddRange(new object[] { "CACAO VERDE", "CACAO FERMENTADO" });
            cbSubProducto.Location = new Point(175, 151);
            cbSubProducto.Name = "cbSubProducto";
            cbSubProducto.Size = new Size(378, 33);
            cbSubProducto.TabIndex = 9;
             
            lblCertificacion.AutoSize = true;
            lblCertificacion.Location = new Point(6, 203);
            lblCertificacion.Name = "lblCertificacion";
            lblCertificacion.Size = new Size(108, 25);
            lblCertificacion.TabIndex = 10;
            lblCertificacion.Text = "Certificación";
            lblCertificacion.Click += lblCertificacion_Click;
            
            cbCertificacion.Location = new Point(120, 199);
            cbCertificacion.Name = "cbCertificacion";
            cbCertificacion.Size = new Size(180, 33);
            cbCertificacion.TabIndex = 11;
            
            rbEntrada.AutoSize = true;
            rbEntrada.Checked = true;
            rbEntrada.Location = new Point(365, 203);
            rbEntrada.Name = "rbEntrada";
            rbEntrada.Size = new Size(97, 29);
            rbEntrada.TabIndex = 12;
            rbEntrada.TabStop = true;
            rbEntrada.Text = "Entrada";
            
            rbSalida.AutoSize = true;
            rbSalida.Location = new Point(468, 203);
            rbSalida.Name = "rbSalida";
            rbSalida.Size = new Size(84, 29);
            rbSalida.TabIndex = 13;
            rbSalida.Text = "Salida";
            
            lblPlacaControl.AutoSize = true;
            lblPlacaControl.Location = new Point(0, 241);
            lblPlacaControl.Name = "lblPlacaControl";
            lblPlacaControl.Size = new Size(116, 25);
            lblPlacaControl.TabIndex = 14;
            lblPlacaControl.Text = "Placa Control";
            lblPlacaControl.Click += lblPlacaControl_Click;
            
            txtPlacaControl.Location = new Point(122, 238);
            txtPlacaControl.Name = "txtPlacaControl";
            txtPlacaControl.Size = new Size(130, 31);
            txtPlacaControl.TabIndex = 15;
            
            lblPlacaVeh.AutoSize = true;
            lblPlacaVeh.Location = new Point(258, 241);
            lblPlacaVeh.Name = "lblPlacaVeh";
            lblPlacaVeh.Size = new Size(123, 25);
            lblPlacaVeh.TabIndex = 16;
            lblPlacaVeh.Text = "Placa Vehiculo";
            
            txtPlacaVeh.Location = new Point(387, 238);
            txtPlacaVeh.Name = "txtPlacaVeh";
            txtPlacaVeh.Size = new Size(160, 31);
            txtPlacaVeh.TabIndex = 17;
            
            lblConduce.AutoSize = true;
            lblConduce.Location = new Point(12, 289);
            lblConduce.Name = "lblConduce";
            lblConduce.Size = new Size(82, 25);
            lblConduce.TabIndex = 18;
            lblConduce.Text = "Conduce";
             
            txtConduce.Location = new Point(99, 283);
            txtConduce.Name = "txtConduce";
            txtConduce.Size = new Size(130, 31);
            txtConduce.TabIndex = 19;
            
            cbConduceProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cbConduceProducto.Items.AddRange(new object[] { "CACAO", "CAFÉ", "OTRO" });
            cbConduceProducto.Location = new Point(259, 283);
            cbConduceProducto.Name = "cbConduceProducto";
            cbConduceProducto.Size = new Size(260, 33);
            cbConduceProducto.TabIndex = 20;
            
            label1.AutoSize = true;
            label1.Location = new Point(6, 342);
            label1.Name = "label1";
            label1.Size = new Size(96, 25);
            label1.TabIndex = 21;
            label1.Text = "Conductor";
            
            textBox1.Location = new Point(104, 336);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(415, 31);
            textBox1.TabIndex = 22;
            
            lblCajas.AutoSize = true;
            lblCajas.Location = new Point(14, 429);
            lblCajas.Name = "lblCajas";
            lblCajas.Size = new Size(53, 25);
            lblCajas.TabIndex = 23;
            lblCajas.Text = "Cajas";
            
            txtCajas.Location = new Point(104, 421);
            txtCajas.Name = "txtCajas";
            txtCajas.Size = new Size(110, 31);
            txtCajas.TabIndex = 24;
            txtCajas.TextAlign = HorizontalAlignment.Right;
            
            lblSacos.AutoSize = true;
            lblSacos.Location = new Point(280, 456);
            lblSacos.Name = "lblSacos";
            lblSacos.Size = new Size(58, 25);
            lblSacos.TabIndex = 25;
            lblSacos.Text = "Sacos";
            
            txtSacos.Location = new Point(390, 453);
            txtSacos.Name = "txtSacos";
            txtSacos.Size = new Size(120, 31);
            txtSacos.TabIndex = 26;
            txtSacos.TextAlign = HorizontalAlignment.Right;
            
            lblKilosVerde.AutoSize = true;
            lblKilosVerde.Location = new Point(0, 468);
            lblKilosVerde.Name = "lblKilosVerde";
            lblKilosVerde.Size = new Size(98, 25);
            lblKilosVerde.TabIndex = 27;
            lblKilosVerde.Text = "Kilos verde";
            
            txtKilosVerde.Location = new Point(104, 462);
            txtKilosVerde.Name = "txtKilosVerde";
            txtKilosVerde.Size = new Size(110, 31);
            txtKilosVerde.TabIndex = 28;
            txtKilosVerde.TextAlign = HorizontalAlignment.Right;
            
            lblKilosSeco.AutoSize = true;
            lblKilosSeco.Location = new Point(260, 422);
            lblKilosSeco.Name = "lblKilosSeco";
            lblKilosSeco.Size = new Size(90, 25);
            lblKilosSeco.TabIndex = 29;
            lblKilosSeco.Text = "Kilos seco";
            
            txtKilosSeco.Location = new Point(400, 378);
            txtKilosSeco.Name = "txtKilosSeco";
            txtKilosSeco.Size = new Size(110, 31);
            txtKilosSeco.TabIndex = 30;
            txtKilosSeco.TextAlign = HorizontalAlignment.Right;
            
            lblKilosProd.AutoSize = true;
            lblKilosProd.Location = new Point(6, 387);
            lblKilosProd.Name = "lblKilosProd";
            lblKilosProd.Size = new Size(96, 25);
            lblKilosProd.TabIndex = 31;
            lblKilosProd.Text = "Kilos Prod.";
            
            txtKilosProd.Location = new Point(104, 384);
            txtKilosProd.Name = "txtKilosProd";
            txtKilosProd.Size = new Size(110, 31);
            txtKilosProd.TabIndex = 32;
            
            lblPesada.AutoSize = true;
            lblPesada.Location = new Point(267, 384);
            lblPesada.Name = "lblPesada";
            lblPesada.Size = new Size(83, 25);
            lblPesada.TabIndex = 33;
            lblPesada.Text = "Pesada #";
            lblPesada.Click += lblPesada_Click;
            
            txtPesada.Location = new Point(360, 416);
            txtPesada.Name = "txtPesada";
            txtPesada.Size = new Size(150, 31);
            txtPesada.TabIndex = 34;
            
            groupUbicacion.Controls.Add(lblCalle);
            groupUbicacion.Controls.Add(txtCalle);
            groupUbicacion.Controls.Add(lblTunel);
            groupUbicacion.Controls.Add(txtTunel);
            groupUbicacion.Controls.Add(lblCaja);
            groupUbicacion.Controls.Add(txtCajaUbic);
            groupUbicacion.Location = new Point(545, 554);
            groupUbicacion.Name = "groupUbicacion";
            groupUbicacion.Size = new Size(581, 80);
            groupUbicacion.TabIndex = 12;
            groupUbicacion.TabStop = false;
            groupUbicacion.Text = "Ubicación del Proceso";
            
            lblCalle.AutoSize = true;
            lblCalle.Location = new Point(14, 36);
            lblCalle.Name = "lblCalle";
            lblCalle.Size = new Size(49, 25);
            lblCalle.TabIndex = 0;
            lblCalle.Text = "Calle";
            lblCalle.Click += lblCalle_Click;
             
            txtCalle.Location = new Point(69, 30);
            txtCalle.Name = "txtCalle";
            txtCalle.Size = new Size(100, 31);
            txtCalle.TabIndex = 1;
            txtCalle.TextChanged += txtCalle_TextChanged;
             
            lblTunel.AutoSize = true;
            lblTunel.Location = new Point(175, 33);
            lblTunel.Name = "lblTunel";
            lblTunel.Size = new Size(54, 25);
            lblTunel.TabIndex = 2;
            lblTunel.Text = "Tunel";
            lblTunel.Click += lblTunel_Click;
             
            txtTunel.Location = new Point(238, 30);
            txtTunel.Name = "txtTunel";
            txtTunel.Size = new Size(100, 31);
            txtTunel.TabIndex = 3;
            
            lblCaja.AutoSize = true;
            lblCaja.Location = new Point(355, 28);
            lblCaja.Name = "lblCaja";
            lblCaja.Size = new Size(45, 25);
            lblCaja.TabIndex = 4;
            lblCaja.Text = "Caja";
            
            txtCajaUbic.Location = new Point(419, 30);
            txtCajaUbic.Name = "txtCajaUbic";
            txtCajaUbic.Size = new Size(100, 31);
            txtCajaUbic.TabIndex = 5;
            txtCajaUbic.TextChanged += txtCajaUbic_TextChanged;
           
            lblImprimirDesde.AutoSize = true;
            lblImprimirDesde.Location = new Point(22, 654);
            lblImprimirDesde.Name = "lblImprimirDesde";
            lblImprimirDesde.Size = new Size(137, 25);
            lblImprimirDesde.TabIndex = 13;
            lblImprimirDesde.Text = "Imprimir: desde";
             
            txtImprimirDesde.Location = new Point(184, 651);
            txtImprimirDesde.Name = "txtImprimirDesde";
            txtImprimirDesde.Size = new Size(90, 31);
            txtImprimirDesde.TabIndex = 14;
             
            lblImprimirHasta.AutoSize = true;
            lblImprimirHasta.Location = new Point(311, 654);
            lblImprimirHasta.Name = "lblImprimirHasta";
            lblImprimirHasta.Size = new Size(54, 25);
            lblImprimirHasta.TabIndex = 15;
            lblImprimirHasta.Text = "hasta";
            
            txtImprimirHasta.Location = new Point(385, 648);
            txtImprimirHasta.Name = "txtImprimirHasta";
            txtImprimirHasta.Size = new Size(90, 31);
            txtImprimirHasta.TabIndex = 16;
            
            lblEnviarA.AutoSize = true;
            lblEnviarA.Location = new Point(545, 648);
            lblEnviarA.Name = "lblEnviarA";
            lblEnviarA.Size = new Size(73, 25);
            lblEnviarA.TabIndex = 17;
            lblEnviarA.Text = "Enviar a";
            
            cbEnviarA.Items.AddRange(new object[] { "Departamento A", "Depto. B" });
            cbEnviarA.Location = new Point(625, 640);
            cbEnviarA.Name = "cbEnviarA";
            cbEnviarA.Size = new Size(270, 33);
            cbEnviarA.TabIndex = 18;
            
            btnEnviar.Location = new Point(945, 640);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(80, 33);
            btnEnviar.TabIndex = 19;
            btnEnviar.Text = "Enviar";
            btnEnviar.Click += btnEnviar_Click;
            
            tabPageAsociados.Location = new Point(4, 34);
            tabPageAsociados.Name = "tabPageAsociados";
            tabPageAsociados.Size = new Size(1175, 692);
            tabPageAsociados.TabIndex = 1;
            tabPageAsociados.Text = "Asociados";
            
            ClientSize = new Size(1183, 730);
            Controls.Add(toolStripTop);
            Controls.Add(tabControl1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Centro de Fermentación y Secado";
            toolStripTop.ResumeLayout(false);
            toolStripTop.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPageDatos.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            groupProductor.ResumeLayout(false);
            groupProductor.PerformLayout();
            groupLiquidacion.ResumeLayout(false);
            groupLiquidacion.PerformLayout();
            groupEntrega.ResumeLayout(false);
            groupEntrega.PerformLayout();
            groupUbicacion.ResumeLayout(false);
            groupUbicacion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private TextBox textBox1;
    }
}
