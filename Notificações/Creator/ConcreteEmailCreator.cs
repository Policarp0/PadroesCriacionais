using Notificações.Product;

namespace Notificações.Creator
{
    public class ConcreteEmailCreator : NotificacaoCreator
    {
        public override Notificacao CriarNotificacao(string m) => new NotificacaoEmail(m);
    }
}
