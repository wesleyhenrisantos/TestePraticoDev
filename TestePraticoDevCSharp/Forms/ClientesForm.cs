using System;
using System.Drawing;
using System.Windows.Forms;
using TestePraticoDevCSharp.Domain.Dtos;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Services.Clientes;

namespace TestePraticoDevCSharp.Forms
{
    public partial class ClientesForm : Form
    {
        private readonly ClienteService _service;
        private System.Drawing.Point _dragOffset;

        private readonly bool _selectionMode;

        public Cliente ClienteSelecionado { get; private set; }

        private const string ColEditar = "_acao_editar";
        private const string ColExcluir = "_acao_excluir";

        public ClientesForm()
            : this(false)
        {
        }

        public ClientesForm(bool selectionMode)
        {
            InitializeComponent();
            _service = new ClienteService();
            _selectionMode = selectionMode;

            grid.Visible = false;

            if (_selectionMode)
            {
                btnNovo.Visible = false;
                lblTitulo.Text = "Selecionar Cliente";
                grid.CellDoubleClick -= grid_CellDoubleClick;
                grid.CellDoubleClick += grid_CellDoubleClick;
            }
            else
            {
                ConfigurarGridAcoes();
            }
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!_selectionMode) return;
            if (e.RowIndex < 0) return;

            var cliente = grid.Rows[e.RowIndex].DataBoundItem as Cliente;
            if (cliente == null) return;

            ClienteSelecionado = cliente;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ConfigurarGridAcoes()
        {
            grid.AutoGenerateColumns = true;
            grid.CellContentClick -= grid_CellContentClick;
            grid.CellContentClick += grid_CellContentClick;
            grid.DataBindingComplete -= grid_DataBindingComplete;
            grid.DataBindingComplete += grid_DataBindingComplete;

            if (grid.Columns[ColEditar] == null)
            {
                grid.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = ColEditar,
                    HeaderText = "Editar",
                    Text = "Editar",
                    UseColumnTextForButtonValue = true,
                    Width = 70,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });
            }

            if (grid.Columns[ColExcluir] == null)
            {
                grid.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = ColExcluir,
                    HeaderText = "Excluir",
                    Text = "Excluir",
                    UseColumnTextForButtonValue = true,
                    Width = 70,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });
            }

            grid.Columns[ColEditar].DisplayIndex = grid.Columns.Count - 2;
            grid.Columns[ColExcluir].DisplayIndex = grid.Columns.Count - 1;
        }

        private void grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (grid.Columns[ColEditar] != null) grid.Columns[ColEditar].ReadOnly = true;
            if (grid.Columns[ColExcluir] != null) grid.Columns[ColExcluir].ReadOnly = true;
        }

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var col = grid.Columns[e.ColumnIndex];
            if (col == null) return;

            var cliente = grid.Rows[e.RowIndex].DataBoundItem as Cliente;
            if (cliente == null) return;

            if (col.Name == ColEditar)
            {
                using (var f = new ClienteEdicaoForm(cliente.Id))
                {
                    var dr = f.ShowDialog(this);
                    if (dr == DialogResult.OK)
                    {
                        try { btnPesquisar_Click(this, EventArgs.Empty); } catch { }
                    }
                }

                return;
            }

            if (col.Name == ColExcluir)
            {
                var confirmar = MessageBox.Show(this,
                    $"Confirma a exclusão do cliente '{cliente.Nome}'?",
                    "Confirmar exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmar != DialogResult.Yes) return;

                try
                {
                    _service.Excluir(cliente.Id);
                    try { btnPesquisar_Click(this, EventArgs.Empty); } catch { }
                }
                catch (BusinessException ex)
                {
                    MessageBox.Show(this, ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            try
            {
                var filtro = new ClienteFiltro
                {
                    Nome = txtNome.Text,
                    Documento = txtDocumento.Text,
                    Ativo = chkSomenteAtivos.Checked ? (bool?)true : null
                };

                var dados = _service.Pesquisar(filtro, new Paginacao(1, 50));
                grid.DataSource = dados;
                grid.Visible = true;

                if (grid.Columns["Id"] != null) grid.Columns["Id"].HeaderText = "Código";
                if (grid.Columns["Nome"] != null) grid.Columns["Nome"].HeaderText = "Nome";
                if (grid.Columns["Documento"] != null) grid.Columns["Documento"].HeaderText = "Documento";
                if (grid.Columns["Tipo"] != null) grid.Columns["Tipo"].HeaderText = "Tipo";
                if (grid.Columns["Email"] != null) grid.Columns["Email"].HeaderText = "E-mail";
                if (grid.Columns["Telefone"] != null) grid.Columns["Telefone"].HeaderText = "Telefone";
                if (grid.Columns["DataCadastro"] != null) grid.Columns["DataCadastro"].HeaderText = "Cadastro";
                if (grid.Columns["Ativo"] != null) grid.Columns["Ativo"].HeaderText = "Ativo";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Minimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using (var f = new ClienteEdicaoForm(null))
            {
                var dr = f.ShowDialog(this);
                if (dr == DialogResult.OK)
                {
                    try { btnPesquisar_Click(this, EventArgs.Empty); } catch { }
                }
            }
        }

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragOffset = new System.Drawing.Point(e.X, e.Y);
                this.Capture = true;
                this.MouseMove += ClientesForm_MouseMove;
                this.MouseUp += ClientesForm_MouseUp;
            }
        }

        private void ClientesForm_MouseMove(object sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                var screenPoint = this.pnlHeader.PointToScreen(e.Location);
                this.Location = new System.Drawing.Point(screenPoint.X - _dragOffset.X, screenPoint.Y - _dragOffset.Y - this.pnlHeader.Height);
            }
        }

        private void ClientesForm_MouseUp(object sender, MouseEventArgs e)
        {
            this.Capture = false;
            this.MouseMove -= ClientesForm_MouseMove;
            this.MouseUp -= ClientesForm_MouseUp;
        }

    }
}
