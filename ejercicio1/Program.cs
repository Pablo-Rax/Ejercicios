using System;
using System.Windows.Forms;

namespace SumaNumeros
{
    public partial class Form1 : Form
    {
        private TextBox txtNumero1;
        private TextBox txtNumero2;
        private Button btnSumar;
        private Label lblResultado;
        
        public Form1()
        {
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Text = "Suma de Dos Números";
            this.Size = new System.Drawing.Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Primer número
            Label lbl1 = new Label();
            lbl1.Text = "Primer número:";
            lbl1.Location = new System.Drawing.Point(20, 20);
            lbl1.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lbl1);
            
            txtNumero1 = new TextBox();
            txtNumero1.Location = new System.Drawing.Point(120, 20);
            txtNumero1.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(txtNumero1);
            
            // Segundo número
            Label lbl2 = new Label();
            lbl2.Text = "Segundo número:";
            lbl2.Location = new System.Drawing.Point(20, 50);
            lbl2.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lbl2);
            
            txtNumero2 = new TextBox();
            txtNumero2.Location = new System.Drawing.Point(120, 50);
            txtNumero2.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(txtNumero2);
            
            // Botón sumar
            btnSumar = new Button();
            btnSumar.Text = "Sumar";
            btnSumar.Location = new System.Drawing.Point(80, 80);
            btnSumar.Size = new System.Drawing.Size(100, 30);
            btnSumar.Click += new EventHandler(BtnSumar_Click);
            this.Controls.Add(btnSumar);
            
            // Resultado
            lblResultado = new Label();
            lblResultado.Text = "Resultado: ";
            lblResultado.Location = new System.Drawing.Point(20, 120);
            lblResultado.Size = new System.Drawing.Size(200, 20);
            this.Controls.Add(lblResultado);
        }
        
        private void BtnSumar_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNumero1.Text, out double num1) && 
                double.TryParse(txtNumero2.Text, out double num2))
            {
                double resultado = num1 + num2;
                lblResultado.Text = $"Resultado: {num1} + {num2} = {resultado}";
            }
            else
            {
                MessageBox.Show("Por favor ingrese números válidos", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());
        }
    }
}