namespace DecoratorPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            INotifier notifier = new EmailNotifier();

            // menambah kemampuan SMS
            notifier = new SmsNotifierDecorator(notifier);

            // menambah kemampuan WhatsApp
            notifier = new WhatsappNotifierDecorator(notifier);

            notifier.Send("Hello world!");

        }
    }

    public interface INotifier
    {
        void Send(string message);
    }

    public class EmailNotifier : INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }

    public abstract class NotifierDecorator : INotifier
    {
        protected readonly INotifier _wrappee;

        protected NotifierDecorator(INotifier notifier)
        {
            _wrappee = notifier;
        }

        public virtual void Send(string message)
        {
            _wrappee.Send(message); // delegasi ke object yang dibungkus
        }
    }

    public class SmsNotifierDecorator : NotifierDecorator
    {
        public SmsNotifierDecorator(INotifier notifier)
            : base(notifier) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"SMS sent: {message}");
        }
    }
    public class WhatsappNotifierDecorator : NotifierDecorator
    {
        public WhatsappNotifierDecorator(INotifier notifier)
            : base(notifier) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"WhatsApp sent: {message}");
        }
    }

}
