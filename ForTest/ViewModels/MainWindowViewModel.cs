using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ForTest.Models;
using ForTest.Models.Figure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ForTest.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public List<FigureKindItem> FigureKinds { get; set; }

        [ObservableProperty]
        private FigureKindItem? selectedFigureKind;

        [ObservableProperty]
        private decimal figureCount = 1;

        public ObservableCollection<Figure> Figures { get; } = new();

        public MainWindowViewModel() 
        {
            FigureKinds = Enum.GetValues<FigureKind>().Select(k => new FigureKindItem(k)).ToList();

            // По умолчанию поставим 1-ый элемент
            SelectedFigureKind = FigureKinds.FirstOrDefault();
        }

        [RelayCommand]
        private void Draw()
        {
            // Очищаем поле перед отрисовкой
            Figures.Clear();

            int count = Convert.ToInt32(FigureCount);

            for (int i = 0; i < count; i++)
            {
                if (SelectedFigureKind != null)
                {
                    Figure figure = CreateFigure(SelectedFigureKind.Value);

                    // Смещение хардкорное
                    figure.X = 50 + i * 20;
                    figure.Y = 50 + i * 20;

                    Figures.Add(figure);
                }
                else
                {
                    // Придумать
                }
                
            }
        }

        [RelayCommand]
        private void ClearField()
        {
            Figures.Clear();
        }

        private Figure CreateFigure(FigureKind kind)
        {
            Figure figure;

            if (kind == FigureKind.Circle)
            {
                figure = new Circle();
                figure.Width = 50;
                figure.Height = 50;
            }
            else if (kind == FigureKind.Ellipse)
            {
                figure = new Ellipse();
                figure.Width = 75;
                figure.Height = 120;
            }
            else if (kind == FigureKind.Triangle)
            {
                figure = new Triangle();
                figure.Width = 50;
                figure.Height = 50;
            }
            else if (kind == FigureKind.Square)
            {
                figure = new Square();
                figure.Width = 50;
                figure.Height = 50;
            }
            else if (kind == FigureKind.Quadrilateral)
            {
                figure = new Quadrilateral();
                figure.Width = 50;
                figure.Height = 50;
            }
            else
                throw new ArgumentException("Неизвестный тип фигуры");
            
            figure.Stroke = Brushes.Blue;
            figure.StrokeThickness = 2;

            return figure;
        }
    }
}
