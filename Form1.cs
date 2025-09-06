using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1_IA_
{
    public partial  class Form1 : Form
    {
        // Controles
        private TextBox tbNombre, tbApellidos, tbTelefono, tbEdad, tbEstatura;
        private RadioButton rbMasculino, rbFemenino;
        private Button btnGuardar, btnLimpiar;
        private TableLayoutPanel panelPrincipal;

        public Form1()
        {
            // Configuracion de formulario
            this.Text = "Formulario IA v1.0";
            this.Width = 500;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Crear panel principal
            panelPrincipal = new TableLayoutPanel();
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.ColumnCount = 2;
            panelPrincipal.RowCount = 7;
            panelPrincipal.Padding = new Padding(10);
            panelPrincipal.AutoSize = true;
            panelPrincipal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            panelPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));

            this.Controls.Add(panelPrincipal);

            // Inicializar controles
            CrearEtiquetasYTextboxes();
            CrearRadioButtons();
            CrearBotones();
        }

        private void CrearEtiquetasYTextboxes()
        {
            // Nombre
            panelPrincipal.Controls.Add(new Label() { Text = "Nombre:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 0);
            tbNombre = new TextBox();
            panelPrincipal.Controls.Add(tbNombre, 1, 0);

            // Apellidos
            panelPrincipal.Controls.Add(new Label() { Text = "Apellidos:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 1);
            tbApellidos = new TextBox();
            panelPrincipal.Controls.Add(tbApellidos, 1, 1);

            // Telefono
            panelPrincipal.Controls.Add(new Label() { Text = "Telefono:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 2);
            tbTelefono = new TextBox();
            panelPrincipal.Controls.Add(tbTelefono, 1, 2);

            // Edad
            panelPrincipal.Controls.Add(new Label() { Text = "Edad:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 3);
            tbEdad = new TextBox();
            panelPrincipal.Controls.Add(tbEdad, 1, 3);

            // Estatura
            panelPrincipal.Controls.Add(new Label() { Text = "Estatura:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 4);
            tbEstatura = new TextBox();
            panelPrincipal.Controls.Add(tbEstatura, 1, 4);
        }

        private void CrearRadioButtons()
        {
            panelPrincipal.Controls.Add(new Label() { Text = "Genero:", TextAlign = System.Drawing.ContentAlignment.MiddleRight }, 0, 5);

            FlowLayoutPanel panelGenero = new FlowLayoutPanel();
            panelGenero.FlowDirection = FlowDirection.LeftToRight;

            rbMasculino = new RadioButton() { Text = "Masculino" };
            rbFemenino = new RadioButton() { Text = "Femenino" };
            panelGenero.Controls.Add(rbMasculino);
            panelGenero.Controls.Add(rbFemenino);

            panelPrincipal.Controls.Add(panelGenero, 1, 5);
        }

        private void CrearBotones()
        {
            FlowLayoutPanel panelBotones = new FlowLayoutPanel();
            panelBotones.FlowDirection = FlowDirection.LeftToRight;
            panelBotones.Padding = new Padding(0, 10, 0, 0);

            btnGuardar = new Button() { Text = "Guardar", Width = 100 };
            btnLimpiar = new Button() { Text = "Limpiar", Width = 100 };

            btnGuardar.Click += BtnGuardar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;

            panelBotones.Controls.Add(btnGuardar);
            panelBotones.Controls.Add(btnLimpiar);

            panelPrincipal.Controls.Add(panelBotones, 1, 6);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellidos.Text;
            string telefono = tbTelefono.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string genero = rbMasculino.Checked ? "Masculino" : rbFemenino.Checked ? "Femenino" : "";

            string datos = $"Nombre: {nombre}\nApellidos: {apellidos}\nTelefono: {telefono}\nEdad: {edad}\nEstatura: {estatura}\nGenero: {genero}\n";

            try
            {
                string ruta = "3OLIDTS2025-CSharp-IA.txt"; // ruta relativa, archivo se crea en la misma carpeta
                File.AppendAllText(ruta, datos + "\n");
                MessageBox.Show("Datos guardados:\n\n" + datos, "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }
    }
}