namespace FishInterperter.WPF.ViewModel.Generics
{
    using System;
    using System.Windows.Input;

    class GenericCommand: ICommand
    {
        /// <summary>
        /// Private field storing an Action.
        /// </summary>
        private Action<object?> command;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericCommand"/> class.
        /// </summary>
        /// <param name="command">An action delegate.></param>
        public GenericCommand(Action<object?> command)
        {
            this.command = command;
        }

        /// <summary>
        /// Public event for when CanExecute is changed.
        /// </summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Returns the CanExecute state.
        /// </summary>
        /// <param name="parameter">An object.</param>
        /// <returns>Returns the value true.</returns>
        public bool CanExecute(object? parameter)
        {
            return true;
        }

        /// <summary>
        /// Executes the given command.
        /// </summary>
        /// <param name="parameter">An object.</param>
        public void Execute(object? parameter)
        {
            this.command(parameter);
        }
    }
}
