using System;
using System.Drawing;
using System.Windows.Forms;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Services.Servicos;

namespace TestePraticoDevCSharp.Forms
{
    public partial class ServicosForm : Form
    {
        private readonly ServicoService _service;
        private readonly bool _selectionMode;

        public Servico ServicoSelecionado { get; private set; }

        private const string ColEditar = "_acao_editar";
        private const string ColExcluir = "_acao_excluir";

        public ServicosForm()
            : this(false)
        {
        }

        public ServicosForm(bool selectionMode)
        {
            InitializeComponent();
            _service = new ServicoService();
            _selectionMode = selectionMode;

            grid.Visible = false;

            if (_selectionMode)
            {
                btnNovo.Visible = false;
                lblTitulo.Text = "Selecionar Serviço";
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

            var servico = grid.Rows[e.RowIndex].DataBoundItem as Servico;
            if (servico == null) return;

            ServicoSelecionado = servico;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ServicosForm_Load(object sender, EventArgs e)
        {
            AtualizarColunasGrid();
        }

        private void AtualizarColunasGrid()
        {
            if (grid == null || grid.Columns == null) return;

            if (grid.Columns["Id"] != null) grid.Columns["Id"].HeaderText = "Código";
            if (grid.Columns["Nome"] != null) grid.Columns["Nome"].HeaderText = "Nome";
            if (grid.Columns["ValorBase"] != null) grid.Columns["ValorBase"].HeaderText = "Valor Base";
            if (grid.Columns["PercentualImposto"] != null) grid.Columns["PercentualImposto"].HeaderText = "Imposto (%)";
            if (grid.Columns["Ativo"] != null) grid.Columns["Ativo"].HeaderText = "Ativo";

            if (grid.Columns["ValorBase"] != null) grid.Columns["ValorBase"].DefaultCellStyle.Format = "N2";
            if (grid.Columns["PercentualImposto"] != null) grid.Columns["PercentualImposto"].DefaultCellStyle.Format = "N2";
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
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    FlatStyle = FlatStyle.Flat,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        BackColor = Color.LightGreen,
                        ForeColor = Color.White
                    }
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
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    FlatStyle = FlatStyle.Flat,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        BackColor = Color.LightCoral,
                        ForeColor = Color.White
                    }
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

            var servico = grid.Rows[e.RowIndex].DataBoundItem as Servico;
            if (servico == null) return;

            if (col.Name == ColEditar)
            {
                try
                {
                    using (var f = new ServicoEdicaoForm(servico.Id))
                    {
                        var dr = f.ShowDialog(this);
                        if (dr == DialogResult.OK)
                        {
                            try { btnCarregar_Click(this, EventArgs.Empty); } catch { }
                        }
                    }
                }
                catch (BusinessException ex)
                {
                    MessageBox.Show(this, ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return;
            }

            if (col.Name != ColExcluir) return;

            var confirmar = MessageBox.Show(this,
                $"Confirma a exclusão do serviço '{servico.Nome}'?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            try
            {
                _service.Excluir(servico.Id);
                try { btnCarregar_Click(this, EventArgs.Empty); } catch { }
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

        private void btn_Minimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCarregar_Click(object sender, EventArgs e)
        {
            try
            {
                grid.DataSource = _service.ListarAtivos();
                grid.Visible = true;
                AtualizarColunasGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using (var f = new ServicoEdicaoForm(null))
            {
                var dr = f.ShowDialog(this);
                if (dr == DialogResult.OK)
                {
                    try { btnCarregar_Click(this, EventArgs.Empty); } catch { }
                }
            }
        }
    }
}
