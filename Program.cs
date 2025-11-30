using PowerArgs;

namespace ResXManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Args.InvokeAction<ActionsService>(args);
        }
    }
}
