using System;
using System.Collections.Generic;
using System.Text;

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
                if (monto > 0)
                {
                    _saldo += monto;
                    Console.WriteLine($"[Cuenta {NumeroCuenta}] Depósito de ${monto} exitoso.");
                }
                else
                {
                    Console.WriteLine("El monto a depositar debe ser positivo.");
                }
            }

            public bool Retirar(decimal monto)
            {
                if (monto > _saldo)
                {
                    Console.WriteLine($"[Cuenta {NumeroCuenta}] Fondos insuficientes. Saldo actual: ${_saldo}");
                    return false;
                }
                else
                {
                    _saldo -= monto;
                    Console.WriteLine($"[Cuenta {NumeroCuenta}] Retiro de ${monto} exitoso.");
                    return true;
                }
            }

            public decimal ObtenerSaldo()
            {
                return _saldo;
            }
    }
}


