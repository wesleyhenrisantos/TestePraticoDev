using System.Windows.Forms;
using System.Drawing;

namespace TestePraticoDevCSharp.Forms
{
    partial class OrdemServicoEdicaoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrdemServicoEdicaoForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btn_Minimizar = new System.Windows.Forms.PictureBox();
            this.btn_Fechar = new System.Windows.Forms.PictureBox();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.tblFiltros = new System.Windows.Forms.TableLayoutPanel();
            this.pLeftFilters = new System.Windows.Forms.Panel();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblClienteId = new System.Windows.Forms.Label();
            this.txtClienteId = new System.Windows.Forms.TextBox();
            this.btnPesquisarCliente = new System.Windows.Forms.Button();
            this.pCenterFilters = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblObservacao = new System.Windows.Forms.Label();
            this.txtObservacao = new System.Windows.Forms.TextBox();
            this.pRightFilters = new System.Windows.Forms.Panel();
            this.lblVersao = new System.Windows.Forms.Label();
            this.txtVersao = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblUsuarioCaption = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.pnlItens = new System.Windows.Forms.Panel();
            this.lblServicoId = new System.Windows.Forms.Label();
            this.txtServicoId = new System.Windows.Forms.TextBox();
            this.btnPesquisarServico = new System.Windows.Forms.Button();
            this.lblQtd = new System.Windows.Forms.Label();
            this.txtQtd = new System.Windows.Forms.TextBox();
            this.lblValorUnit = new System.Windows.Forms.Label();
            this.txtValorUnit = new System.Windows.Forms.TextBox();
            this.lblImposto = new System.Windows.Forms.Label();
            this.txtImposto = new System.Windows.Forms.TextBox();
            this.btnAdicionarItem = new System.Windows.Forms.Button();
            this.btnRemoverItem = new System.Windows.Forms.Button();
            this.gridItens = new System.Windows.Forms.DataGridView();
            this.pnlAcoes = new System.Windows.Forms.Panel();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnConcluir = new System.Windows.Forms.Button();
            this.btnCancelarOS = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Minimizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Fechar)).BeginInit();
            this.pnlFiltros.SuspendLayout();
            this.tblFiltros.SuspendLayout();
            this.pLeftFilters.SuspendLayout();
            this.pCenterFilters.SuspendLayout();
            this.pRightFilters.SuspendLayout();
            this.pnlItens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridItens)).BeginInit();
            this.pnlAcoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.LightBlue;
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.btn_Minimizar);
            this.pnlTop.Controls.Add(this.btn_Fechar);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1156, 36);
            this.pnlTop.TabIndex = 3;
            this.pnlTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDown);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 6);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(247, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Ordem de Serviço - Edição";
            // 
            // btn_Minimizar
            // 
            this.btn_Minimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Minimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Minimizar.Image = ((System.Drawing.Image)(resources.GetObject("btn_Minimizar.Image")));
            this.btn_Minimizar.Location = new System.Drawing.Point(1091, 8);
            this.btn_Minimizar.Name = "btn_Minimizar";
            this.btn_Minimizar.Size = new System.Drawing.Size(23, 20);
            this.btn_Minimizar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_Minimizar.TabIndex = 1;
            this.btn_Minimizar.TabStop = false;
            this.btn_Minimizar.Click += new System.EventHandler(this.btn_Minimizar_Click);
            // 
            // btn_Fechar
            // 
            this.btn_Fechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Fechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Fechar.Image = ((System.Drawing.Image)(resources.GetObject("btn_Fechar.Image")));
            this.btn_Fechar.Location = new System.Drawing.Point(1120, 8);
            this.btn_Fechar.Name = "btn_Fechar";
            this.btn_Fechar.Size = new System.Drawing.Size(23, 20);
            this.btn_Fechar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btn_Fechar.TabIndex = 2;
            this.btn_Fechar.TabStop = false;
            this.btn_Fechar.Click += new System.EventHandler(this.btn_Fechar_Click);
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFiltros.Controls.Add(this.tblFiltros);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 36);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1156, 174);
            this.pnlFiltros.TabIndex = 2;
            // 
            // tblFiltros
            // 
            this.tblFiltros.ColumnCount = 3;
            this.tblFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tblFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tblFiltros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblFiltros.Controls.Add(this.pLeftFilters, 0, 0);
            this.tblFiltros.Controls.Add(this.pCenterFilters, 1, 0);
            this.tblFiltros.Controls.Add(this.pRightFilters, 2, 0);
            this.tblFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblFiltros.Location = new System.Drawing.Point(0, 0);
            this.tblFiltros.Name = "tblFiltros";
            this.tblFiltros.Padding = new System.Windows.Forms.Padding(8);
            this.tblFiltros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 158F));
            this.tblFiltros.Size = new System.Drawing.Size(1156, 174);
            this.tblFiltros.TabIndex = 0;
            // 
            // pLeftFilters
            // 
            this.pLeftFilters.Controls.Add(this.lblId);
            this.pLeftFilters.Controls.Add(this.txtId);
            this.pLeftFilters.Controls.Add(this.lblClienteId);
            this.pLeftFilters.Controls.Add(this.txtClienteId);
            this.pLeftFilters.Controls.Add(this.btnPesquisarCliente);
            this.pLeftFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pLeftFilters.Location = new System.Drawing.Point(11, 11);
            this.pLeftFilters.Name = "pLeftFilters";
            this.pLeftFilters.Padding = new System.Windows.Forms.Padding(8);
            this.pLeftFilters.Size = new System.Drawing.Size(450, 152);
            this.pLeftFilters.TabIndex = 0;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 12.25F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.LightBlue;
            this.lblId.Location = new System.Drawing.Point(8, 8);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(26, 23);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "Id";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(8, 44);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(120, 20);
            this.txtId.TabIndex = 1;
            // 
            // lblClienteId
            // 
            this.lblClienteId.AutoSize = true;
            this.lblClienteId.Font = new System.Drawing.Font("Segoe UI", 12.25F, System.Drawing.FontStyle.Bold);
            this.lblClienteId.ForeColor = System.Drawing.Color.LightBlue;
            this.lblClienteId.Location = new System.Drawing.Point(140, 8);
            this.lblClienteId.Name = "lblClienteId";
            this.lblClienteId.Size = new System.Drawing.Size(89, 23);
            this.lblClienteId.TabIndex = 2;
            this.lblClienteId.Text = "Cliente ID";
            // 
            // txtClienteId
            // 
            this.txtClienteId.Location = new System.Drawing.Point(140, 44);
            this.txtClienteId.Name = "txtClienteId";
            this.txtClienteId.Size = new System.Drawing.Size(120, 20);
            this.txtClienteId.TabIndex = 3;
            // 
            // btnPesquisarCliente
            // 
            this.btnPesquisarCliente.BackColor = System.Drawing.Color.LightBlue;
            this.btnPesquisarCliente.FlatAppearance.BorderSize = 0;
            this.btnPesquisarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPesquisarCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnPesquisarCliente.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnPesquisarCliente.Location = new System.Drawing.Point(266, 40);
            this.btnPesquisarCliente.Name = "btnPesquisarCliente";
            this.btnPesquisarCliente.Size = new System.Drawing.Size(90, 28);
            this.btnPesquisarCliente.TabIndex = 4;
            this.btnPesquisarCliente.Text = "Pesquisar";
            this.btnPesquisarCliente.UseVisualStyleBackColor = false;
            this.btnPesquisarCliente.Click += new System.EventHandler(this.btnPesquisarCliente_Click);
            // 
            // pCenterFilters
            // 
            this.pCenterFilters.Controls.Add(this.lblStatus);
            this.pCenterFilters.Controls.Add(this.cmbStatus);
            this.pCenterFilters.Controls.Add(this.lblObservacao);
            this.pCenterFilters.Controls.Add(this.txtObservacao);
            this.pCenterFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pCenterFilters.Location = new System.Drawing.Point(467, 11);
            this.pCenterFilters.Name = "pCenterFilters";
            this.pCenterFilters.Padding = new System.Windows.Forms.Padding(8);
            this.pCenterFilters.Size = new System.Drawing.Size(450, 152);
            this.pCenterFilters.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12.25F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.LightBlue;
            this.lblStatus.Location = new System.Drawing.Point(8, 8);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(60, 23);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Location = new System.Drawing.Point(8, 44);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(260, 21);
            this.cmbStatus.TabIndex = 1;
            // 
            // lblObservacao
            // 
            this.lblObservacao.AutoSize = true;
            this.lblObservacao.Font = new System.Drawing.Font("Segoe UI", 12.25F, System.Drawing.FontStyle.Bold);
            this.lblObservacao.ForeColor = System.Drawing.Color.LightBlue;
            this.lblObservacao.Location = new System.Drawing.Point(8, 84);
            this.lblObservacao.Name = "lblObservacao";
            this.lblObservacao.Size = new System.Drawing.Size(103, 23);
            this.lblObservacao.TabIndex = 2;
            this.lblObservacao.Text = "Observação";
            // 
            // txtObservacao
            // 
            this.txtObservacao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservacao.Location = new System.Drawing.Point(8, 120);
            this.txtObservacao.Name = "txtObservacao";
            this.txtObservacao.Size = new System.Drawing.Size(434, 20);
            this.txtObservacao.TabIndex = 3;
            // 
            // pRightFilters
            // 
            this.pRightFilters.Controls.Add(this.lblVersao);
            this.pRightFilters.Controls.Add(this.txtVersao);
            this.pRightFilters.Controls.Add(this.lblTotal);
            this.pRightFilters.Controls.Add(this.txtTotal);
            this.pRightFilters.Controls.Add(this.lblUsuarioCaption);
            this.pRightFilters.Controls.Add(this.lblUsuario);
            this.pRightFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pRightFilters.Location = new System.Drawing.Point(923, 11);
            this.pRightFilters.Name = "pRightFilters";
            this.pRightFilters.Padding = new System.Windows.Forms.Padding(8);
            this.pRightFilters.Size = new System.Drawing.Size(222, 152);
            this.pRightFilters.TabIndex = 2;
            // 
            // lblVersao
            // 
            this.lblVersao.AutoSize = true;
            this.lblVersao.Font = new System.Drawing.Font("Segoe UI", 12.25F, System.Drawing.FontStyle.Bold);
            this.lblVersao.ForeColor = System.Drawing.Color.LightBlue;
            this.lblVersao.Location = new System.Drawing.Point(8, 8);
            this.lblVersao.Name = "lblVersao";
            this.lblVersao.Size = new System.Drawing.Size(62, 23);
            this.lblVersao.TabIndex = 0;
            this.lblVersao.Text = "Versão";
            // 
            // txtVersao
            // 
            this.txtVersao.Location = new System.Drawing.Point(8, 44);
            this.txtVersao.Name = "txtVersao";
            this.txtVersao.Size = new System.Drawing.Size(80, 20);
            this.txtVersao.TabIndex = 1;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12.25F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.LightBlue;
            this.lblTotal.Location = new System.Drawing.Point(100, 8);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(49, 23);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Total";
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(100, 44);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(80, 20);
            this.txtTotal.TabIndex = 3;
            // 
            // lblUsuarioCaption
            // 
            this.lblUsuarioCaption.AutoSize = true;
            this.lblUsuarioCaption.Font = new System.Drawing.Font("Segoe UI", 12.25F, System.Drawing.FontStyle.Bold);
            this.lblUsuarioCaption.ForeColor = System.Drawing.Color.LightBlue;
            this.lblUsuarioCaption.Location = new System.Drawing.Point(8, 84);
            this.lblUsuarioCaption.Name = "lblUsuarioCaption";
            this.lblUsuarioCaption.Size = new System.Drawing.Size(70, 23);
            this.lblUsuarioCaption.TabIndex = 4;
            this.lblUsuarioCaption.Text = "Usuário";
            // 
            // lblUsuario
            // 
            this.lblUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblUsuario.Location = new System.Drawing.Point(9, 117);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(206, 23);
            this.lblUsuario.TabIndex = 5;
            // 
            // pnlItens
            // 
            this.pnlItens.BackColor = System.Drawing.Color.White;
            this.pnlItens.Controls.Add(this.lblServicoId);
            this.pnlItens.Controls.Add(this.txtServicoId);
            this.pnlItens.Controls.Add(this.btnPesquisarServico);
            this.pnlItens.Controls.Add(this.lblQtd);
            this.pnlItens.Controls.Add(this.txtQtd);
            this.pnlItens.Controls.Add(this.lblValorUnit);
            this.pnlItens.Controls.Add(this.txtValorUnit);
            this.pnlItens.Controls.Add(this.lblImposto);
            this.pnlItens.Controls.Add(this.txtImposto);
            this.pnlItens.Controls.Add(this.btnAdicionarItem);
            this.pnlItens.Controls.Add(this.btnRemoverItem);
            this.pnlItens.Location = new System.Drawing.Point(0, 210);
            this.pnlItens.Name = "pnlItens";
            this.pnlItens.Size = new System.Drawing.Size(1156, 46);
            this.pnlItens.TabIndex = 1;
            // 
            // lblServicoId
            // 
            this.lblServicoId.AutoSize = true;
            this.lblServicoId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblServicoId.ForeColor = System.Drawing.Color.LightBlue;
            this.lblServicoId.Location = new System.Drawing.Point(9, 11);
            this.lblServicoId.Name = "lblServicoId";
            this.lblServicoId.Size = new System.Drawing.Size(71, 17);
            this.lblServicoId.TabIndex = 0;
            this.lblServicoId.Text = "Serviço ID";
            // 
            // txtServicoId
            // 
            this.txtServicoId.Location = new System.Drawing.Point(85, 10);
            this.txtServicoId.Name = "txtServicoId";
            this.txtServicoId.Size = new System.Drawing.Size(88, 20);
            this.txtServicoId.TabIndex = 1;
            // 
            // btnPesquisarServico
            // 
            this.btnPesquisarServico.BackColor = System.Drawing.Color.LightBlue;
            this.btnPesquisarServico.FlatAppearance.BorderSize = 0;
            this.btnPesquisarServico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPesquisarServico.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnPesquisarServico.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnPesquisarServico.Location = new System.Drawing.Point(179, 6);
            this.btnPesquisarServico.Name = "btnPesquisarServico";
            this.btnPesquisarServico.Size = new System.Drawing.Size(90, 28);
            this.btnPesquisarServico.TabIndex = 2;
            this.btnPesquisarServico.Text = "Pesquisar";
            this.btnPesquisarServico.UseVisualStyleBackColor = false;
            this.btnPesquisarServico.Click += new System.EventHandler(this.btnPesquisarServico_Click);
            // 
            // lblQtd
            // 
            this.lblQtd.AutoSize = true;
            this.lblQtd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblQtd.ForeColor = System.Drawing.Color.LightBlue;
            this.lblQtd.Location = new System.Drawing.Point(285, 11);
            this.lblQtd.Name = "lblQtd";
            this.lblQtd.Size = new System.Drawing.Size(31, 17);
            this.lblQtd.TabIndex = 3;
            this.lblQtd.Text = "Qtd";
            // 
            // txtQtd
            // 
            this.txtQtd.Location = new System.Drawing.Point(321, 10);
            this.txtQtd.Name = "txtQtd";
            this.txtQtd.Size = new System.Drawing.Size(56, 20);
            this.txtQtd.TabIndex = 4;
            // 
            // lblValorUnit
            // 
            this.lblValorUnit.AutoSize = true;
            this.lblValorUnit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblValorUnit.ForeColor = System.Drawing.Color.LightBlue;
            this.lblValorUnit.Location = new System.Drawing.Point(383, 10);
            this.lblValorUnit.Name = "lblValorUnit";
            this.lblValorUnit.Size = new System.Drawing.Size(94, 17);
            this.lblValorUnit.TabIndex = 5;
            this.lblValorUnit.Text = "Valor Unitário";
            // 
            // txtValorUnit
            // 
            this.txtValorUnit.Location = new System.Drawing.Point(483, 10);
            this.txtValorUnit.Name = "txtValorUnit";
            this.txtValorUnit.Size = new System.Drawing.Size(80, 20);
            this.txtValorUnit.TabIndex = 6;
            // 
            // lblImposto
            // 
            this.lblImposto.AutoSize = true;
            this.lblImposto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblImposto.ForeColor = System.Drawing.Color.LightBlue;
            this.lblImposto.Location = new System.Drawing.Point(569, 10);
            this.lblImposto.Name = "lblImposto";
            this.lblImposto.Size = new System.Drawing.Size(59, 17);
            this.lblImposto.TabIndex = 7;
            this.lblImposto.Text = "Imposto";
            // 
            // txtImposto
            // 
            this.txtImposto.Location = new System.Drawing.Point(634, 10);
            this.txtImposto.Name = "txtImposto";
            this.txtImposto.Size = new System.Drawing.Size(60, 20);
            this.txtImposto.TabIndex = 8;
            // 
            // btnAdicionarItem
            // 
            this.btnAdicionarItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdicionarItem.BackColor = System.Drawing.Color.LightGreen;
            this.btnAdicionarItem.FlatAppearance.BorderSize = 0;
            this.btnAdicionarItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdicionarItem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdicionarItem.ForeColor = System.Drawing.Color.White;
            this.btnAdicionarItem.Location = new System.Drawing.Point(980, 10);
            this.btnAdicionarItem.Name = "btnAdicionarItem";
            this.btnAdicionarItem.Size = new System.Drawing.Size(75, 30);
            this.btnAdicionarItem.TabIndex = 9;
            this.btnAdicionarItem.Text = "Adicionar";
            this.btnAdicionarItem.UseVisualStyleBackColor = false;
            this.btnAdicionarItem.Click += new System.EventHandler(this.btnAdicionarItem_Click);
            // 
            // btnRemoverItem
            // 
            this.btnRemoverItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemoverItem.BackColor = System.Drawing.Color.LightCoral;
            this.btnRemoverItem.FlatAppearance.BorderSize = 0;
            this.btnRemoverItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoverItem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoverItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoverItem.Location = new System.Drawing.Point(1060, 10);
            this.btnRemoverItem.Name = "btnRemoverItem";
            this.btnRemoverItem.Size = new System.Drawing.Size(75, 30);
            this.btnRemoverItem.TabIndex = 10;
            this.btnRemoverItem.Text = "Remover";
            this.btnRemoverItem.UseVisualStyleBackColor = false;
            this.btnRemoverItem.Click += new System.EventHandler(this.btnRemoverItem_Click);
            // 
            // gridItens
            // 
            this.gridItens.AllowUserToAddRows = false;
            this.gridItens.AllowUserToDeleteRows = false;
            this.gridItens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridItens.BackgroundColor = System.Drawing.Color.White;
            this.gridItens.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            this.gridItens.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridItens.EnableHeadersVisualStyles = false;
            this.gridItens.Location = new System.Drawing.Point(0, 256);
            this.gridItens.Name = "gridItens";
            this.gridItens.ReadOnly = true;
            this.gridItens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridItens.Size = new System.Drawing.Size(1156, 477);
            this.gridItens.TabIndex = 0;
            // 
            // pnlAcoes
            // 
            this.pnlAcoes.BackColor = System.Drawing.Color.White;
            this.pnlAcoes.Controls.Add(this.btnSalvar);
            this.pnlAcoes.Controls.Add(this.btnConcluir);
            this.pnlAcoes.Controls.Add(this.btnCancelarOS);
            this.pnlAcoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAcoes.Location = new System.Drawing.Point(0, 733);
            this.pnlAcoes.Name = "pnlAcoes";
            this.pnlAcoes.Size = new System.Drawing.Size(1156, 50);
            this.pnlAcoes.TabIndex = 4;
            // 
            // btnSalvar
            // 
            this.btnSalvar.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnSalvar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSalvar.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnSalvar.Location = new System.Drawing.Point(12, 10);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(110, 30);
            this.btnSalvar.TabIndex = 0;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // btnConcluir
            // 
            this.btnConcluir.BackColor = System.Drawing.Color.LightGreen;
            this.btnConcluir.FlatAppearance.BorderSize = 0;
            this.btnConcluir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnConcluir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.btnConcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConcluir.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnConcluir.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnConcluir.Location = new System.Drawing.Point(132, 10);
            this.btnConcluir.Name = "btnConcluir";
            this.btnConcluir.Size = new System.Drawing.Size(110, 30);
            this.btnConcluir.TabIndex = 1;
            this.btnConcluir.Text = "Concluir";
            this.btnConcluir.UseVisualStyleBackColor = false;
            this.btnConcluir.Click += new System.EventHandler(this.btnConcluir_Click);
            // 
            // btnCancelarOS
            // 
            this.btnCancelarOS.BackColor = System.Drawing.Color.LightCoral;
            this.btnCancelarOS.FlatAppearance.BorderSize = 0;
            this.btnCancelarOS.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.btnCancelarOS.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.btnCancelarOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarOS.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCancelarOS.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnCancelarOS.Location = new System.Drawing.Point(252, 10);
            this.btnCancelarOS.Name = "btnCancelarOS";
            this.btnCancelarOS.Size = new System.Drawing.Size(110, 30);
            this.btnCancelarOS.TabIndex = 2;
            this.btnCancelarOS.Text = "Cancelar";
            this.btnCancelarOS.UseVisualStyleBackColor = false;
            this.btnCancelarOS.Click += new System.EventHandler(this.btnCancelarOS_Click);
            // 
            // OrdemServicoEdicaoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1156, 783);
            this.Controls.Add(this.gridItens);
            this.Controls.Add(this.pnlItens);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlAcoes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "OrdemServicoEdicaoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ordem de Serviço";
            this.Load += new System.EventHandler(this.OrdemServicoEdicaoForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Minimizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_Fechar)).EndInit();
            this.pnlFiltros.ResumeLayout(false);
            this.tblFiltros.ResumeLayout(false);
            this.pLeftFilters.ResumeLayout(false);
            this.pLeftFilters.PerformLayout();
            this.pCenterFilters.ResumeLayout(false);
            this.pCenterFilters.PerformLayout();
            this.pRightFilters.ResumeLayout(false);
            this.pRightFilters.PerformLayout();
            this.pnlItens.ResumeLayout(false);
            this.pnlItens.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridItens)).EndInit();
            this.pnlAcoes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnlTop;
        private Label lblTitulo;
        private PictureBox btn_Fechar;
        private PictureBox btn_Minimizar;
        private Panel pnlFiltros;
        private TableLayoutPanel tblFiltros;
        private Panel pLeftFilters;
        private Panel pCenterFilters;
        private Panel pRightFilters;
        private Panel pnlItens;
        private Label lblServicoId;
        private TextBox txtServicoId;
        private Button btnPesquisarServico;
        private Label lblQtd;
        private TextBox txtQtd;
        private Label lblValorUnit;
        private TextBox txtValorUnit;
        private Label lblImposto;
        private TextBox txtImposto;
        private Button btnAdicionarItem;
        private Button btnRemoverItem;
        private DataGridView gridItens;
        private Panel pnlAcoes;
        private Button btnSalvar;
        private Button btnConcluir;
        private Button btnCancelarOS;
        private Label lblId;
        private TextBox txtId;
        private Label lblClienteId;
        private TextBox txtClienteId;
        private Button btnPesquisarCliente;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblObservacao;
        private TextBox txtObservacao;
        private Label lblVersao;
        private TextBox txtVersao;
        private Label lblTotal;
        private TextBox txtTotal;
        private Label lblUsuarioCaption;
        private Label lblUsuario;
    }
}
