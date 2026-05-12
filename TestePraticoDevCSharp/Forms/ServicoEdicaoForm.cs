using System;
using System.Windows.Forms;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Services.Servicos;

namespace TestePraticoDevCSharp.Forms
{
    public partial class ServicoEdicaoForm : Form
    {
        private readonly ServicoService _service;
        private Servico _servico;

        public ServicoEdicaoForm(int? servicoId)
        {
            InitializeComponent();
            _service = new ServicoService();

            if (!servicoId.HasValue)
            {
                _servico = new Servico { Ativo = true };
                lblTitulo.Text = "Serviço - Novo";
            }
            else
            {
                _servico = Obter(servicoId.Value);
                if (_servico == null) throw new BusinessException("Serviço não encontrado.");
                lblTitulo.Text = "Serviço - Edição";
            }

            Bind();
        }

        private Servico Obter(int id)
        {
            foreach (var s in _service.ListarAtivos())
            {
                if (s.Id == id) return s;
            }
            return null;
        }

        private void Bind()
        {
            txtId.Text = _servico.Id <= 0 ? string.Empty : _servico.Id.ToString();
            txtNome.Text = _servico.Nome;
            txtValorBase.Text = _servico.ValorBase.ToString("0.00");
            txtImposto.Text = _servico.PercentualImposto.ToString("0.00");
            chkAtivo.Checked = _servico.Ativo;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                _servico.Nome = txtNome.Text;

                if (!decimal.TryParse(txtValorBase.Text, out var valorBase))
                    throw new BusinessException("Informe um Valor Base válido.");

                if (!decimal.TryParse(txtImposto.Text, out var imposto))
                    throw new BusinessException("Informe um Imposto válido.");

                _servico.ValorBase = valorBase;
                _servico.PercentualImposto = imposto;
                _servico.Ativo = chkAtivo.Checked;

                var id = _service.Salvar(_servico);
                txtId.Text = id.ToString();

                MessageBox.Show(this, "Serviço salvo.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_Minimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
    }
}
