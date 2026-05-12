using System;
using System.Reflection;
using System.Windows.Forms;
using TestePraticoDevCSharp.Services.Auth;

namespace TestePraticoDevCSharp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();

            var thisApp = Assembly.GetExecutingAssembly();
            AssemblyName name = new AssemblyName(thisApp.FullName);
            var VersionNumber = "v. " + name.Version;

            lbVersion.Text = VersionNumber;
            this.KeyPreview = true;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                _authService.Login(txtLogin.Text, txtSenha.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
    }
}
