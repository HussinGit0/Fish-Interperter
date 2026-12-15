namespace FishInterpreter.Lib.Execution.Instructions;

/// <summary>
/// An interface defining a fish instruction.
/// </summary>
public interface IFishInstruction
{
    /// <summary>
    /// Executes the method inside the Interperter class related to this instruction.
    /// </summary>
    /// <param name="interperter">An instance of a fish interperter class.</param>
    public void Execute(Interperter interperter);
}
