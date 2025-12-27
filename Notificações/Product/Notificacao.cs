namespace Notificações.Product
{
    public abstract class Notificacao
    {
        protected string Mensagem { get; }

        public Notificacao(string m) 
        {
            Mensagem = m;
        }
        public abstract void enviarNotificacao();
    }
}
