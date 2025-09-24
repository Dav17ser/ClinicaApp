using ClinicaApp.Data;
using ClinicaApp.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicaApp.Forms
{
    public partial class FrmUsers : Form
    {
        
        private UserRepository repo = new UserRepository();

        public FrmUsers()
        {
            InitializeComponent();
        }

        private void FrmUsers_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = repo.GetAll();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var user = new User
            {
                Nombre = txtNombre.Text,
                Cedula = txtCedula.Text,
                Correo = txtCorreo.Text,
                Telefono = txtTelefono.Text,
                Rol = txtRol.Text,
                Username = txtUsername.Text,
                Password_Hash = txtPassword.Text
            };

            repo.Add(user);
            CargarUsuarios();
            MessageBox.Show("Usuario agregado correctamente.");
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                var user = new User
                {
                    Id_Usuario = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id_Usuario"].Value),
                    Nombre = txtNombre.Text,
                    Cedula = txtCedula.Text,
                    Correo = txtCorreo.Text,
                    Telefono = txtTelefono.Text,
                    Rol = txtRol.Text,
                    Username = txtUsername.Text
                };

                repo.Update(user);
                CargarUsuarios();
                MessageBox.Show("Usuario actualizado correctamente.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id_Usuario"].Value);
                repo.Delete(id);
                CargarUsuarios();
                MessageBox.Show("Usuario eliminado correctamente.");
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtCedula.Text = row.Cells["Cedula"].Value.ToString();
                txtCorreo.Text = row.Cells["Correo"].Value.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value.ToString();
                txtRol.Text = row.Cells["Rol"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = "";
            }
        }
    }
}