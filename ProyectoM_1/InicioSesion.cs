using Microsoft.Win32;
using ProyectoJonathanDiaz_1.Clases;
using ProyectoJonathanDiaz_1.Conexion;
using ProyectoM_1.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoJonathanDiaz_1
{
    internal partial class InicioSesion : Form
    {

        private ClienteTCP _tcp;
        public Cliente ClienteAutenticado { get; private set; } = null;

        public InicioSesion(ClienteTCP tcp)
        {
            InitializeComponent();
            _tcp = tcp;
        }

        private void btnIngresar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIdentificacion.Text))
                    throw new ArgumentException("Ingrese su identificación.");

                // Deshabilitar botón mientras consulta
                btnIngresar.Enabled = false;
                btnIngresar.Text = "Verificando...";

                var resp = _tcp.BuscarCliente(txtIdentificacion.Text.Trim());

                if (resp == null)
                    throw new Exception("Sin respuesta del servidor.");

                var partes = resp.Split(';');

                if (partes[0] != Protocolo.OK)
                    throw new Exception(partes.Length > 1 ? partes[1] : "Error desconocido.");

                // Parsear cliente
                var datos = partes[1].Split('§');
                ClienteAutenticado = new Cliente(
                    int.Parse(datos[0]), datos[1], datos[2],
                    DateTime.Parse(datos[3]), DateTime.Parse(datos[4]),
                    bool.Parse(datos[5]));

                MessageBox.Show(
                    $"Bienvenido, {ClienteAutenticado.NombreCompleto}",
                    "Sesión iniciada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de acceso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Rehabilitar botón
                btnIngresar.Enabled = true;
                btnIngresar.Text = "Ingresar";
                txtIdentificacion.Clear();
                txtIdentificacion.Focus();
            }
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

    }
}
