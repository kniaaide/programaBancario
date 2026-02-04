using System;
using System.Collections.Generic;
using System.Text;

namespace programaBancario
{
    
    
      
        public class  Persona
        {
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            private string DNI { get; set; }

            public Persona(string nombre, string apellido, string dni)
            {
                Nombre = nombre;
                Apellido = apellido;
                DNI = dni;
            }

            public virtual void MostrarInfo()
            {
                //imprimir los datos de la persona
            }
        }

 }



