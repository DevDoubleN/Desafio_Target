namespace desafio_dev.Class.Venda
{
    internal class Venda
    {
        #region Propriedades
                
        public string vendedor { get; set; }
        public double valor { get; set; }

        #endregion

        #region Construtores

        public Venda()
        {

        }

        public Venda(string vendedor, double valor)
        {
            this.vendedor = vendedor;
            this.valor = valor;
        }

        #endregion
    }
}