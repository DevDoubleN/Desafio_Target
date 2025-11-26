namespace desafio_dev.Class.Venda
{
    internal class VendaInput
    {
        #region Propriedades

        public List<Venda> vendas { get; set; }

        #endregion

        #region Construtor

        public VendaInput()
        {
            vendas = new List<Venda>();
        }

        #endregion
    }
}