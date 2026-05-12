using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using TestePraticoDevCSharp.Domain.Dtos;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Infra.Services;
using TestePraticoDevCSharp.Services.OrdemServicos;

namespace TestePraticoDevCSharp.Forms
{
    public partial class RelatoriosForm : Form
    {
        private readonly OrdemServicoService _service;
        private List<RelatorioOrdemServicoLinhaDto> _linhas;
        private bool _mostrarRelatorio;
        private bool _atualizandoVisualizacaoUi;

        public RelatoriosForm()
        {
            InitializeComponent();
            _service = new OrdemServicoService();
            _linhas = new List<RelatorioOrdemServicoLinhaDto>();
            _mostrarRelatorio = false;
            _atualizandoVisualizacaoUi = false;
        }

        private void AtualizarVisibilidade()
        {
            grid.Visible = !_mostrarRelatorio;
            reportViewer.Visible = _mostrarRelatorio;
            btnAlternarVisualizacao.Text = _mostrarRelatorio ? "Ver Grid" : "Ver Relatório";

            _atualizandoVisualizacaoUi = true;
            try
            {
                var desejado = _mostrarRelatorio;
                var atual = (cmbVisualizacao.SelectedItem as ComboItem)?.Value;
                if (!(atual is bool) || (bool)atual != desejado)
                {
                    cmbVisualizacao.SelectedItem = cmbVisualizacao.Items
                        .Cast<object>()
                        .Select(x => x as ComboItem)
                        .FirstOrDefault(x => x != null && x.Value is bool && (bool)x.Value == desejado);
                }
            }
            finally
            {
                _atualizandoVisualizacaoUi = false;
            }
        }

