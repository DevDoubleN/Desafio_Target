namespace desafio_dev.Class.Estoque
{
    internal class Estoque
    {
        #region Propriedades

        public int codigoProduto { get; set; }
        public string descricaoProduto { get; set; }
        public int estoque { get; set; }

        #endregion

        #region Construtores

        public Estoque()
        {

        }

        public Estoque(int codigoProduto, string descricaoProduto, int estoque)
        {
            this.codigoProduto = codigoProduto;
            this.descricaoProduto = descricaoProduto; ;
            this.estoque = estoque;
        }

        #endregion
    }
}