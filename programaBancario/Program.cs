using programaBancario;
using System;
using System.Collections.Generic;
using System.Linq;

namespace programaBancario
{





    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA BANCARIO POO ===\n");

            Console.WriteLine("nombre del empleado:");
            string nombreEmpleado = Console.ReadLine();
            Console.WriteLine("apellido del empleado:");
            string apellidoEmpleado = Console.ReadLine();
            Console.WriteLine("DNI del empleado:");
            string dniEmpleado = Console.ReadLine();
            Console.WriteLine("ID del empleado:");
            int idEmpleado = int.Parse(Console.ReadLine());
            Console.WriteLine("puesto del empleado:");
            string puestoEmpleado = Console.ReadLine();

            Empleado ejecutivo = new Empleado(nombreEmpleado, apellidoEmpleado,
            dniEmpleado, idEmpleado, puestoEmpleado);
            ejecutivo.MostrarInfo();

            

            Console.WriteLine("nombre del cliente:");
            string nombreCliente = Console.ReadLine();
            Console.WriteLine("apellido del cliente:");
            string apellidoCliente = Console.ReadLine();
            Console.WriteLine("DNI del cliente:");
            string dniCliente = Console.ReadLine();

            Cliente cliente1 = new Cliente(nombreCliente, apellidoEmpleado, dniCliente);
            cliente1.MostrarInfo();


            ejecutivo.AbrirCuentaParaCliente(cliente1, 0);



            Console.WriteLine("\n--- Operaciones del Cliente ---");

            // 4. El cliente interactúa con sus cuentas
            // Accedemos a la primera cuenta de la lista (índice 0)
            if (cliente1.CuentasBancarias.Count > 0)
            {
                Cuenta cuentaPrincipal = cliente1.CuentasBancarias[0];

                Console.WriteLine($"Saldo inicial cuenta principal: ${cuentaPrincipal.ObtenerSaldo()}");
                Console.WriteLine("Que accion desea realizar");
                Console.WriteLine("1.- Depositar");
                Console.WriteLine("2.- Retirar");
                int accion = int.Parse(Console.ReadLine());
                switch (accion)
                {
                    case 1:
                        Console.WriteLine("Ingrese el monto a depositar:");
                        decimal montoDeposito = decimal.Parse(Console.ReadLine());
                        cuentaPrincipal.Depositar(montoDeposito);// Realiza el depósito
                        break;
                    case 2:
                        Console.WriteLine("Ingrese el monto a retirar:");
                        decimal montoRetiro = decimal.Parse(Console.ReadLine());
                        cuentaPrincipal.Retirar(montoRetiro);
                        if (!cuentaPrincipal.Retirar(montoRetiro))// Realiza el retiro
                        {
                            Console.WriteLine("No se pudo completar el retiro por fondos insuficientes.");
                        }
                        break;
                    default:
                        Console.WriteLine("Accion no valida");
                        break;
                }


            }

            // 5. Consultar estado final
            Console.WriteLine("\n--- Resumen Final ---");
            cliente1.ConsultarSaldoTotal();

            Console.ReadLine(); // Pausa para ver el resultado
        }
    }
}
