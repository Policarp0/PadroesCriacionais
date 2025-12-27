namespace RefeicaoFastFood
{
    internal class PedidoFitConstrutor : IPedidoContrutor
    {
        //Concrete Builder
        private Pedido _pedido = new();
        public void BuildLanche() => _pedido.Lanche = "Sanduíche Integral";
        public void BuildSuco() => _pedido.Suco = "Suco Detox";
        public void BuildSobremesa() => _pedido.Sobremesa = "Iogurte Natural";
        public void BuildBrinde() => _pedido.Brinde = "NONE";
        public void BuildTamanho() => _pedido.Tamanho = 'M';

        public Pedido GetPedido()
        {
            return _pedido;
        }
    }
}
