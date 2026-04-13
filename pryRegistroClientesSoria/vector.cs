using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryRegistroClientesSoria
{
    internal class vector
    {
        //declaracion de un Registro
        public struct RegCli
        {
            public Int32 CampoCodigo;
            public String CampoUsuario;
            public decimal CampoDeuda;
            public decimal CampoLimite;
        }
        //Declaracion de un vector
        static public RegCli[] vecClientes = new RegCli[10];

        //Declaracion de un indice
        static public Int32 IND = 0;
    }
}
