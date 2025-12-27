using Notificações.Product;

namespace Notificações.Creator
{
    public class ConcretePushCreator : NotificacaoCreator
    {
        public override Notificacao CriarNotificacao(string m) => new NotificacaoPush(m);
    }
}
