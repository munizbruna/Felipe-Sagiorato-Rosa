namespace EstoqueMaterialC.Api.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string Tensao { get; set; }
        public string Marca { get; set; }
        public int EstoqueAtual { get; set; }
        public int EstoqueMinimo { get; set; }

    }
}
