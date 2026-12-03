using ToDo.Desktop.Tarea;
using ToDo.Desktop.Users;
using ToDo.Entities;

namespace ToDo.Desktop
{
    public partial class FrmMain : Form
    {
        public Cuenta MiCuenta;

        public FrmMain(Cuenta cuenta)
        {
            InitializeComponent();
            MiCuenta = cuenta;
            if(MiCuenta.TipoDeCuenta == Entities.Enumerados.TipoCuenta.Empresa)
            {
                equiposToolStripMenuItem.Visible = true;
            }
            else
            {
                equiposToolStripMenuItem.Visible = false;
            }
        }

        private void Tsmi_MisDatos_Click(object sender, EventArgs e)
        {

        }

        private void Tsmi_Logout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Tsmi_Cerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }

        private void Tsmi_Ver_Tareas_Click(object sender, EventArgs e)
        {
            FrmListaTareas frmTareas = new FrmListaTareas(MiCuenta.Id);
            frmTareas.MdiParent = this;
            frmTareas.Show();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmUsuarios frmUsuarios = new FrmUsuarios(MiCuenta.Id);
            frmUsuarios.MdiParent = this;
            frmUsuarios.Show();
        }

        private void equiposToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
