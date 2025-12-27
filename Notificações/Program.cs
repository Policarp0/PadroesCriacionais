using Notificações.Creator;
using Notificações.Product;

Notificacao note = new ConcreteSmsCreator().CriarNotificacao("Sua vila está sendo atacada!");
note.enviarNotificacao();
var note2 = new ConcretePushCreator().CriarNotificacao("Você é o ouvinte numero 86!");
note2.enviarNotificacao();
var note3 = new ConcreteEmailCreator().CriarNotificacao("Pague o aluguel!");
note3.enviarNotificacao();
