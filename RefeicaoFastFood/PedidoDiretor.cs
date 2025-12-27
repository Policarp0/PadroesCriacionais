namespace RefeicaoFastFood
{
    internal class PedidoDiretor
    {
        public void ConstruirPedido(IPedidoContrutor constutor)
        {
            constutor.BuildLanche();
            constutor.BuildSuco();
            constutor.BuildSobremesa();
            constutor.BuildBrinde();
            constutor.BuildTamanho();
        }
    }
}
