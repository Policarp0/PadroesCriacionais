namespace Notificações.Product
{
    public class NotificacaoSms : Notificacao
    {
        public NotificacaoSms(string m) : base(m) { }
        public override void enviarNotificacao()
        {
            Console.WriteLine(Mensagem + " - via SMS.");
        }
    }
}
