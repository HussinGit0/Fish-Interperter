namespace FishInterpreter.Lib.Execution.EventArgs;

public class SmellsFishyEventArgs
{
    public string Message { get; private set; }

    public SmellsFishyEventArgs()
    {
        Message = string.Empty;
    }

    public SmellsFishyEventArgs(string message)
    {
        Message = message;
    }
}
