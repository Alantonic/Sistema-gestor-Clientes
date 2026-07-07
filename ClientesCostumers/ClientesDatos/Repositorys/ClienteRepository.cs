using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using ClientesDatos.Infraestructura;


namespace ClientesDatos.Repositories
{
    public class ClienteRepository
    {
        public List<Clientescustomer> ObtenerClientes()
        {
            List<Clientescustomer> listadoretorno = new List<Clientescustomer>();
            try
            {
                using (var context = new ClientecustomerEntities())
                {
                    listadoretorno = context.Clientescustomer.ToList();
                }
                return listadoretorno;
            }
            catch
            {
                return listadoretorno;
            }
        }
        
        public Clientescustomer ObtenerClientePorId(int idCliente)
        {
            try
            {
                using (var context = new ClientecustomerEntities())
                {
                    return context.Clientescustomer.FirstOrDefault(c => c.id_cliente == idCliente);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void AltaCliente(Clientescustomer cliente)
        {
            using (var context = new ClientecustomerEntities())
            {
                cliente.fecha_registro = DateTime.Now;
                cliente.activo = true;
                context.Clientescustomer.Add(cliente);
                context.SaveChanges();
            }
        }

        public void ModificarCliente(Clientescustomer clienteMod)
        {
            try
            {
                using (var context = new ClientecustomerEntities())
                {
                    Clientescustomer clienteOriginal = context.Clientescustomer
                        .FirstOrDefault(c => c.id_cliente == clienteMod.id_cliente);

                    if (clienteOriginal != null)
                    {
                        clienteOriginal.nombre = clienteMod.nombre;
                        clienteOriginal.apellido = clienteMod.apellido;
                        clienteOriginal.telefono = clienteMod.telefono;
                        clienteOriginal.email = clienteMod.email;
                        clienteOriginal.direccion = clienteMod.direccion;
                        clienteOriginal.activo = clienteMod.activo;

                        context.Entry(clienteOriginal).State = EntityState.Modified;
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void EliminarCliente(int idCliente)
        {
            try
            {
                using (var context = new ClientecustomerEntities())
                {
                    Clientescustomer clienteEliminar = context.Clientescustomer
                        .FirstOrDefault(c => c.id_cliente == idCliente);

                    if (clienteEliminar != null)
                    {
                        context.Clientescustomer.Remove(clienteEliminar);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void BajaLogicaCliente(int idCliente)
        {
            try
            {
                using (var context = new ClientecustomerEntities())
                {
                    Clientescustomer cliente = context.Clientescustomer
                        .FirstOrDefault(c => c.id_cliente == idCliente);

                    if (cliente != null)
                    {
                        cliente.activo = false;
                        context.Entry(cliente).State = EntityState.Modified;
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool VerificarClienteExistente(int idCliente)
        {
            using (var context = new ClientecustomerEntities())
            {
                return context.Clientescustomer.Any(c => c.id_cliente == idCliente);
            }
        }

        public bool VerificarEmailExistente(string email)
        {
            using (var context = new ClientecustomerEntities())
            {
                return context.Clientescustomer.Any(c => c.email == email);
            }
        }
    }
}