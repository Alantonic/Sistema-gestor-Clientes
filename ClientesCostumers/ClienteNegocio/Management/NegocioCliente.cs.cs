using System;
using System.Collections.Generic;     
using ClienteNegocio.DTOs;
using ClienteNegocio.Management;
using ClientesDatos.Repositories;
using ClientesDatos.Infraestructura;


namespace ClienteNegocio.Management
{
    public class ClienteManagement
    {
        public List<ClienteDTO> ObtenerCliente()
        {
            List<Clientescustomer> clientescustomersDatos = new ClientesDatos.Repositories.ClienteRepository().ObtenerClientes();
            List<ClienteDTO> ListadoRetorno = new List<ClienteDTO>();

            foreach (var item in clientescustomersDatos)
            {
                var dto = new ClienteDTO();
                dto.id_cliente = item.id_cliente;
                dto.nombre = item.nombre;
                dto.apellido = item.apellido;
                dto.telefono = item.telefono;
                dto.email = item.email;
                dto.direccion = item.direccion;

                ListadoRetorno.Add(dto);

            }

            return ListadoRetorno;


        }
        public void AltaCliente(ClienteDTO cliente)
        {
            if (cliente == null) return;
            Clientescustomer clienteDB = new Clientescustomer();
            clienteDB.id_cliente = cliente.id_cliente;
            clienteDB.nombre = cliente.nombre;
            clienteDB.apellido = cliente.apellido;
            clienteDB.telefono = cliente.telefono;
            clienteDB.email = cliente.email;
            clienteDB.direccion = cliente.direccion;
            
            new ClientesDatos.Repositories.ClienteRepository().AltaCliente(clienteDB);
        }   
        public void ModificarCliente(ClienteDTO clienteMod) {
            Clientescustomer clienteDB = new Clientescustomer();
            clienteDB.id_cliente = clienteMod.id_cliente;
            clienteDB.nombre = clienteMod.nombre;
            clienteDB.apellido = clienteMod.apellido;
            clienteDB.telefono = clienteMod.telefono;
            clienteDB.direccion = clienteMod.direccion;
            clienteDB.email = clienteMod.email;

            new ClientesDatos.Repositories.ClienteRepository().ModificarCliente(clienteDB);
        }
        public void EliminarCliente(ClienteDTO clienteEliminar)
        {
            new ClientesDatos.Repositories.ClienteRepository().EliminarCliente(clienteEliminar.id_cliente);

        }
        public bool VerificarCliente(int cliente)
        {
            return new ClientesDatos.Repositories.ClienteRepository().VerificarClienteExistente(cliente);
        }
    }
}

    


      
    
