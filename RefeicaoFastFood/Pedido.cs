namespace RefeicaoFastFood
{
    internal class Pedido
    {
        //Produto
        public string Lanche { get; set; } = string.Empty;
        public string Suco { get; set; } = string.Empty;
        public string Sobremesa { get; set; } = string.Empty;
        public string Brinde { get; set; } = string.Empty;
        public char Tamanho { get; set; }

        public override string ToString()
        {
            return $"{Lanche},{Suco},{Sobremesa},{Brinde},{Tamanho}";
        }
    }
}
