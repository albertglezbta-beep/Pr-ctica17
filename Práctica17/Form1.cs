using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Práctica17
{
    public partial class Form1 : Form
    {
        private readonly ClienteThingSpeak _thingSpeak = new ClienteThingSpeak();
        private bool _enviando = false;

        public Form1()
        {
            InitializeComponent();
            FormClosing += Form1_FormClosing;
            FormClosed += (s, args) => _thingSpeak.Dispose();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_enviando) return;
            e.Cancel = true;
            lblNube.Text = "Espere a que termine el envío antes de cerrar.";
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            await ActualizarYEnviarAsync();
        }

        private async Task ActualizarYEnviarAsync()
        {
            if (_enviando) return;
            if (string.IsNullOrWhiteSpace(txtWriteKey.Text))
            {
                lblNube.Text = "Escriba la Write API Key de su canal.";
                return;
            }
            if (_thingSpeak.SegundosRestantes > 0)
            {
                lblNube.Text = $"Espere {_thingSpeak.SegundosRestantes} s " +
                    "antes de capturar otra lectura.";
                return;
            }

            var tanque = new Tanque((int)numNivel.Value,
                                   (int)numTemperatura.Value);
            lblNivelActual.Text = $"Nivel: {tanque.Nivel} %";
            lblTemperaturaActual.Text = $"Temperatura: {tanque.Temperatura} °C";
            prgNivel.Value = tanque.Nivel;
            lblEstado.Text = tanque.ObtenerEstado();
            lblEstado.BackColor = tanque.TieneAlerta
                ? Color.FromArgb(254, 243, 199)
                : Color.FromArgb(220, 252, 231);

            _enviando = true;
            btnActualizar.Enabled = btnReiniciar.Enabled = false;
            numNivel.Enabled = numTemperatura.Enabled = txtWriteKey.Enabled = false;
            lblNube.Text = "Enviando a ThingSpeak...";
            try
            {
                long entrada = await _thingSpeak.EnviarAsync(txtWriteKey.Text,
                    tanque.Nivel, tanque.Temperatura, tanque.ObtenerEstado());
                lblNube.Text = $"Guardado confirmado. Entrada {entrada}. " +
                    "Espere 20 s para enviar otra lectura.";
            }
            catch (Exception ex)
            {
                lblNube.Text = "Envío sin confirmar: " + ex.Message;
            }
            finally
            {
                _enviando = false;
                btnActualizar.Enabled = btnReiniciar.Enabled = true;
                numNivel.Enabled = numTemperatura.Enabled = txtWriteKey.Enabled = true;
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            numNivel.Value = 65;
            numTemperatura.Value = 28;
            lblNivelActual.Text = "Nivel: sin lectura";
            lblTemperaturaActual.Text = "Temperatura: sin lectura";
            prgNivel.Value = 0;
            lblEstado.Text = "SIN LECTURA";
            lblEstado.BackColor = Color.FromArgb(233, 238, 245);
            numNivel.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}