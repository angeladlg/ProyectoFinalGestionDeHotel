using GestionDeHotel.CapaDatos;
using GestionDeHotel.CapaEntidad;
using GestionDeHotel.CapaEntidades;
using GestionDeHotel.CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionDeHotel.Utilidades;

namespace GestionDeHotel.CapaPresentacion
{
    public partial class UsuariosForm : Form
    {
        // Instancia de UsuarioCN para acceder a la lógica de negocio
        UsuarioCN cn = new UsuarioCN();
        private int rolUsuario;
        public UsuariosForm(int rol)
        {
            InitializeComponent();
            TemaForm.AplicarTema(this);
            rolUsuario = rol;
        }
        // Carga los usuarios en el DataGridView
        private void CargarUsuarios()
        {
            dataGridViewUsuarios.DataSource = cn.Listar();
        }
        // Carga los roles en el ComboBox
        private void CargarRoles()
        {
            cbRol.DataSource = cn.ListarRoles();

            cbRol.DisplayMember = "nombre";

            cbRol.ValueMember = "id_rol";
        }
        // Evento Load del formulario para cargar usuarios y roles al iniciar
        private void UsuariosForm_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            CargarRoles();
        }
        // Evento para agregar un nuevo usuario
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            UsuarioCN cn = new UsuarioCN();

            Usuario u = new Usuario()
            {
                Nombre = txtNombre.Text,
                Correo = txtCorreo.Text,
                Contrasena = txtPassword.Text,
                IdRol = Convert.ToInt32(cbRol.SelectedValue),
                Estado = true
            };
            // Valida que el correo no exista
            if (cn.Guardar(u))
            {
                MessageBox.Show("Usuario guardado");
                CargarUsuarios();
            }
            // Si el correo ya existe, muestra un mensaje de error
            else
            {
                MessageBox.Show("Error al guardar");
            }
        }
        // Evento para actualizar un usuario seleccionado
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar selección
                if (dataGridViewUsuarios.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un usuario.");
                    return;
                }

                // Validar campos
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Ingrese el nombre.");
                    txtNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCorreo.Text))
                {
                    MessageBox.Show("Ingrese el correo.");
                    txtCorreo.Focus();
                    return;
                }

                if (cbRol.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un rol.");
                    return;
                }

                int idUsuario = Convert.ToInt32(
                    dataGridViewUsuarios.CurrentRow.Cells["id_usuario"].Value);

                using (SqlConnection con = Conexion.GetConexion().CrearConexion())
                {
                    string query = @"UPDATE Usuarios
                             SET nombre = @nombre,
                                 correo = @correo,
                                 contrasena = @contrasena,
                                 id_rol = @rol
                             WHERE id_usuario = @id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());
                    cmd.Parameters.AddWithValue("@contrasena", txtPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("@rol", Convert.ToInt32(cbRol.SelectedValue));
                    cmd.Parameters.AddWithValue("@id", idUsuario);

                    con.Open();

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Usuario actualizado correctamente.");
                        CargarUsuarios();

                        // Limpiar campos
                        txtNombre.Clear();
                        txtCorreo.Clear();
                        txtPassword.Clear();
                        cbRol.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el usuario.");
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("El correo ya está registrado por otro usuario.");
                }
                else
                {
                    MessageBox.Show("Error SQL: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        // Evento para eliminar un usuario seleccionado
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            UsuarioCN cn = new UsuarioCN();
            int id = Convert.ToInt32(dataGridViewUsuarios.CurrentRow.Cells["id_usuario"].Value);

            // Valida que el usuario no se elimine a sí mismo
            if (cn.Eliminar(id))
            {
                MessageBox.Show("Usuario eliminado");
                CargarUsuarios();
            }
        }

        //  
        private void dataGridViewUsuarios_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica que sea columna estado
            if (dataGridViewUsuarios.Columns[e.ColumnIndex].Name == "estado")
            {
                // Obtiene el id del usuario y el nuevo estado del checkbox
                int idUsuario = Convert.ToInt32(
                    dataGridViewUsuarios.CurrentRow.Cells["id_usuario"].Value
                );
                // Convierte el valor del checkbox a booleano
                bool estado = Convert.ToBoolean(
                    dataGridViewUsuarios.CurrentRow.Cells["estado"].Value
                );
                // Actualiza el estado del usuario en la base de datos
                using (SqlConnection con = Conexion.GetConexion().CrearConexion())
                {
                    string query = "UPDATE Usuarios SET estado=@estado WHERE id_usuario=@id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@id", idUsuario);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        // Evento para confirmar el cambio de estado al hacer clic en el checkbox
        private void dataGridViewUsuarios_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // Verifica si la celda actual está en modo de edición (checkbox modificado) y confirma el cambio para que se dispare el evento CellValueChanged
            if (dataGridViewUsuarios.IsCurrentCellDirty)
            {
                dataGridViewUsuarios.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        // Evento para cargar los datos del usuario seleccionado en las cajas de texto y el ComboBox al hacer clic en una fila del DataGridView
        private void dataGridViewUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNombre.Text =
                    dataGridViewUsuarios.Rows[e.RowIndex]
                    .Cells["nombre"].Value.ToString();

                txtCorreo.Text =
                    dataGridViewUsuarios.Rows[e.RowIndex]
                    .Cells["correo"].Value.ToString();

                txtPassword.Text =
                    dataGridViewUsuarios.Rows[e.RowIndex]
                    .Cells["contrasena"].Value.ToString();

                cbRol.SelectedValue =
                    dataGridViewUsuarios.Rows[e.RowIndex]
                    .Cells["id_rol"].Value;
            }
        }
        // Evento para filtrar usuarios por nombre o correo al escribir en el cuadro de búsqueda
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Obtiene la lista completa de usuarios y aplica un filtro en la vista para mostrar solo los que coincidan con el texto de búsqueda en el nombre o correo
            DataTable dt = cn.Listar();
            // Aplica el filtro utilizando la propiedad RowFilter de la vista predeterminada del DataTable, buscando coincidencias parciales con el texto ingresado
            dt.DefaultView.RowFilter =
                $"nombre LIKE '%{txtBuscar.Text}%' OR correo LIKE '%{txtBuscar.Text}%'";
            // Asigna el DataTable filtrado como fuente de datos del DataGridView para mostrar solo los resultados que coincidan con la búsqueda
            dataGridViewUsuarios.DataSource = dt;
            if (dataGridViewUsuarios.Rows.Count > 0)
            {
                dataGridViewUsuarios.Rows[0].Selected = true;
            }
        }
        // Evento para autocompletar el correo al escribir el nombre
        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {
            // Si el campo de correo está vacío, genera un correo automático basado en el nombre ingresado, convirtiendo el nombre a minúsculas, reemplazando espacios por puntos y agregando el dominio "@hotel.com"
            if (txtCorreo.Text == "")
            {
                string nombre = txtNombre.Text
                    .Trim()
                    .ToLower()
                    .Replace(" ", ".");

                txtCorreo.Text = nombre + "@hotel.com";
            }
        }
        // Evento para cerrar el formulario y regresar al menú principal
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