        private void DefinirVisualizacao(bool mostrarRelatorio)
        {
            _mostrarRelatorio = mostrarRelatorio;
            AtualizarVisibilidade();

            if (_mostrarRelatorio)
            {
                AtualizarReportViewer(_linhas);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void RelatoriosForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add(new ComboItem { Text = "(Todos)", Value = null });
            foreach (var s in Enum.GetValues(typeof(OrdemServicoStatus)))			
            {
                cmbStatus.Items.Add(new ComboItem { Text = s.ToString(), Value = (OrdemServicoStatus)s });
            }
            cmbStatus.SelectedIndex = 0;

            cmbVisualizacao.Items.Clear();
            cmbVisualizacao.Items.Add(new ComboItem { Text = "Grid", Value = false });
            cmbVisualizacao.Items.Add(new ComboItem { Text = "Relatório", Value = true });
            cmbVisualizacao.SelectedIndex = 0;

            grid.AutoGenerateColumns = true;
            grid.DataSource = _linhas;

            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.LocalReport.ReportEmbeddedResource = "TestePraticoDevCSharp.Reports.RelatorioOrdemServico.rdlc";
            AtualizarVisibilidade();

            if (grid.Columns["OrdemServicoId"] != null) grid.Columns["OrdemServicoId"].HeaderText = "OS";
            if (grid.Columns["DataAbertura"] != null) grid.Columns["DataAbertura"].HeaderText = "Abertura";
            if (grid.Columns["DataConclusao"] != null) grid.Columns["DataConclusao"].HeaderText = "Conclusão";
            if (grid.Columns["Status"] != null) grid.Columns["Status"].HeaderText = "Status";
            if (grid.Columns["ClienteId"] != null) grid.Columns["ClienteId"].HeaderText = "Cliente";
            if (grid.Columns["ClienteNome"] != null) grid.Columns["ClienteNome"].HeaderText = "Nome do Cliente";
            if (grid.Columns["ValorTotal"] != null) grid.Columns["ValorTotal"].HeaderText = "Total";
            if (grid.Columns["ValorImpostos"] != null) grid.Columns["ValorImpostos"].HeaderText = "Impostos";
            if (grid.Columns["ValorTotalComImpostos"] != null) grid.Columns["ValorTotalComImpostos"].HeaderText = "Total c/ Impostos";

            if (grid.Columns["ValorTotal"] != null) grid.Columns["ValorTotal"].DefaultCellStyle.Format = "N2";
            if (grid.Columns["ValorImpostos"] != null) grid.Columns["ValorImpostos"].DefaultCellStyle.Format = "N2";
            if (grid.Columns["ValorTotalComImpostos"] != null) grid.Columns["ValorTotalComImpostos"].DefaultCellStyle.Format = "N2";
            AtualizarTotais(new RelatorioOrdemServicoResumoDto());
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            try
            {
                var filtro = new RelatorioOrdemServicoFiltro();

                if (chkPeriodo.Checked)				
                {
                    filtro.Inicio = dtInicio.Value.Date;
                    filtro.Fim = dtFim.Value.Date;
                }

                int clienteId;
                if (!string.IsNullOrWhiteSpace(txtClienteId.Text) && int.TryParse(txtClienteId.Text.Trim(), out clienteId))
                {
                    filtro.ClienteId = clienteId;
                }

                if (chkStatus.Checked)
                {
                    var item = cmbStatus.SelectedItem as ComboItem;
                    if (item != null && item.Value != null)
                    {
                        filtro.Status = (OrdemServicoStatus)item.Value;
                    }
                }

                var resultado = _service.ConsultarRelatorio(filtro);
                _linhas = resultado.Linhas ?? new List<RelatorioOrdemServicoLinhaDto>();
                grid.DataSource = null;
                grid.DataSource = _linhas;

                if (_mostrarRelatorio)
                {
                    AtualizarReportViewer(_linhas);
                }

                if (grid.Columns["OrdemServicoId"] != null) grid.Columns["OrdemServicoId"].HeaderText = "OS";
                if (grid.Columns["DataAbertura"] != null) grid.Columns["DataAbertura"].HeaderText = "Abertura";
                if (grid.Columns["DataConclusao"] != null) grid.Columns["DataConclusao"].HeaderText = "Conclusão";
                if (grid.Columns["Status"] != null) grid.Columns["Status"].HeaderText = "Status";
                if (grid.Columns["ClienteId"] != null) grid.Columns["ClienteId"].HeaderText = "Cliente";
                if (grid.Columns["ClienteNome"] != null) grid.Columns["ClienteNome"].HeaderText = "Nome do Cliente";
                if (grid.Columns["ValorTotal"] != null) grid.Columns["ValorTotal"].HeaderText = "Total";
                if (grid.Columns["ValorImpostos"] != null) grid.Columns["ValorImpostos"].HeaderText = "Impostos";
                if (grid.Columns["ValorTotalComImpostos"] != null) grid.Columns["ValorTotalComImpostos"].HeaderText = "Total c/ Impostos";

                if (grid.Columns["ValorTotal"] != null) grid.Columns["ValorTotal"].DefaultCellStyle.Format = "N2";
                if (grid.Columns["ValorImpostos"] != null) grid.Columns["ValorImpostos"].DefaultCellStyle.Format = "N2";
                if (grid.Columns["ValorTotalComImpostos"] != null) grid.Columns["ValorTotalComImpostos"].DefaultCellStyle.Format = "N2";
                AtualizarTotais(resultado.Resumo ?? new RelatorioOrdemServicoResumoDto());
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(this, ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                AppServices.Logger.Error("Erro ao pesquisar relatório de OS.", ex);
                MessageBox.Show(this, ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAlternarVisualizacao_Click(object sender, EventArgs e)
        {
            DefinirVisualizacao(!_mostrarRelatorio);
        }

        private void cmbVisualizacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_atualizandoVisualizacaoUi) return;

            var item = cmbVisualizacao.SelectedItem as ComboItem;
            if (item == null || !(item.Value is bool)) return;

            DefinirVisualizacao((bool)item.Value);
        }

        private void AtualizarReportViewer(List<RelatorioOrdemServicoLinhaDto> linhas)
        {
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Linhas", linhas ?? new List<RelatorioOrdemServicoLinhaDto>()));
            reportViewer.RefreshReport();
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            try
            {
                if (_linhas == null || _linhas.Count == 0)
                {
                    MessageBox.Show(this, "Não há dados para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PDF (*.pdf)|*.pdf";
                    sfd.FileName = "relatorio-os.pdf";
                    if (sfd.ShowDialog(this) != DialogResult.OK) return;

                    if (!_mostrarRelatorio)
                    {
                        _mostrarRelatorio = true;
                        AtualizarVisibilidade();
                    }

                    AtualizarReportViewer(_linhas);

                    string mimeType;
                    string encoding;
                    string extension;
                    string[] streamids;
                    Warning[] warnings;

                    var bytes = reportViewer.LocalReport.Render(
                        "PDF",
                        null,
                        out mimeType,
                        out encoding,
                        out extension,
                        out streamids,
                        out warnings);

                    File.WriteAllBytes(sfd.FileName, bytes);
                    MessageBox.Show(this, "PDF exportado com sucesso.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(this, ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                AppServices.Logger.Error("Erro ao exportar PDF do relatório de OS.", ex);
                MessageBox.Show(this, ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarCsv_Click(object sender, EventArgs e)
        {
            if (_linhas == null || _linhas.Count == 0)
            {
                MessageBox.Show(this, "Não há dados para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = "relatorio-os.csv";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                File.WriteAllText(sfd.FileName, GerarCsv(_linhas), Encoding.UTF8);
                MessageBox.Show(this, "Arquivo exportado com sucesso.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AtualizarTotais(RelatorioOrdemServicoResumoDto resumo)
        {
            lblQtdOsValor.Text = resumo.QuantidadeOrdensServico.ToString(CultureInfo.InvariantCulture);
            lblTotalValor.Text = resumo.ValorTotal.ToString("N2");
            lblImpostosValor.Text = resumo.ValorImpostos.ToString("N2");
            lblTotalComImpostosValor.Text = resumo.ValorTotalComImpostos.ToString("N2");
        }

        private static string GerarCsv(List<RelatorioOrdemServicoLinhaDto> linhas)
        {
            var sb = new StringBuilder();
            sb.AppendLine("OrdemServicoId;DataAbertura;DataConclusao;Status;ClienteId;ClienteNome;ValorTotal;ValorImpostos;ValorTotalComImpostos");

            foreach (var l in linhas.OrderBy(x => x.ClienteNome).ThenByDescending(x => x.DataAbertura).ThenByDescending(x => x.OrdemServicoId))
            {
                sb.Append(l.OrdemServicoId).Append(';');
                sb.Append(l.DataAbertura.ToString("yyyy-MM-dd")).Append(';');
                sb.Append(l.DataConclusao.HasValue ? l.DataConclusao.Value.ToString("yyyy-MM-dd") : "").Append(';');
                sb.Append(l.Status).Append(';');
                sb.Append(l.ClienteId).Append(';');
                sb.Append(EscapeCsv(l.ClienteNome)).Append(';');
                sb.Append(l.ValorTotal.ToString("N2")).Append(';');
                sb.Append(l.ValorImpostos.ToString("N2")).Append(';');
                sb.Append(l.ValorTotalComImpostos.ToString("N2"));
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
        }

        private sealed class ComboItem
        {
            public string Text { get; set; }
            public object Value { get; set; }
            public override string ToString() { return Text; }
        }
    }
}
