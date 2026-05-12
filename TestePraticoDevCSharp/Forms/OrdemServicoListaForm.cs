using System;
using System.Windows.Forms;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Services.OrdemServicos;

namespace TestePraticoDevCSharp.Forms
{
    public partial class OrdemServicoListaForm : Form
    {
        private readonly OrdemServicoService _service;
        private int _page = 1;
        private const int PageSize = 50;
        private System.Drawing.Point _dragOffset;

        private const string ColEditar = "_acao_editar";
        private const string ColExcluir = "_acao_excluir";

        public OrdemServicoListaForm()
        {
            InitializeComponent();
            _service = new OrdemServicoService();

            ConfigurarGridAcoes();

            grid.Visible = false;
        }

        private void ConfigurarGridAcoes()
        {
            grid.AutoGenerateColumns = true;
            grid.CellContentClick -= grid_CellContentClick;
            grid.CellContentClick += grid_CellContentClick;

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

        private void grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var col = grid.Columns[e.ColumnIndex];
            if (col == null) return;

            var os = grid.Rows[e.RowIndex].DataBoundItem as OrdemServico;
            if (os == null) return;

            if (col.Name == ColEditar)
            {
                using (var f = new OrdemServicoEdicaoForm(os.Id))
                {
                    f.ShowDialog(this);
                }

                try { Carregar(); } catch { }
                return;
            }

            if (col.Name == ColExcluir)
            {
                var confirmar = MessageBox.Show(this,
                    $"Confirma a exclusão da OS #{os.Id}?",
                    "Confirmar exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmar != DialogResult.Yes) return;

                try
                {
                    _service.Excluir(os.Id);
                    Carregar();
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

        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_Minimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            _page = 1;
            Carregar();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (_page <= 1) return;
            _page--;
            Carregar();
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            _page++;
            Carregar();
        }

        private void Carregar()
        {
            try
            {
                DateTime? inicio = chkPeriodo.Checked ? (DateTime?)dtInicio.Value.Date : null;
                DateTime? fim = chkPeriodo.Checked ? (DateTime?)dtFim.Value.Date.AddDays(1).AddTicks(-1) : null;
                int? clienteId = null;
                OrdemServicoStatus? status = null;

                if (!string.IsNullOrWhiteSpace(txtClienteId.Text))
                {
                    if (int.TryParse(txtClienteId.Text, out var id)) clienteId = id;
                }

                if (chkStatus.Checked)
                {
                    status = (OrdemServicoStatus)cmbStatus.SelectedItem;
                }

                var lista = _service.Listar(inicio, fim, clienteId, status, _page, PageSize);
                grid.DataSource = lista;
                grid.Visible = true;
                lblPagina.Text = "Página: " + _page;

                if (grid.Columns["Id"] != null) grid.Columns["Id"].HeaderText = "Número";
                if (grid.Columns["ClienteId"] != null) grid.Columns["ClienteId"].HeaderText = "Cliente";
                if (grid.Columns["DataAbertura"] != null) grid.Columns["DataAbertura"].HeaderText = "Abertura";
                if (grid.Columns["DataConclusao"] != null) grid.Columns["DataConclusao"].HeaderText = "Conclusão";
                if (grid.Columns["Status"] != null) grid.Columns["Status"].HeaderText = "Status";
                if (grid.Columns["ValorTotal"] != null) grid.Columns["ValorTotal"].HeaderText = "Total";
                if (grid.Columns["Versao"] != null) grid.Columns["Versao"].HeaderText = "Versão";

                if (grid.Columns["ValorTotal"] != null) grid.Columns["ValorTotal"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            var os = grid.CurrentRow.DataBoundItem as OrdemServico;
            if (os == null) return;

            using (var f = new OrdemServicoEdicaoForm(os.Id))
            {
                f.ShowDialog(this);
            }

            try { Carregar(); } catch { }
        }

        private void btnNova_Click(object sender, EventArgs e)
        {
            using (var f = new OrdemServicoEdicaoForm(null))
            {
                f.ShowDialog(this);
            }

            try { Carregar(); } catch { }
        }

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragOffset = new System.Drawing.Point(e.X, e.Y);
                Capture = true;
                MouseMove += OrdemServicoListaForm_MouseMove;
                MouseUp += OrdemServicoListaForm_MouseUp;
            }
        }

        private void OrdemServicoListaForm_MouseMove(object sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                var screenPoint = pnlHeader.PointToScreen(e.Location);
                Location = new System.Drawing.Point(screenPoint.X - _dragOffset.X, screenPoint.Y - _dragOffset.Y - pnlHeader.Height);
            }
        }

        private void OrdemServicoListaForm_MouseUp(object sender, MouseEventArgs e)
        {
            Capture = false;
            MouseMove -= OrdemServicoListaForm_MouseMove;
            MouseUp -= OrdemServicoListaForm_MouseUp;
        }
    }
}
