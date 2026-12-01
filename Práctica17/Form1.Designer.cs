namespace Práctica17
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.gprLecturas = new System.Windows.Forms.GroupBox();
            this.prgNivel = new System.Windows.Forms.ProgressBar();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblTemperaturaActual = new System.Windows.Forms.Label();
            this.lblNivelActual = new System.Windows.Forms.Label();
            this.lblNivelEntrada = new System.Windows.Forms.Label();
            this.lblTempEntrada = new System.Windows.Forms.Label();
            this.numNivel = new System.Windows.Forms.NumericUpDown();
            this.numTemperatura = new System.Windows.Forms.NumericUpDown();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.gprEntradas = new System.Windows.Forms.GroupBox();
            this.grpNube = new System.Windows.Forms.GroupBox();
            this.lblWriteKey = new System.Windows.Forms.Label();
            this.lblNube = new System.Windows.Forms.Label();
            this.txtWriteKey = new System.Windows.Forms.TextBox();
            this.gprLecturas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNivel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTemperatura)).BeginInit();
            this.gprEntradas.SuspendLayout();
            this.grpNube.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AccessibleName = "";
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.Black;
            this.lblTitulo.Location = new System.Drawing.Point(18, 29);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(397, 50);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Monitoreo de Tanque";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(27, 88);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(270, 23);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Lectura Simuladas para la Práctica";
            // 
            // gprLecturas
            // 
            this.gprLecturas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gprLecturas.BackColor = System.Drawing.Color.White;
            this.gprLecturas.Controls.Add(this.prgNivel);
            this.gprLecturas.Controls.Add(this.lblEstado);
            this.gprLecturas.Controls.Add(this.lblTemperaturaActual);
            this.gprLecturas.Controls.Add(this.lblNivelActual);
            this.gprLecturas.Location = new System.Drawing.Point(396, 150);
            this.gprLecturas.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gprLecturas.Name = "gprLecturas";
            this.gprLecturas.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gprLecturas.Size = new System.Drawing.Size(812, 394);
            this.gprLecturas.TabIndex = 3;
            this.gprLecturas.TabStop = false;
            this.gprLecturas.Text = "Última Lectura";
            // 
            // prgNivel
            // 
            this.prgNivel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.prgNivel.Location = new System.Drawing.Point(18, 101);
            this.prgNivel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.prgNivel.Name = "prgNivel";
            this.prgNivel.Size = new System.Drawing.Size(776, 29);
            this.prgNivel.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgNivel.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEstado.BackColor = System.Drawing.Color.Wheat;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(18, 250);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(417, 23);
            this.lblEstado.TabIndex = 2;
            this.lblEstado.Text = "SIN LECTURA";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTemperaturaActual
            // 
            this.lblTemperaturaActual.AutoSize = true;
            this.lblTemperaturaActual.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperaturaActual.Location = new System.Drawing.Point(18, 167);
            this.lblTemperaturaActual.Name = "lblTemperaturaActual";
            this.lblTemperaturaActual.Size = new System.Drawing.Size(274, 31);
            this.lblTemperaturaActual.TabIndex = 1;
            this.lblTemperaturaActual.Text = "Temperatura Sin Lectura";
            // 
            // lblNivelActual
            // 
            this.lblNivelActual.AutoSize = true;
            this.lblNivelActual.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNivelActual.Location = new System.Drawing.Point(18, 50);
            this.lblNivelActual.Name = "lblNivelActual";
            this.lblNivelActual.Size = new System.Drawing.Size(201, 31);
            this.lblNivelActual.TabIndex = 0;
            this.lblNivelActual.Text = "Nivel: Sin Lectura";
            // 
            // lblNivelEntrada
            // 
            this.lblNivelEntrada.AutoSize = true;
            this.lblNivelEntrada.Location = new System.Drawing.Point(18, 53);
            this.lblNivelEntrada.Name = "lblNivelEntrada";
            this.lblNivelEntrada.Size = new System.Drawing.Size(132, 23);
            this.lblNivelEntrada.TabIndex = 0;
            this.lblNivelEntrada.Text = "Nivel de Tanque";
            // 
            // lblTempEntrada
            // 
            this.lblTempEntrada.AutoSize = true;
            this.lblTempEntrada.Location = new System.Drawing.Point(18, 157);
            this.lblTempEntrada.Name = "lblTempEntrada";
            this.lblTempEntrada.Size = new System.Drawing.Size(132, 23);
            this.lblTempEntrada.TabIndex = 1;
            this.lblTempEntrada.Text = "Temperatura (C)";
            // 
            // numNivel
            // 
            this.numNivel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numNivel.Location = new System.Drawing.Point(18, 89);
            this.numNivel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numNivel.Name = "numNivel";
            this.numNivel.Size = new System.Drawing.Size(302, 30);
            this.numNivel.TabIndex = 2;
            this.numNivel.Value = new decimal(new int[] {
            65,
            0,
            0,
            0});
            // 
            // numTemperatura
            // 
            this.numTemperatura.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numTemperatura.Location = new System.Drawing.Point(18, 193);
            this.numTemperatura.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numTemperatura.Name = "numTemperatura";
            this.numTemperatura.Size = new System.Drawing.Size(302, 30);
            this.numTemperatura.TabIndex = 3;
            this.numTemperatura.Value = new decimal(new int[] {
            28,
            0,
            0,
            0});
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Location = new System.Drawing.Point(18, 279);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(162, 58);
            this.btnActualizar.TabIndex = 4;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReiniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.btnReiniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReiniciar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReiniciar.ForeColor = System.Drawing.Color.Black;
            this.btnReiniciar.Location = new System.Drawing.Point(191, 279);
            this.btnReiniciar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(128, 58);
            this.btnReiniciar.TabIndex = 5;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // gprEntradas
            // 
            this.gprEntradas.BackColor = System.Drawing.Color.White;
            this.gprEntradas.Controls.Add(this.btnReiniciar);
            this.gprEntradas.Controls.Add(this.btnActualizar);
            this.gprEntradas.Controls.Add(this.numTemperatura);
            this.gprEntradas.Controls.Add(this.numNivel);
            this.gprEntradas.Controls.Add(this.lblTempEntrada);
            this.gprEntradas.Controls.Add(this.lblNivelEntrada);
            this.gprEntradas.Location = new System.Drawing.Point(27, 150);
            this.gprEntradas.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gprEntradas.Name = "gprEntradas";
            this.gprEntradas.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gprEntradas.Size = new System.Drawing.Size(346, 394);
            this.gprEntradas.TabIndex = 2;
            this.gprEntradas.TabStop = false;
            this.gprEntradas.Text = "Capturas de Medición";
            // 
            // grpNube
            // 
            this.grpNube.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpNube.Controls.Add(this.txtWriteKey);
            this.grpNube.Controls.Add(this.lblNube);
            this.grpNube.Controls.Add(this.lblWriteKey);
            this.grpNube.Location = new System.Drawing.Point(24, 555);
            this.grpNube.Name = "grpNube";
            this.grpNube.Size = new System.Drawing.Size(1149, 535);
            this.grpNube.TabIndex = 4;
            this.grpNube.TabStop = false;
            this.grpNube.Text = "Conexión con ThingSpeak";
            // 
            // lblWriteKey
            // 
            this.lblWriteKey.AutoSize = true;
            this.lblWriteKey.Location = new System.Drawing.Point(16, 33);
            this.lblWriteKey.Name = "lblWriteKey";
            this.lblWriteKey.Size = new System.Drawing.Size(114, 23);
            this.lblWriteKey.TabIndex = 0;
            this.lblWriteKey.Text = "Write API Key";
            // 
            // lblNube
            // 
            this.lblNube.AutoSize = true;
            this.lblNube.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNube.Location = new System.Drawing.Point(16, 67);
            this.lblNube.Name = "lblNube";
            this.lblNube.Size = new System.Drawing.Size(244, 20);
            this.lblNube.TabIndex = 1;
            this.lblNube.Text = "Escriba la Write API Key de su canal";
            // 
            // txtWriteKey
            // 
            this.txtWriteKey.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtWriteKey.Location = new System.Drawing.Point(150, 28);
            this.txtWriteKey.Name = "txtWriteKey";
            this.txtWriteKey.Size = new System.Drawing.Size(742, 30);
            this.txtWriteKey.TabIndex = 2;
            this.txtWriteKey.UseSystemPasswordChar = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1226, 754);
            this.Controls.Add(this.grpNube);
            this.Controls.Add(this.gprLecturas);
            this.Controls.Add(this.gprEntradas);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(39)))), ((int)(((byte)(56)))));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(850, 450);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gprLecturas.ResumeLayout(false);
            this.gprLecturas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNivel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTemperatura)).EndInit();
            this.gprEntradas.ResumeLayout(false);
            this.gprEntradas.PerformLayout();
            this.grpNube.ResumeLayout(false);
            this.grpNube.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox gprLecturas;
        private System.Windows.Forms.ProgressBar prgNivel;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblTemperaturaActual;
        private System.Windows.Forms.Label lblNivelActual;
        private System.Windows.Forms.Label lblNivelEntrada;
        private System.Windows.Forms.Label lblTempEntrada;
        private System.Windows.Forms.NumericUpDown numNivel;
        private System.Windows.Forms.NumericUpDown numTemperatura;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.GroupBox gprEntradas;
        private System.Windows.Forms.GroupBox grpNube;
        private System.Windows.Forms.Label lblWriteKey;
        private System.Windows.Forms.Label lblNube;
        private System.Windows.Forms.TextBox txtWriteKey;
    }
}