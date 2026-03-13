using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Peliculas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        OleDbConnection conBD = new OleDbConnection();
        string sAccion = "";

        public void abrirConexion()
        {
            try
            {
                if (conBD.State != ConnectionState.Open)
                {
                    string rutaBD = Application.StartupPath + @"\Peliculas.accdb";

                    conBD.ConnectionString =
                    @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="  + rutaBD + ";Persist Security Info=False;";

                    conBD.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        public void cerrarConexion()
        {
            if (conBD.State == ConnectionState.Open)
            {
                conBD.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            abrirConexion();
            activarAcciones();
        }

        private void activarAcciones()
        {
            btnConsulta.Enabled = true;
            btnAlta.Enabled = true;
            btnBaja.Enabled = true;
            btnModificacion.Enabled = true;

            btnAceptar.Enabled = false;
            btnCancelar.Enabled = false;

            sAccion = "";
        }

        private void desactivarAcciones()
        {
            btnConsulta.Enabled = false;
            btnAlta.Enabled = false;
            btnBaja.Enabled = false;
            btnModificacion.Enabled = false;

            btnAceptar.Enabled = true;
            btnCancelar.Enabled = true;
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            sAccion = "Consulta";
            desactivarAcciones();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            sAccion = "Alta";
            desactivarAcciones();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            sAccion = "Baja";
            desactivarAcciones();
        }

        private void btnModificacion_Click(object sender, EventArgs e)
        {
            sAccion = "Modificacion";
            desactivarAcciones();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            activarAcciones();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            cerrarConexion();
            this.Close();
        }
        
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            abrirConexion();

            try
            {
                if (sAccion == "Consulta")
                {
                    string sql = "SELECT * FROM Peliculas WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);
                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    OleDbDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtTitulo.Text = dr["Titulo"].ToString();
                        txtDuracion.Text = dr["Duracion"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No existe ese registro");
                    }
                }

                if (sAccion == "Alta")
                {
                    string sql = "INSERT INTO Peliculas (Titulo, Duracion) VALUES (?,?)";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                    cmd.Parameters.AddWithValue("@Duracion", txtDuracion.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registro insertado");
                }

                if (sAccion == "Modificacion")
                {
                    string sql = "UPDATE Peliculas SET Titulo=?, Duracion=? WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                    cmd.Parameters.AddWithValue("@Duracion", txtDuracion.Text);
                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registro modificado");
                }

                if (sAccion == "Baja")
                {
                    string sql = "DELETE FROM Peliculas WHERE Codigo=?";

                    OleDbCommand cmd = new OleDbCommand(sql, conBD);

                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registro eliminado");
                }

                activarAcciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}