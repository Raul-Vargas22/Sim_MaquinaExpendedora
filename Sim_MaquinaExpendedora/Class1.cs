using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sim_MaquinaExpendedora
{
    internal class Producto
    {
        private string nombre;
        private decimal precio;
        private int existencias;

        public Producto(string nombre, decimal precio, int existencias)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.existencias = existencias;
        }
        public void comprar(int cantidad)
        {
            if (existencias >= cantidad)
            {
                existencias = existencias - cantidad;
                decimal total = cantidad * precio;
                Console.WriteLine("total a pagar" + total);
            }
            else
            {
                Console.WriteLine("ya no ahi el producto");
            }
        }
        public void abastecer(int cantidad)
        {
            if (cantidad > 0)
            {
                existencias += cantidad;

            }
            else
            {
                Console.WriteLine("cantidad no valida");
            }

        }
        public void mostrarResultados()
        {
            Console.WriteLine("producto: " + nombre + "\n" + "presio: " + precio + "\n" + "existencias: " + existencias + "\n");
        }

    }
}
