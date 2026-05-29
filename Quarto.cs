using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservas
{
    public class Quarto
    {
        public int Numero { get; set; }
        public string Tipo { get; set; }
        public decimal Preco { get; set; }
        public bool Reservado { get; set; } = false;

        public Quarto(int numero, string tipo, decimal preco)
        {
            Numero = numero;
            Tipo = tipo;
            Preco = preco;
            Reservado = false;
        }
    }
}
