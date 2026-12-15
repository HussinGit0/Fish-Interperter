namespace FishInterperter.WPF.ViewModel.Generics
{

    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class ObserveableObject: INotifyPropertyChanged
    {
        /// <summary>
        /// PropertyChanged event.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Fires the property changed events.
        /// </summary>
        /// <param name="propertyName">The name of the property which is changed.</param>
        public void OnPropertyChange([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
