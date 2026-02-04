using System;
using System.Collections.Generic;
using System.Text;

namespace programaBancario
{
    internal class Empleado:Persona
    {
       
            public int IdEmpleado { get; set; }
            public string Puesto { get; set; }

            public Empleado(string nombre, string apellido, string dni, int idEmpleado, string puesto)
                : base(nombre, apellido, dni)
            {
                IdEmpleado = idEmpleado;
                Puesto = puesto;
            }

            // INTERACCIÓN CLAVE: El empleado realiza una acción sobre el Cliente
            public void AbrirCuentaParaCliente( Cliente cliente, decimal saldoInicial)
            {
                // Generamos un número de cuenta aleatorio simple
                int numCuenta = new Random().Next(1000, 9999);

                Cuenta nuevaCuenta = new Cuenta(numCuenta, saldoInicial);

                // El empleado agrega la cuenta al cliente
                cliente.AgregarCuenta(nuevaCuenta);

                Console.WriteLine($"\n>> EMPLEADO {Nombre} ha abierto la cuenta #{numCuenta} para el cliente {cliente.Nombre}.");
            }

            public override void MostrarInfo()
            {
                base.MostrarInfo();
                Console.WriteLine($"Rol: Empleado | ID: {IdEmpleado} | Puesto: {Puesto}");
            }
        }

    }


