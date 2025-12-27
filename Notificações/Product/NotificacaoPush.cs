namespace Notificações.Product
{
    public class NotificacaoPush : Notificacao
    {
        public NotificacaoPush(string m) : base(m) { }
        public override void enviarNotificacao()
        {
            Console.WriteLine(Mensagem + " - via Push.");
        }
    }
}
