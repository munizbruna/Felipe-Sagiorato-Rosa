namespace EstoqueMaterialC.Api.Models
{
    public class MovimentacaoEstoque
    {
        public int Id { get; set; }
        public DateTime DataMovimentacao { get; set; }
        public string TipoMovimentacao { get; set; }
        public int Quantidade { get; set; }

        public int ProdutoId { get; set; }
        public virtual Produto? Produto { get; set; }

        public int UsuarioId { get; set; }
        public virtual Usuario?  Usuario { get; set; }
    }
}
