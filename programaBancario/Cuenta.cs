using System;

namespace programaBancario
{
    public class Cuenta
    {

        public int NumeroCuenta { get; set; }
        private decimal _saldo; // Encapsulamiento: el saldo es privado

        public Cuenta(int numeroCuenta, decimal saldoInicial)
        {
            NumeroCuenta = numeroCuenta;
            _saldo = saldoInicial;
        }

        public void Depositar(decimal monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("El monto a depositar debe ser positivo.");
                return;
            }

            _saldo += monto;
            Console.WriteLine($"[Cuenta {NumeroCuenta}] Depósito de {monto:C} exitoso.");
        }

        public bool Retirar(decimal monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("El monto a retirar debe ser positivo.");
                return false;
            }

            if (monto > _saldo)
            {
                Console.WriteLine($"[Cuenta {NumeroCuenta}] Fondos insuficientes. Saldo actual: {_saldo:C}");
                return false;
            }
            else
            {
                _saldo -= monto;
                Console.WriteLine($"[Cuenta {NumeroCuenta}] Retiro de {monto:C} exitoso.");
                return true;
            }
        }

        public decimal ObtenerSaldo()
        {
            return _saldo;
        }
    }
}
