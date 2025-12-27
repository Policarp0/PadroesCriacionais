/*
## *5. Montagem de Refeições em um Fast Food*

*Descrição:*
Um pedido é montado peça a peça: lanche, bebida, sobremesa, brinde, tamanho.
Existem combos pré-definidos, mas todos são montados passo a passo.

*Builders:*

* KidsMealBuilder
* FitnessMealBuilder
* MegaComboBuilder

*Director:*

* MealDirector
*/
using RefeicaoFastFood;

var construtor = new PedidoFitConstrutor();

var diretor = new PedidoDiretor();

diretor.ConstruirPedido(construtor);

var lanche = construtor.GetPedido();

Console.WriteLine(lanche.ToString());   