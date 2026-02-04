using System;
using System.Collections.Generic;
using System.Text;

namespace programaBancario
{


    public class Cliente : Persona
    {
        // Relación: Un Cliente TIENE muchas Cuentas
        public List<Cuenta> CuentasBancarias { get; set; }

        public Cliente(string nombre, string apellido, string dni)
            : base(nombre, apellido, dni) // Llama al constructor de Persona
        {
            CuentasBancarias = new List<Cuenta>();
        }
        // Método para agregar una cuenta al cliente
        public void AgregarCuenta(Cuenta nuevaCuenta)
        {
            CuentasBancarias.Add(nuevaCuenta);
        }

        public void ConsultarSaldoTotal()
        {
            decimal total = CuentasBancarias.Sum(c => c.ObtenerSaldo());
            Console.WriteLine($"Cliente {Nombre} tiene un saldo total de: ${total} en sus {CuentasBancarias.Count} cuentas.");
        }
        // Sobrescribe el método MostrarInfo para incluir detalles del cliente
        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Rol: Cliente | Cuentas activas: {CuentasBancarias.Count}");
        }
        // Métodos adicionales para interactuar con las cuentas pueden ser añadidos aquí
    }

}



