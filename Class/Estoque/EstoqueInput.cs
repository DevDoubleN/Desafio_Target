namespace desafio_dev.Class.Estoque
{
    internal class EstoqueInput
    {
        #region Propriedades

        public List<Estoque> estoque { get; set; }

        #endregion

        #region Construtor

        public EstoqueInput()
        {
            estoque = new List<Estoque>();
        }

        #endregion
    }
}