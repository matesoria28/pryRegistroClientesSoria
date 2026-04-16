using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryRegistroClientesSoria
{
    public partial class frmListadoOrdenado : Form
    {
        public frmListadoOrdenado()
        {
            InitializeComponent();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            switch(cmbCampo.SelectedIndex)
            {
                case 0:
                    if (cmbModo.SelectedIndex == 0)
                    {
                        vector.OrdenarPorCodigoAscendente();
                    }
                    else 
                    {
                        vector.OrdenarPorCodigoDescendente();
                    }
                    break;
                case 1:
                    if (cmbModo.SelectedIndex == 0)
                    {
                        vector.OrdenarPorCodigoAscendente();
                    }
                    else
                    {
                        vector.OrdenarPorCodigoDescendente();
                    }
                    break;

                case 2:
                    if (cmbModo.SelectedIndex == 0)
                    {
                        vector.OrdenarPorCodigoAscendente();
                    }
                    else
                    {
                        vector.OrdenarPorCodigoDescendente();
                    }
                    break;
                case 3:
                    if (cmbModo.SelectedIndex == 0)
                    {
                        vector.OrdenarPorCodigoAscendente();
                    }
                    else
                    {
                        vector.OrdenarPorCodigoDescendente();
                    }
                    break;
            }

            dgvClientes.Rows.Clear();
            for (Int32 i = 0; i < vector.IND; i++)
            { 
                dgvClientes.Rows.Add(vector.Clientes[i].CampoCodigo, vector.Clientes[i].CampoUsuario, vector.Clientes[i].CampoDeuda, vector.Clientes[i].CampoLimite);
            }
        }

        private void frmListadoOrdenado_Load(object sender, EventArgs e)
        {

        }
    }
}
