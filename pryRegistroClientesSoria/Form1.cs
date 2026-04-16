using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryRegistroClientesSoria
{
    public partial class frmRegistroCLientes : Form
    {
        public frmRegistroCLientes()
        {
            InitializeComponent();
        }
       

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (vector.IND < vector.Clientes.Length)
            {
                Int32 i = 0;
                while (vector.Clientes[i].CampoCodigo != Convert.ToInt32(mskCodigo.Text) && i < vector.IND)
                {
                    i++;
                }
                if (i == vector.IND)

                {
                    vector.Clientes[vector.IND].CampoCodigo = Convert.ToInt32(mskCodigo.Text);
                    vector.Clientes[vector.IND].CampoUsuario = mskUsuario.Text;
                    vector.Clientes[vector.IND].CampoDeuda = Convert.ToDecimal(mskDeuda.Text);
                    vector.Clientes[vector.IND].CampoLimite = Convert.ToDecimal(mskLimite.Text);
                    vector.IND++;
                    MessageBox.Show("Los datos se cargaron correctamente", "Datos Cargados",
                        MessageBoxButtons.OK);
                    Limpiar();
                }
                else
                {
                    MessageBox.Show("El codigo existe ingrese otro");
                    mskCodigo.Text = "";
                }

            }
            else
            {
                MessageBox.Show("No es posible cargar mas datos", "Espacio lleno",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Limpiar();
                btnCargar.Enabled = false;

            }


        }

        private void Listar()
        {
            Decimal total = 0;
            dgvRegistro.Rows.Clear();
            for (Int32 i = 0; i < vector.IND; i++)
            {
                dgvRegistro.Rows.Add(vector.Clientes[i].CampoCodigo,
                    vector.Clientes[i].CampoUsuario,
                    vector.Clientes[i].CampoDeuda,
                   vector.Clientes[i].CampoLimite);

                total = total + vector.Clientes[i].CampoDeuda;
            }
        }
    
        private void Validar()
        {
            if (mskCodigo.Text != "" && mskDeuda.Text != "" && mskLimite.Text != "" && mskUsuario.Text != "")
            {
                btnCargar.Enabled = true;
            }
            else 
            {
                btnCargar.Enabled=false;

            }
        }

        private void Limpiar()
        {
            mskCodigo.Text = "";
            mskDeuda.Text = "";
            mskLimite.Text = ""; 
            mskUsuario.Text = "";
           
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void mskLimite_TextChanged(object sender, EventArgs e)
        {
            if (mskLimite.TextLength==0)
            {
                btnCargar.Enabled = false;

            }
            else
            {
                btnCargar.Enabled = true;
            }

        }

        private void mskUsuario_TextChanged(object sender, EventArgs e)
        {
            if (mskUsuario.TextLength == 0)
            {
                btnCargar.Enabled = false;

            }
            else
            {
                btnCargar.Enabled = true;
            }
        }

        private void mskDeuda_TextChanged(object sender, EventArgs e)
        {
            if (mskDeuda.TextLength == 0)
            {
                btnCargar.Enabled = false;

            }
            else
            {
                btnCargar.Enabled = true;
            }
        }

        private void mskCodigo_TextChanged(object sender, EventArgs e)
        {
            if (mskCodigo.TextLength == 0)
            {
                btnCargar.Enabled = false;

            }
            else
            {
                btnCargar.Enabled = true;
            }
        }

        private void mskCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar();
        }

        private void mskDeuda_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar();
        }


        private void mskUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar();
        }

        private void mskLimite_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validar();
        }

        private void frmRegistroCLientes_Load(object sender, EventArgs e)
        {

        }

        private void gbCargaDatos_Enter(object sender, EventArgs e)
        {

        }

      
    }
}
