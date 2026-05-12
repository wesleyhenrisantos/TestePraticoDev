using System;
using System.Web.UI;
using System.Windows.Forms;
using TestePraticoDevCSharp.Domain.Entities;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Infra.Services;
using TestePraticoDevCSharp.Services.Clientes;

namespace TestePraticoDevCSharp.Forms
{
    public partial class ClienteEdicaoForm : Form
    {
        private readonly ClienteService _service;
        private Cliente _cliente;

        public ClienteEdicaoForm(int? clienteId)
        {
            InitializeComponent();
            _service = new ClienteService();
            cbTipo.DataSource = Enum.GetValues(typeof(ClienteTipo)); ;
            if (!clienteId.HasValue)
            {
                _cliente = new Cliente { Ativo = true, DataCadastro = DateTime.Now };
            }
            else
            {
                _cliente = _service.Obter(clienteId.Value);
                if (_cliente == null) throw new BusinessException("Cliente não encontrado.");
            }
            Bind();
        }

        private void hdrBtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void hdrBtnMin_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void Bind()
        {
            txtNome.Text = _cliente.Nome;
            txtDocumento.Text = _cliente.Documento;
            txtEmail.Text = _cliente.Email;
            txtTelefone.Text = _cliente.Telefone;
            chkAtivo.Checked = _cliente.Ativo;
            cbTipo.SelectedItem = _cliente.Tipo;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                _cliente.Nome = txtNome.Text;
                _cliente.Documento = txtDocumento.Text;
                _cliente.Email = txtEmail.Text;
                _cliente.Telefone = txtTelefone.Text;
                _cliente.Ativo = chkAtivo.Checked;

                var id = _service.Salvar(_cliente);
                MessageBox.Show("Cliente salvo.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(this, ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                AppServices.Logger.Error("Erro ao salvar cliente.", ex);
                MessageBox.Show(this, ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
