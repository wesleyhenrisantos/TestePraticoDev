namespace TestePraticoDevCSharp.Forms
{
    partial class RelatoriosForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RelatoriosForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnMinimize = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.btnAlternarVisualizacao = new System.Windows.Forms.Button();
            this.cmbVisualizacao = new System.Windows.Forms.ComboBox();
            this.btnExportarCsv = new System.Windows.Forms.Button();
            this.btnExportarPdf = new System.Windows.Forms.Button();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.chkStatus = new System.Windows.Forms.CheckBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.txtClienteId = new System.Windows.Forms.TextBox();
            this.lblClienteId = new System.Windows.Forms.Label();
            this.chkPeriodo = new System.Windows.Forms.CheckBox();
            this.dtFim = new System.Windows.Forms.DateTimePicker();
            this.dtInicio = new System.Windows.Forms.DateTimePicker();
            this.pnlTotais = new System.Windows.Forms.Panel();
            this.lblTotalComImpostosValor = new System.Windows.Forms.Label();
            this.lblTotalComImpostos = new System.Windows.Forms.Label();
            this.lblImpostosValor = new System.Windows.Forms.Label();
            this.lblImpostos = new System.Windows.Forms.Label();
            this.lblTotalValor = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblQtdOsValor = new System.Windows.Forms.Label();
            this.lblQtdOs = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnMinimize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.pnlFiltros.SuspendLayout();
            this.pnlTotais.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.LightBlue;
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.btnMinimize);
            this.pnlTopo.Controls.Add(this.btnClose);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1100, 36);
            this.pnlTopo.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(12, 6);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(150, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Relatório de OS";
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.Image = ((System.Drawing.Image)(resources.GetObject("btnMinimize.Image")));
            this.btnMinimize.Location = new System.Drawing.Point(1034, 6);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(23, 20);
            this.btnMinimize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnMinimize.TabIndex = 9;
            this.btnMinimize.TabStop = false;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.Location = new System.Drawing.Point(1064, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(23, 20);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnClose.TabIndex = 10;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFiltros.Controls.Add(this.btnAlternarVisualizacao);
            this.pnlFiltros.Controls.Add(this.cmbVisualizacao);
            this.pnlFiltros.Controls.Add(this.btnExportarCsv);
            this.pnlFiltros.Controls.Add(this.btnExportarPdf);
            this.pnlFiltros.Controls.Add(this.btnPesquisar);
            this.pnlFiltros.Controls.Add(this.chkStatus);
            this.pnlFiltros.Controls.Add(this.cmbStatus);
            this.pnlFiltros.Controls.Add(this.txtClienteId);
            this.pnlFiltros.Controls.Add(this.lblClienteId);
            this.pnlFiltros.Controls.Add(this.chkPeriodo);
            this.pnlFiltros.Controls.Add(this.dtFim);
            this.pnlFiltros.Controls.Add(this.dtInicio);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 36);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1100, 62);
            this.pnlFiltros.TabIndex = 1;

            // 
            // btnAlternarVisualizacao
            // 
            this.btnAlternarVisualizacao.Location = new System.Drawing.Point(796, 32);
            this.btnAlternarVisualizacao.Name = "btnAlternarVisualizacao";
            this.btnAlternarVisualizacao.Size = new System.Drawing.Size(74, 23);
            this.btnAlternarVisualizacao.TabIndex = 10;
            this.btnAlternarVisualizacao.Text = "Alternar";
            this.btnAlternarVisualizacao.UseVisualStyleBackColor = true;
            this.btnAlternarVisualizacao.Visible = false;
            this.btnAlternarVisualizacao.Click += new System.EventHandler(this.btnAlternarVisualizacao_Click);

            // 
            // cmbVisualizacao
            // 
            this.cmbVisualizacao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVisualizacao.FormattingEnabled = true;
            this.cmbVisualizacao.Location = new System.Drawing.Point(876, 6);
            this.cmbVisualizacao.Name = "cmbVisualizacao";
            this.cmbVisualizacao.Size = new System.Drawing.Size(103, 21);
            this.cmbVisualizacao.TabIndex = 11;
            this.cmbVisualizacao.SelectedIndexChanged += new System.EventHandler(this.cmbVisualizacao_SelectedIndexChanged);
            // 
            // btnExportarCsv
            // 
            this.btnExportarCsv.BackColor = System.Drawing.Color.LightBlue;
            this.btnExportarCsv.FlatAppearance.BorderSize = 0;
            this.btnExportarCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarCsv.ForeColor = System.Drawing.Color.White;
            this.btnExportarCsv.Location = new System.Drawing.Point(985, 32);
            this.btnExportarCsv.Name = "btnExportarCsv";
            this.btnExportarCsv.Size = new System.Drawing.Size(103, 23);
            this.btnExportarCsv.TabIndex = 8;
            this.btnExportarCsv.Text = "Exportar CSV";
            this.btnExportarCsv.UseVisualStyleBackColor = false;
            this.btnExportarCsv.Click += new System.EventHandler(this.btnExportarCsv_Click);

            // 
            // btnExportarPdf
            // 
            this.btnExportarPdf.BackColor = System.Drawing.Color.LightBlue;
            this.btnExportarPdf.FlatAppearance.BorderSize = 0;
            this.btnExportarPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportarPdf.Location = new System.Drawing.Point(876, 32);
            this.btnExportarPdf.Name = "btnExportarPdf";
            this.btnExportarPdf.Size = new System.Drawing.Size(103, 23);
            this.btnExportarPdf.TabIndex = 9;
            this.btnExportarPdf.Text = "Exportar PDF";
            this.btnExportarPdf.UseVisualStyleBackColor = false;
            this.btnExportarPdf.Click += new System.EventHandler(this.btnExportarPdf_Click);
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.BackColor = System.Drawing.Color.LightBlue;
            this.btnPesquisar.FlatAppearance.BorderSize = 0;
            this.btnPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPesquisar.ForeColor = System.Drawing.Color.White;
            this.btnPesquisar.Location = new System.Drawing.Point(985, 6);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(103, 23);
            this.btnPesquisar.TabIndex = 7;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = false;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // chkStatus
            // 
            this.chkStatus.AutoSize = true;
            this.chkStatus.ForeColor = System.Drawing.Color.LightBlue;
            this.chkStatus.Location = new System.Drawing.Point(562, 15);
            this.chkStatus.Name = "chkStatus";
            this.chkStatus.Size = new System.Drawing.Size(56, 17);
            this.chkStatus.TabIndex = 6;
            this.chkStatus.Text = "Status";
            this.chkStatus.UseVisualStyleBackColor = true;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(624, 11);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(166, 21);
            this.cmbStatus.TabIndex = 5;
            // 
            // txtClienteId
            // 
            this.txtClienteId.Location = new System.Drawing.Point(359, 12);
            this.txtClienteId.Name = "txtClienteId";
            this.txtClienteId.Size = new System.Drawing.Size(167, 20);
            this.txtClienteId.TabIndex = 4;
            // 
            // lblClienteId
            // 
            this.lblClienteId.AutoSize = true;
            this.lblClienteId.ForeColor = System.Drawing.Color.LightBlue;
            this.lblClienteId.Location = new System.Drawing.Point(300, 16);
            this.lblClienteId.Name = "lblClienteId";
            this.lblClienteId.Size = new System.Drawing.Size(53, 13);
            this.lblClienteId.TabIndex = 3;
            this.lblClienteId.Text = "Cliente ID";
            // 
            // chkPeriodo
            // 
            this.chkPeriodo.AutoSize = true;
            this.chkPeriodo.ForeColor = System.Drawing.Color.LightBlue;
            this.chkPeriodo.Location = new System.Drawing.Point(17, 14);
            this.chkPeriodo.Name = "chkPeriodo";
            this.chkPeriodo.Size = new System.Drawing.Size(64, 17);
            this.chkPeriodo.TabIndex = 2;
            this.chkPeriodo.Text = "Período";
            this.chkPeriodo.UseVisualStyleBackColor = true;
            // 
            // dtFim
            // 
            this.dtFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFim.Location = new System.Drawing.Point(206, 12);
            this.dtFim.Name = "dtFim";
            this.dtFim.Size = new System.Drawing.Size(88, 20);
            this.dtFim.TabIndex = 1;
            // 
            // dtInicio
            // 
            this.dtInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtInicio.Location = new System.Drawing.Point(104, 12);
            this.dtInicio.Name = "dtInicio";
            this.dtInicio.Size = new System.Drawing.Size(86, 20);
            this.dtInicio.TabIndex = 0;
            // 
            // pnlTotais
            // 
            this.pnlTotais.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlTotais.Controls.Add(this.lblTotalComImpostosValor);
            this.pnlTotais.Controls.Add(this.lblTotalComImpostos);
            this.pnlTotais.Controls.Add(this.lblImpostosValor);
            this.pnlTotais.Controls.Add(this.lblImpostos);
            this.pnlTotais.Controls.Add(this.lblTotalValor);
            this.pnlTotais.Controls.Add(this.lblTotal);
            this.pnlTotais.Controls.Add(this.lblQtdOsValor);
            this.pnlTotais.Controls.Add(this.lblQtdOs);
            this.pnlTotais.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTotais.Location = new System.Drawing.Point(0, 98);
            this.pnlTotais.Name = "pnlTotais";
            this.pnlTotais.Size = new System.Drawing.Size(1100, 48);
            this.pnlTotais.TabIndex = 2;
            // 
            // lblTotalComImpostosValor
            // 
            this.lblTotalComImpostosValor.AutoSize = true;
            this.lblTotalComImpostosValor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalComImpostosValor.ForeColor = System.Drawing.Color.LightBlue;
            this.lblTotalComImpostosValor.Location = new System.Drawing.Point(877, 15);
            this.lblTotalComImpostosValor.Name = "lblTotalComImpostosValor";
            this.lblTotalComImpostosValor.Size = new System.Drawing.Size(17, 19);
            this.lblTotalComImpostosValor.TabIndex = 7;
            this.lblTotalComImpostosValor.Text = "0";
            // 
            // lblTotalComImpostos
            // 
            this.lblTotalComImpostos.AutoSize = true;
            this.lblTotalComImpostos.ForeColor = System.Drawing.Color.Black;
            this.lblTotalComImpostos.Location = new System.Drawing.Point(745, 18);
            this.lblTotalComImpostos.Name = "lblTotalComImpostos";
            this.lblTotalComImpostos.Size = new System.Drawing.Size(101, 13);
            this.lblTotalComImpostos.TabIndex = 6;
            this.lblTotalComImpostos.Text = "Total com impostos:";
            // 
            // lblImpostosValor
            // 
            this.lblImpostosValor.AutoSize = true;
            this.lblImpostosValor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblImpostosValor.ForeColor = System.Drawing.Color.LightBlue;
            this.lblImpostosValor.Location = new System.Drawing.Point(578, 15);
            this.lblImpostosValor.Name = "lblImpostosValor";
            this.lblImpostosValor.Size = new System.Drawing.Size(17, 19);
            this.lblImpostosValor.TabIndex = 5;
            this.lblImpostosValor.Text = "0";
            // 
            // lblImpostos
            // 
            this.lblImpostos.AutoSize = true;
            this.lblImpostos.Location = new System.Drawing.Point(517, 18);
            this.lblImpostos.Name = "lblImpostos";
            this.lblImpostos.Size = new System.Drawing.Size(52, 13);
            this.lblImpostos.TabIndex = 4;
            this.lblImpostos.Text = "Impostos:";
            // 
            // lblTotalValor
            // 
            this.lblTotalValor.AutoSize = true;
            this.lblTotalValor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalValor.ForeColor = System.Drawing.Color.LightBlue;
            this.lblTotalValor.Location = new System.Drawing.Point(326, 15);
            this.lblTotalValor.Name = "lblTotalValor";
            this.lblTotalValor.Size = new System.Drawing.Size(17, 19);
            this.lblTotalValor.TabIndex = 3;
            this.lblTotalValor.Text = "0";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(287, 18);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(34, 13);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "Total:";
            // 
            // lblQtdOsValor
            // 
            this.lblQtdOsValor.AutoSize = true;
            this.lblQtdOsValor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQtdOsValor.ForeColor = System.Drawing.Color.LightBlue;
            this.lblQtdOsValor.Location = new System.Drawing.Point(132, 15);
            this.lblQtdOsValor.Name = "lblQtdOsValor";
            this.lblQtdOsValor.Size = new System.Drawing.Size(17, 19);
            this.lblQtdOsValor.TabIndex = 1;
            this.lblQtdOsValor.Text = "0";
            // 
            // lblQtdOs
            // 
            this.lblQtdOs.AutoSize = true;
            this.lblQtdOs.Location = new System.Drawing.Point(12, 18);
            this.lblQtdOs.Name = "lblQtdOs";
            this.lblQtdOs.Size = new System.Drawing.Size(98, 13);
            this.lblQtdOs.TabIndex = 0;
            this.lblQtdOs.Text = "Quantidade de OS:";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Location = new System.Drawing.Point(0, 146);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1100, 454);
            this.grid.TabIndex = 3;

            // 
            // reportViewer
            // 
            this.reportViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer.Location = new System.Drawing.Point(0, 146);
            this.reportViewer.Name = "reportViewer";
            this.reportViewer.Size = new System.Drawing.Size(1100, 454);
            this.reportViewer.TabIndex = 4;
            // 
            // RelatoriosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.reportViewer);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.pnlTotais);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlTopo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RelatoriosForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Relatórios";
            this.Load += new System.EventHandler(this.RelatoriosForm_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnMinimize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlTotais.ResumeLayout(false);
            this.pnlTotais.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Button btnAlternarVisualizacao;
        private System.Windows.Forms.ComboBox cmbVisualizacao;
        private System.Windows.Forms.Button btnExportarCsv;
        private System.Windows.Forms.Button btnExportarPdf;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.PictureBox btnMinimize;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.CheckBox chkStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.TextBox txtClienteId;
        private System.Windows.Forms.Label lblClienteId;
        private System.Windows.Forms.CheckBox chkPeriodo;
        private System.Windows.Forms.DateTimePicker dtFim;
        private System.Windows.Forms.DateTimePicker dtInicio;
        private System.Windows.Forms.Panel pnlTotais;
        private System.Windows.Forms.Label lblTotalComImpostosValor;
        private System.Windows.Forms.Label lblTotalComImpostos;
        private System.Windows.Forms.Label lblImpostosValor;
        private System.Windows.Forms.Label lblImpostos;
        private System.Windows.Forms.Label lblTotalValor;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblQtdOsValor;
        private System.Windows.Forms.Label lblQtdOs;
        private System.Windows.Forms.DataGridView grid;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
    }
}
