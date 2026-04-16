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
        static public RegCli[] Clientes = new RegCli[10];

        //Declaracion de un indice
        static public Int32 IND = 0;

        static public void OrdenarPorCodigoAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].CampoCodigo > Clientes[i + 1].CampoCodigo)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }

        static public void OrdenarPorCodigoDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].CampoCodigo < Clientes[i + 1].CampoCodigo)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }

        static public void OrdenarPorUsuarioAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].CampoUsuario.CompareTo(Clientes[i + 1].CampoUsuario) > 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }

        }

        static public void OrdenarPorUsuarioDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].CampoUsuario.CompareTo(Clientes[i + 1].CampoUsuario) < 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }
        }

        static public void OrdenarPorLimiteAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].CampoLimite.CompareTo(Clientes[i + 1].CampoLimite) > 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }

        }
        static public void OrdenarPorLimiteDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].CampoLimite.CompareTo(Clientes[i + 1].CampoLimite) < 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }

        }
        static public void OrdenarPorDeudaAscendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].CampoDeuda.CompareTo(Clientes[i + 1].CampoDeuda) > 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }

        }
        static public void OrdenarPorDeudaDescendente()
        {
            Int32 c = 0;
            Int32 i = 0;
            RegCli Aux;
            while (c < IND - 1)
            {
                i = 0;
                while (i < IND - 1)
                {

                    if (Clientes[i].CampoDeuda.CompareTo(Clientes[i + 1].CampoDeuda) < 0)
                    {
                        Aux = Clientes[i];
                        Clientes[i] = Clientes[i + 1];
                        Clientes[i + 1] = Aux;
                    }
                    i++;
                }
                c++;
            }

        }
    }
}
