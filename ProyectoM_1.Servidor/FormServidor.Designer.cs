namespace ProyectoM_1.Servidor
{
    partial class FormServidor
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnIniciar = new Button();
            btnDetener = new Button();
            btnAbrirCliente = new Button();
            lblTitulo = new Label();
            lblEstado = new Label();
            lblEventos = new Label();
            rtbLog = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(65, 410);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(75, 23);
            btnIniciar.TabIndex = 0;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += button1_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(169, 410);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(75, 23);
            btnDetener.TabIndex = 1;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += button2_Click;
            // 
            // btnAbrirCliente
            // 
            btnAbrirCliente.Location = new Point(264, 410);
            btnAbrirCliente.Name = "btnAbrirCliente";
            btnAbrirCliente.Size = new Size(130, 23);
            btnAbrirCliente.TabIndex = 2;
            btnAbrirCliente.Text = "Abrir Cliente";
            btnAbrirCliente.UseVisualStyleBackColor = true;
            btnAbrirCliente.Click += button3_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F);
            lblTitulo.Location = new Point(35, 35);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(177, 30);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "AutoMarket  TCP";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(308, 54);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(100, 15);
            lblEstado.TabIndex = 4;
            lblEstado.Text = "Servidor detenido";
            lblEstado.Click += lblEstado_Click;
            // 
            // lblEventos
            // 
            lblEventos.AutoSize = true;
            lblEventos.Location = new Point(34, 97);
            lblEventos.Name = "lblEventos";
            lblEventos.Size = new Size(113, 15);
            lblEventos.TabIndex = 5;
            lblEventos.Text = "Eventos del Servidor";
            // 
            // rtbLog
            // 
            rtbLog.Location = new Point(34, 115);
            rtbLog.Name = "rtbLog";
            rtbLog.Size = new Size(386, 274);
            rtbLog.TabIndex = 6;
            rtbLog.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(308, 39);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 9;
            label1.Text = "Servidor TCP Estado";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(276, 97);
            label2.Name = "label2";
            label2.Size = new Size(144, 15);
            label2.TabIndex = 10;
            label2.Text = "IP:127.0.0.1 / Puerto:15500";
            // 
            // FormServidor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 445);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rtbLog);
            Controls.Add(lblEventos);
            Controls.Add(lblEstado);
            Controls.Add(lblTitulo);
            Controls.Add(btnAbrirCliente);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            Name = "FormServidor";
            Text = "Form1";
            FormClosing += FormServidor_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIniciar;
        private Button btnDetener;
        private Button btnAbrirCliente;
        private Label lblTitulo;
        private Label lblEstado;
        private Label lblEventos;
        private RichTextBox rtbLog;
        private Label label1;
        private Label label2;
    }
}
