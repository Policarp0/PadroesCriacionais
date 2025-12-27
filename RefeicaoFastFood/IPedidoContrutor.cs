namespace RefeicaoFastFood
{
    internal interface IPedidoContrutor
    {
        //Builder
        public void BuildLanche();
        public void BuildSuco();
        public void BuildBrinde();
        public void BuildSobremesa();
        public void BuildTamanho();
        public Pedido GetPedido();
    }
}
