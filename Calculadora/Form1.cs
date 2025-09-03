using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();
        }
     
       

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int n1 = int.Parse(txbNumero1.Text);
            int n2 = int.Parse(txbNumero2.Text);
            int resultado;
         

            if (rbtnAdicao.Checked)
            {
                resultado = n1 + n2;
                lblResultado.Text = resultado.ToString();
            }
            else if (rbtnSubtracao.Checked)
            {
                resultado = (n1 - n2);
                lblResultado.Text = resultado.ToString();
            }
            else if (rbtnMultiplicacao.Checked)
            {
                resultado = n1 * n2;
                lblResultado.Text = resultado.ToString();
            }
            else if (rbtnDivisao.Checked)
            {
               
               
                if (n2 == 0)
                {
                    MessageBox.Show("Divisão por zero");
                }
                else
                {
                    resultado = n1 / n2;
                    lblResultado.Text = resultado.ToString();
                }
            }
     
            
        }
    }
}
