using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace State
{

    public interface IState
    {
        void Handle(Context context);
    }
    public class ConcreteStateA : IState
    {
        public void Handle(Context context)
        {
            Console.WriteLine("Handling in ConcreteStateA");
            context.State = new ConcreteStateB(); // Transition to next state
        }
    }

    public class ConcreteStateB : IState
    {
        public void Handle(Context context)
        {
            Console.WriteLine("Handling in ConcreteStateB");
            context.State = new ConcreteStateA(); // Transition to next state
        }
    }

    public class Context
    {
        private IState _state;
        public Context(IState state)
        {
            _state = state;
        }
        public IState State
        {
            get { return _state; }
            set { _state = value; }
        }
        public void Request()
        {
            _state.Handle(this);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Context context = new Context(new ConcreteStateA());
            for (int i = 0; i < 5; i++) // Loop to demonstrate state transitions
            {
                context.Request();
            }
            Console.ReadLine(); // Keep the console open
        }
    }
}
