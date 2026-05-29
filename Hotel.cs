using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaReservas
{
    public class Hotel
    {
        public string Nome { get; set; }
        public List<Quarto> Quartos { get; set; } = new List<Quarto>();

        public Hotel(string nome)
        {
            Nome = nome;
        }

        // Adiciona quarto ao hotel
        public void AdicionarQuarto(Quarto quarto)
        {
            Quartos.Add(quarto);
        }

        // Retorna só os quartos disponíveis
        public List<Quarto> QuartosDisponiveis()
        {
            return Quartos.Where(q => !q.Reservado).ToList();
        }

        // Reserva um quarto pelo número
        public bool ReservarQuarto(int numero)
        {
            Quarto quarto = Quartos.FirstOrDefault(q => q.Numero == numero && !q.Reservado);

            if (quarto != null)
            {
                quarto.Reservado = true;
                return true;
            }
            return false;
        }
        // Cancela a reserva de um quarto pelo número
        public bool CancelarReserva(int numero)
        {
            Quarto quarto = Quartos.FirstOrDefault(q => q.Numero == numero && q.Reservado);

            if (quarto != null)
            {
                quarto.Reservado = false;
                return true;
            }
            return false;
        }
    }
}
