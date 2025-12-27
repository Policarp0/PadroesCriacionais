namespace Notificações.Product
{
    public class NotificacaoEmail : Notificacao
    {
        public NotificacaoEmail(string m) : base(m) { }
        public override void enviarNotificacao()
        {
            Console.WriteLine(Mensagem + " - via Email.");
        }
    }
}
