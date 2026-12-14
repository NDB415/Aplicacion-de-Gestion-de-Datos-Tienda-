using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ProyectoJonathanDiaz_1;

namespace ProyectoM_1.Servidor
{
    public partial class FormInicio : Form
    {
        public FormInicio()
        {
            InitializeComponent();
        }

        private void btnServidor_Click(object sender, EventArgs e)
        {
            var servidor = new FormServidor();
            servidor.Show();
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            var cliente = new InterfazCliente();
            cliente.Show();
        }
    }
}
