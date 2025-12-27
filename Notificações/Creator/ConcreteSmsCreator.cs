using Notificações.Product;

namespace Notificações.Creator
{
    public class ConcreteSmsCreator : NotificacaoCreator
    {
        public override Notificacao CriarNotificacao(string m)
        {
            return new NotificacaoSms(m);

        }
    }
}
