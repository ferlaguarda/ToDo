using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ToDo.Dominio;

namespace ToDo.Desktop.Users
{
    public partial class FrmUsuarios : Form
    {
        private GestorUsuario _gestorUsuario = new GestorUsuario();
        private Guid _cuentaId;

        public FrmUsuarios(Guid id)
        {
            _cuentaId = id;
            InitializeComponent();
            CargarAyudas();
            CargarUsuarios();
        }

        private void CargarAyudas()
        {
            ttHelp.SetToolTip(btnAdd, "Agregar un nuevo usuario");
            ttHelp.SetToolTip(btnSearch, "Buscar un usuario");
            ttHelp.SetToolTip(btnInfo, "Ver información del usuario seleccionado");
            ttHelp.SetToolTip(btnEdit, "Editar el usuario seleccionado");
            ttHelp.SetToolTip(btnRemove, "Eliminar el usuario seleccionado");
        }

        private void CargarUsuarios()
        {
            dgvListaUsuarios.DataSource = null;
            dgvListaUsuarios.DataSource = _gestorUsuario.ObtenerUsuariosPorCuenta(_cuentaId);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void btnInfo_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {

        }
    }
}
