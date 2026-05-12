using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Infra.Session;
using TestePraticoDevCSharp.Services.Servicos;
using TestePraticoDevCSharp.Services.OrdemServicos;

namespace TestePraticoDevCSharp.Forms
{
    public partial class OrdemServicoEdicaoForm : Form
    {
        private readonly OrdemServicoService _service;
        private OrdemServico _os;
        private System.Drawing.Point _dragOffset;

        public OrdemServicoEdicaoForm(int? ordemServicoId)
        {
            InitializeComponent();
            _service = new OrdemServicoService();

            txtVersao.ReadOnly = true;
            txtVersao.TabStop = false;
            txtTotal.ReadOnly = true;
            txtTotal.TabStop = false;

            txtValorUnit.ReadOnly = true;
            txtValorUnit.TabStop = false;
            txtImposto.ReadOnly = true;
            txtImposto.TabStop = false;

            if (!ordemServicoId.HasValue)
            {
                _os = new OrdemServico
                {
                    Status = OrdemServicoStatus.Aberta,
                    DataAbertura = DateTime.Now,
                    Itens = new List<OrdemServicoItem>()
                };
            }
            else
            {
                _os = _service.Abrir(ordemServicoId.Value);
                if (_os == null) throw new BusinessException("OS não encontrada.");
            }

            Bind();

            lblTitulo.Text = _os.Id <= 0
                ? "Ordem de Serviço - Nova"
                : "Ordem de Serviço - Edição";

        }

