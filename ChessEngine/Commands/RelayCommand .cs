using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ChessEngine.Commands
{
    class RelayCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public Action<object> _Execute {  get; set; }
        public Predicate<object> _CanExecute { get; set; }
        public RelayCommand(Action<object> executeMethod, Predicate<object> CanExecuteMethod) 
        {
            _Execute = executeMethod;
            _CanExecute = CanExecuteMethod;
        }
        public bool CanExecute(object?  parameter)
        {
            return _CanExecute(parameter);
        }
        public void Execute(object? parameter)
        {
            _Execute(parameter);
        }
    }
}
