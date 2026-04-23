namespace UniverseGames.UI.Models
{
    public class ProdutoModel
    {
        public int Id { get; set; }
        public decimal Preco { get; set; }
        public int CategoriaId { get; set; }

        // opcional (pra exibir no grid)
        public string Nome { get; set; } = string.Empty;
        public string CategoriaNome { get; set; } = string.Empty;
    }
}