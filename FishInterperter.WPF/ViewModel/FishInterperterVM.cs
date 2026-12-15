using FishInterperter.WPF.ViewModel.Generics;
using FishInterpreter.Lib;
using FishInterpreter.Lib.Execution.Pointer;
using FishInterpreter.Lib.Execution.Storage;
using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Input;

namespace FishInterperter.WPF.ViewModel
{
    public class FishInterperterVM : ObserveableObject
    {
        public CancellationTokenSource? CTS { get; set; }
        private Interperter? _interperter;
        private string? _fishCode;
        private string? _output;
        private string? _stackStream;
        private string? _inputStream;        
        private bool _isEditing;        

        public string? StackStream
        {
            get { return _stackStream; }
            set { _stackStream = value; }
        }

        public string? InputStream
        {
            get { return _inputStream; }
            set { _inputStream = value; }
        }

        public bool IsEditing
        {
            get { return _isEditing; }
            set
            {
                _isEditing = value;
                this.OnPropertyChange(nameof(this.IsEditing));
            }
        }

        public string? Output
        {
            get { return _output; }
            set
            {
                _output = value;
                this.OnPropertyChange(nameof(this.Output));
            }
        }


        public FishInterperterVM()
        {
            this.IsEditing = true;
        }

        public string? FishCode
        {
            get { return _fishCode; }
            set { _fishCode = value; }
        }

        /// <summary>
        /// Gets a command responsible for running the fish interperter code.
        /// </summary>
        public ICommand Run
        {
            get
            {
                return new GenericCommand(async obj =>
                {
                    this.CTS = new CancellationTokenSource();

                    this.IsEditing = false;
                    InstructionStorage instructionStorage = new();
                    instructionStorage.ParseInput(_fishCode);
                    var memory = new FishMemory();
                    if (this.StackStream != null)
                    {
                        this.ParseStack(this.StackStream, memory);
                    }

                    _interperter = new Interperter(
                        new IndexPointer(), 
                        instructionStorage,
                        memory,
                        this.InputStream);

                    this.Output = await _interperter.RunFishCodeAsync(CTS.Token);
                    this.IsEditing = true;
                    this.CTS.Dispose();
                });
            }
        }

        /// <summary>
        /// Cancels an on-going fish process.
        /// </summary>
        public ICommand Cancel
        {
            get
            {
                return new GenericCommand(obj =>
                {
                    if (!_isEditing)
                    {
                        CTS?.Cancel();
                        MessageBox.Show("Cancelled operation");
                    }
                });
            }
        }

        private void ParseStack(string? stackStream, FishMemory memory)
        {
            if (stackStream == null)
                return;

            foreach (string token in stackStream.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (double.TryParse(token, out double value))
                {
                    memory.PushToStack(value);
                }
                
            }
        }
    }
}
