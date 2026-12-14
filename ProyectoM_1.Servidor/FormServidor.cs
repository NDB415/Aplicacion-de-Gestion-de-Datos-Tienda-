using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using ProyectoM_1.Servidor.Conexion;


namespace ProyectoM_1.Servidor
{
    public partial class FormServidor : Form
    {

        private ServidorTCP _servidor;
        private Form _ventanaCliente;

        public FormServidor()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            btnIniciar.Enabled = false;

            try
            {
                await Task.Run(() =>
                {
                    _servidor = new ServidorTCP(AgregarLog);
                    _servidor.Iniciar();
                });

                btnDetener.Enabled = true;
                btnAbrirCliente.Enabled = true;

                lblEstado.Text = "Servidor activo";
                lblEstado.ForeColor = Color.LimeGreen;

                AbrirVentanaCliente();
            }
            catch (Exception ex)
            {
                btnIniciar.Enabled = true;
                AgregarLog($"[ERROR] No se pudo iniciar: {ex.Message}");
                MessageBox.Show(ex.Message, "Error al iniciar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            btnDetener.Enabled = false;

            if (_ventanaCliente != null && !_ventanaCliente.IsDisposed)
            {
                _ventanaCliente.Close();
                _ventanaCliente = null;
            }

            await Task.Run(() => _servidor?.Detener());

            btnIniciar.Enabled = true;
            btnAbrirCliente.Enabled = false;

            lblEstado.Text = "Servidor detenido";
            lblEstado.ForeColor = Color.OrangeRed;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirVentanaCliente();
        }

        private void AbrirVentanaCliente()
        {
            var ventana = new InterfazCliente();

            ventana.FormClosed += (s, ev) =>
            {
                AgregarLog("[DESCONEXIÓN] Ventana cliente cerrada.");
            };

            ventana.Show();
            AgregarLog($"[INFO] Ventana cliente abierta.");
        }

        internal void AgregarLog(string msg)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action<string>(AgregarLog), msg);
                return;
            }

            string ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string linea = $"[{ts}]  {msg}";

            Color color = Color.Black;

            if (msg.Contains("[ERROR]"))
                color = Color.Red;
            else if (msg.Contains("[DESCONEXIÓN]"))
                color = Color.DarkOrange;
            else if (msg.Contains("[CONEXIÓN]"))
                color = Color.Green;
            else if (msg.Contains("[SERVIDOR]") || msg.Contains("[INFO]"))
                color = Color.Black;

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(linea + Environment.NewLine);
            rtbLog.ScrollToCaret();
        }

        private void FormServidor_FormClosing(object sender, FormClosingEventArgs e)
        {
            _servidor?.Detener();
        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
