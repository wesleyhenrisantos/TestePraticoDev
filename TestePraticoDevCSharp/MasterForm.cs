using System;
using System.Windows.Forms;
using TestePraticoDevCSharp.Forms;

namespace TestePraticoDevCSharp
{
    public partial class MasterForm : Form
    {
        public MasterForm()
        {
            InitializeComponent();
        }

        private void AbrirNoConteudo(Form form)
        {
            if (form == null) return;

            foreach (Control c in pnlConteudo.Controls)
            {
                c.Dispose();
            }
            pnlConteudo.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlConteudo.Controls.Add(form);
            form.Show();
        }

        private void btn_Minimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirNoConteudo(new ClientesForm());
        }

        private void serviçosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirNoConteudo(new ServicosForm());
        }

        private void ordensDeServiçoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirNoConteudo(new OrdemServicoListaForm());
        }

        private void relatóriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirNoConteudo(new RelatoriosForm());
        }

      
    }
}
