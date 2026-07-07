using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClienteNegocio.DTOs;
using ClienteNegocio.Management;
namespace ClientesCostumers.Vista
{
    public partial class AltaCliente : Form
    {
        public ClienteDTO clienteMod;
        private ClienteManagement management;
        public AltaCliente()

        { 
            InitializeComponent();
            management = new ClienteManagement();
        }

        public AltaCliente(ClienteDTO cliente)
        {
            clienteMod = cliente;
            InitializeComponent();
            management = new ClienteManagement();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (clienteMod != null)
            {
                clienteMod.apellido = apellidotxt.Text;
                clienteMod.email = emailtxt.Text;
                clienteMod.telefono = telefonotxt.Text;
                clienteMod.direccion = direcciontxt.Text;
                clienteMod.nombre = nametxt.Text;
                new ClienteNegocio.Management.ClienteManagement().ModificarCliente(clienteMod);
                this.Close();
            }
            else
            {
                ClienteDTO newcliente = new ClienteDTO();
                newcliente.apellido = apellidotxt.Text;
                newcliente.email = emailtxt.Text;
                newcliente.telefono = telefonotxt.Text;
                newcliente.direccion = direcciontxt.Text;
                newcliente.nombre = nametxt.Text;
                management.AltaCliente(newcliente);
                this.Close();
            }
        }
    }
}
