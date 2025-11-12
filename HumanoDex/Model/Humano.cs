using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanoDex.Model
{
    public class Humano
    {
        private int id;
        private string nome;
        private int idade;
        private decimal peso;
        private decimal altura;
        private string genero;
        private string foto;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public int Idade { get => idade; set => idade = value; }
        public decimal Peso { get => peso; set => peso = value; }
        public decimal Altura { get => altura; set => altura = value; }
        public string Genero { get => genero; set => genero = value; }
        public string Foto { get => foto; set => foto = value; }
    }
}
