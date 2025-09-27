using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ED_Pacial1Videla
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Pila Pila = new Pila();
        private void btnValidar_Click(object sender, EventArgs e)
        {
            Pila = new Pila();
            dgvPila.Rows.Clear();
            string expresion = txtExpresion.Text;

            foreach (char c in expresion)
            {
                {
                    if (c == '(')
                    {
                        Nodo nodo = new Nodo();
                        nodo.Delimitador = c;
                        Pila.Agregar(nodo);
                    }
                    else if (c == ')')
                    {
                        Nodo eliminado = Pila.Eliminar();
                        if (eliminado == null)
                        {
                            txtResultado.Text = "Error: expresión no válida";
                            Mostrar();
                            return;

                        }
                    }
                }
            }
            if (Pila.Primero == null)
            {
                txtResultado.Text = "Expresión válida";
            }
            else
            {
                txtResultado.Text = "Error: expresión no válida";
            }
            Mostrar();
        }
        private void Mostrar()
        {
            dgvPila.Rows.Clear();
            List<Nodo> nodos = Pila.Listar();
            foreach (Nodo n in nodos)
            {
                dgvPila.Rows.Add(n.Delimitador);
            }
        }

    }
}

