using System;
using System.Collections.Generic;
using System.Text;

namespace ChessEngine.ViewModels
{
    internal class SquareViewModels : BaseViewModels
    {
        private int _x;

        public int X
        {
            get { return _x; }
            set { SetProperty(ref _x, value); }
        }
        private int _y;

        public int Y
        {
            get { return _y;  }
            set { SetProperty(ref _y, value); }
        }

        private string _pieceName;
        public string PieceName
        {
            get { return _pieceName; }
            set { SetProperty(ref _pieceName, value); }
        }
        private string _brushColor;

        public string BrushColor
        {
            get { return _brushColor; }
            set { SetProperty(ref _brushColor, value); }
        }
        private bool _isSelected;

        public bool IsSelected
        {
            get { return _isSelected; }
            set { SetProperty(ref _isSelected, value); }
        }
    }
}
