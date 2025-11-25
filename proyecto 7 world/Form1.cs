using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_7_world
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cmbMoneda.Items.Add("EUR (Euro)");
            cmbMoneda.Items.Add("GBP (Libra Esterlina)");
            cmbMoneda.Items.Add("JPY (Yen Japonés)");
            cmbMoneda.Items.Add("MXN (Peso Mexicano)");
            cmbMoneda.SelectedIndex = 0; 

           
            btnConvertir.Click += btnConvertir_Click;
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            double montoBase;
            double tasaConversion = 0.0;
            double resultado;

          
            if (!double.TryParse(txtMonto.Text, out montoBase))
            {
                lblResultado.Text = "Error: Ingrese un monto válido.";
                return;
            }

            
            string monedaSeleccionada = cmbMoneda.SelectedItem.ToString();

            switch (monedaSeleccionada)
            {
                case "EUR (Euro)":
                    tasaConversion = 0.92;
                    break;
                case "GBP (Libra Esterlina)":
                    tasaConversion = 0.79;
                    break;
                case "JPY (Yen Japonés)":
                    tasaConversion = 150.00;
                    break;
                case "MXN (Peso Mexicano)":
                    tasaConversion = 17.10;
                    break;
                default:
                    lblResultado.Text = "Error: Seleccione una moneda.";
                    return;
            }

            
            resultado = montoBase * tasaConversion;

           
            lblResultado.Text = $"{montoBase:F2} USD es igual a {resultado:F2} {monedaSeleccionada.Split('(')[0].Trim()}";
        }
    }
}