        private void btnPesquisarServico_Click(object sender, EventArgs e)
        {
            try
            {
                using (var f = new ServicosForm(selectionMode: true))
                {
                    if (f.ShowDialog(this) == DialogResult.OK && f.ServicoSelecionado != null)
                    {
                        txtServicoId.Text = f.ServicoSelecionado.Id.ToString();
                        txtValorUnit.Text = f.ServicoSelecionado.ValorBase.ToString("0.00");
                        txtImposto.Text = f.ServicoSelecionado.PercentualImposto.ToString("0.00");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPesquisarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                using (var f = new ClientesForm(selectionMode: true))
                {
                    if (f.ShowDialog(this) == DialogResult.OK && f.ClienteSelecionado != null)
                    {
                        txtClienteId.Text = f.ClienteSelecionado.Id.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void Bind()
        {
            txtId.Text = _os.Id <= 0 ? string.Empty : _os.Id.ToString();
            txtClienteId.Text = _os.ClienteId <= 0 ? string.Empty : _os.ClienteId.ToString();
            cmbStatus.DataSource = Enum.GetValues(typeof(OrdemServicoStatus));
            cmbStatus.SelectedItem = _os.Status;
            txtObservacao.Text = _os.Observacao;
            txtVersao.Text = _os.Versao.ToString();

            gridItens.DataSource = null;
            gridItens.DataSource = _os.Itens;

            if (gridItens.Columns["ServicoId"] != null) gridItens.Columns["ServicoId"].HeaderText = "Serviço";
            if (gridItens.Columns["Quantidade"] != null) gridItens.Columns["Quantidade"].HeaderText = "Qtd";
            if (gridItens.Columns["ValorUnitario"] != null) gridItens.Columns["ValorUnitario"].HeaderText = "Valor Unit.";
            if (gridItens.Columns["PercentualImpostoAplicado"] != null) gridItens.Columns["PercentualImpostoAplicado"].HeaderText = "Imposto (%)";
            if (gridItens.Columns["ValorTotalItem"] != null) gridItens.Columns["ValorTotalItem"].HeaderText = "Total Item";

            if (gridItens.Columns["ValorUnitario"] != null) gridItens.Columns["ValorUnitario"].DefaultCellStyle.Format = "N2";
            if (gridItens.Columns["PercentualImpostoAplicado"] != null) gridItens.Columns["PercentualImpostoAplicado"].DefaultCellStyle.Format = "N2";
            if (gridItens.Columns["ValorTotalItem"] != null) gridItens.Columns["ValorTotalItem"].DefaultCellStyle.Format = "N2";

            AtualizarTotais();

            AplicarEstadoEdicao();
        }

        private void AplicarEstadoEdicao()
        {
            var bloqueada = _os.Status == OrdemServicoStatus.Concluida || _os.Status == OrdemServicoStatus.Cancelada;

            btnAdicionarItem.Enabled = !bloqueada;
            btnRemoverItem.Enabled = !bloqueada;

            txtServicoId.Enabled = !bloqueada;
            txtQtd.Enabled = !bloqueada;
            txtValorUnit.Enabled = !bloqueada;
            txtImposto.Enabled = !bloqueada;

            cmbStatus.Enabled = !bloqueada;
            btnSalvar.Enabled = !bloqueada;

            btnConcluir.Enabled = !bloqueada;
            btnCancelarOS.Enabled = !bloqueada;
        }

        private void AtualizarTotais()
        {
            decimal total = 0m;
            if (_os.Itens != null)
            {
                foreach (var item in _os.Itens)
                {
                    var baseCalc = (decimal)item.Quantidade * item.ValorUnitario;
                    var impostos = baseCalc * (item.PercentualImpostoAplicado / 100m);
                    item.ValorTotalItem = baseCalc + impostos;
                    total += item.ValorTotalItem;
                }
            }

            _os.ValorTotal = total;
            txtTotal.Text = _os.ValorTotal.ToString("0.00");
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtClienteId.Text, out var clienteId) || clienteId <= 0)
                {
                    throw new BusinessException("Informe um ClienteId válido.");
                }

                _os.ClienteId = clienteId;
                _os.Status = (OrdemServicoStatus)cmbStatus.SelectedItem;
                _os.Observacao = txtObservacao.Text;

                var id = _service.Salvar(_os);
                txtId.Text = id.ToString();

                MessageBox.Show("OS salva com sucesso.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ConcurrencyException ex)
            {
                MessageBox.Show(ex.Message, "Concorrência", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao salvar OS: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_os.Status == OrdemServicoStatus.Concluida || _os.Status == OrdemServicoStatus.Cancelada)
                    throw new BusinessException("Não é permitido editar itens quando a OS está Concluída ou Cancelada.");

                if (!int.TryParse(txtServicoId.Text, out var servicoId) || servicoId <= 0)
                    throw new BusinessException("Informe um ServicoId válido.");

                var servico = new ServicoService().ListarAtivos().Find(x => x.Id == servicoId);
                if (servico == null)
                    throw new BusinessException("Serviço não encontrado ou inativo.");

                if (!int.TryParse(txtQtd.Text, out var qtd) || qtd <= 0)
                    throw new BusinessException("Informe uma quantidade válida.");

                var valorUnit = servico.ValorBase;
                var imposto = servico.PercentualImposto;

                var item = new OrdemServicoItem
                {
                    ServicoId = servicoId,
                    Quantidade = qtd,
                    ValorUnitario = valorUnit,
                    PercentualImpostoAplicado = imposto
                };

                _os.Itens.Add(item);
                gridItens.DataSource = null;
                gridItens.DataSource = _os.Itens;

                if (gridItens.Columns["ServicoId"] != null) gridItens.Columns["ServicoId"].HeaderText = "Serviço";
                if (gridItens.Columns["Quantidade"] != null) gridItens.Columns["Quantidade"].HeaderText = "Qtd";
                if (gridItens.Columns["ValorUnitario"] != null) gridItens.Columns["ValorUnitario"].HeaderText = "Valor Unit.";
                if (gridItens.Columns["PercentualImpostoAplicado"] != null) gridItens.Columns["PercentualImpostoAplicado"].HeaderText = "Imposto (%)";
                if (gridItens.Columns["ValorTotalItem"] != null) gridItens.Columns["ValorTotalItem"].HeaderText = "Total Item";

                if (gridItens.Columns["ValorUnitario"] != null) gridItens.Columns["ValorUnitario"].DefaultCellStyle.Format = "N2";
                if (gridItens.Columns["PercentualImpostoAplicado"] != null) gridItens.Columns["PercentualImpostoAplicado"].DefaultCellStyle.Format = "N2";
                if (gridItens.Columns["ValorTotalItem"] != null) gridItens.Columns["ValorTotalItem"].DefaultCellStyle.Format = "N2";

                AtualizarTotais();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            if (_os.Status == OrdemServicoStatus.Concluida || _os.Status == OrdemServicoStatus.Cancelada)
            {
                MessageBox.Show(this, "Não é permitido editar itens quando a OS está Concluída ou Cancelada.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (gridItens.CurrentRow == null) return;
            var item = gridItens.CurrentRow.DataBoundItem as OrdemServicoItem;
            if (item == null) return;

            _os.Itens.Remove(item);
            gridItens.DataSource = null;
            gridItens.DataSource = _os.Itens;

            AtualizarTotais();
        }

        private void btnConcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (_os.Id <= 0) throw new BusinessException("Salve a OS antes de concluir.");
                _service.AlterarStatus(_os.Id, _os.Versao, OrdemServicoStatus.Concluida, txtObservacao.Text);
                MessageBox.Show("OS concluída.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelarOS_Click(object sender, EventArgs e)
        {
            try
            {
                if (_os.Id <= 0) throw new BusinessException("Salve a OS antes de cancelar.");
                _service.AlterarStatus(_os.Id, _os.Versao, OrdemServicoStatus.Cancelada, txtObservacao.Text);
                MessageBox.Show("OS cancelada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OrdemServicoEdicaoForm_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = UserSession.UsuarioNome ?? "";
        }

        private void pnlTop_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragOffset = new System.Drawing.Point(e.X, e.Y);
                Capture = true;
                MouseMove += OrdemServicoEdicaoForm_MouseMove;
                MouseUp += OrdemServicoEdicaoForm_MouseUp;
            }
        }

        private void OrdemServicoEdicaoForm_MouseMove(object sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                var screenPoint = pnlTop.PointToScreen(e.Location);
                Location = new System.Drawing.Point(screenPoint.X - _dragOffset.X, screenPoint.Y - _dragOffset.Y - pnlTop.Height);
            }
        }

        private void OrdemServicoEdicaoForm_MouseUp(object sender, MouseEventArgs e)
        {
            Capture = false;
            MouseMove -= OrdemServicoEdicaoForm_MouseMove;
            MouseUp -= OrdemServicoEdicaoForm_MouseUp;
        }
    }
}
