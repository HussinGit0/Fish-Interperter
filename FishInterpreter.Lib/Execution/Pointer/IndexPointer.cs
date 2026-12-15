namespace FishInterpreter.Lib.Execution.Pointer;

using FishInterpreter.Lib.Data;

public class IndexPointer
{
    private Position _position;
    private Vector _moveDirection;

    /// <summary>
    /// Gets or sets a position for the pointer.
    /// </summary>
    public Position Position 
    { 
        get { return _position; }
        set { _position = value; }
    }

    /// <summary>
    /// Gets or sets a moving direction for the pointer.
    /// </summary>
    public Vector MoveDirection
    {
        get { return _moveDirection; }
        set { _moveDirection = value; }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexPointer"/> class.
    /// </summary>
    public IndexPointer()
    {
        _position = new Position();
        _moveDirection = new Vector(1, 0);
    }
}
