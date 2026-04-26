using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Media;

namespace ChessEngine.ViewModels
{
    internal class MainViewModels
    {
        public ObservableCollection<SquareViewModels> Squares { get; set; } = new ObservableCollection<SquareViewModels>();
        public MainViewModels() {
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    string piece = "";

                    if (row == 1) piece = "black_pawn";
                    else if (row == 6) piece = "white_pawn";
                    else if (row == 0)
                    {
                        if (col == 0 || col == 7) piece = "black_rook";
                        else if (col == 1 || col == 6) piece = "black_knight";
                        else if (col == 2 || col == 5) piece = "black_bishop";
                        else if (col == 3) piece = "black_queen"; 
                        else if (col == 4) piece = "black_king";
                    }
                    else if (row == 7)
                    {
                        if (col == 0 || col == 7) piece = "white_rook";
                        else if (col == 1 || col == 6) piece = "white_knight";
                        else if (col == 2 || col == 5) piece = "white_bishop";
                        else if (col == 3) piece = "white_queen"; 
                        else if (col == 4) piece = "white_king";
                    }
                    string BrushColor = (row + col) % 2 == 0 ? "#B88762" : "#EDD6B0" ;
                       
                    Squares.Add(new SquareViewModels { X = col, Y = row, PieceName = piece, BrushColor = BrushColor, IsSelected = false });
                }
            }
        }
    }
}
