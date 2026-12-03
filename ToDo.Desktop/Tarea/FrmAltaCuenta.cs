#region Using
using ToDo.Dominio;
using ToDo.Entities.Enumerados; 
#endregion

namespace ToDo.Desktop.Tarea
{
    public partial class FrmAltaCuenta : Form
    {
        private List<Prioridad> _prioridades =
        [
            Prioridad.Baja,
            Prioridad.Media,
            Prioridad.Alta,
            Prioridad.Critica
        ];

        private Guid _idCuenta;

        public FrmAltaCuenta(Guid idCuenta)
        {
            InitializeComponent();
            CboPrioridad.DataSource = _prioridades;
            dtpFechaLimite.Value = DateTime.Now.AddDays(1);
            _idCuenta = idCuenta;
        }

        private void CboPrioridad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            var selectedItem = comboBox.SelectedItem;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            var miTarea = new Entities.Tarea(_idCuenta, txtNombre.Text, txtDescripcion.Text,
                (int)nudDuracion.Value, CboPrioridad.SelectedItem, dtpFechaLimite.Value,
                CboResponsable.SelectedItem);
            try
            {
                miTarea.IsValid();
                int tareaId = new GestorTarea().CrearTarea(miTarea);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"ERROR",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
