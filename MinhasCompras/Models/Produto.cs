
using SQLite;

namespace MinhasCompras.Models
{
    public class Produto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Descricao { get; set; }
        public double Preco { get; set; }
        public double Quatidade { get; set; }
        public double Total { get => Quatidade * Preco; }
    }
}
