using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ForTest.Models;
using ForTest.Models.Figure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using ForTest.Services;

namespace ForTest.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private DialogService dialogService;

        public List<FigureKindItem> FigureKinds { get; set; }

        [ObservableProperty]
        private FigureKindItem? selectedFigureKind;

        [ObservableProperty]
        private decimal figureCount = 1;

        public ObservableCollection<Figure> Figures { get; } = new();

        // Настройки
        private FigureSettings figureSettings = new FigureSettings();

        public MainWindowViewModel(DialogService dialogService) 
        {
            this.dialogService = dialogService;

            FigureKinds = Enum.GetValues<FigureKind>().Select(k => new FigureKindItem(k)).ToList();

            // По умолчанию поставим 1-ый элемент
            SelectedFigureKind = FigureKinds.FirstOrDefault();
        }

        [RelayCommand]
        private void Draw()
        {
            if (SelectedFigureKind == null)
                return;

            // Очищаем поле перед отрисовкой
            //Figures.Clear(); наверное не буду очищать. Дам возможность рисовать несколько элементов

            int count = Convert.ToInt32(FigureCount);

            for (int i = 0; i < count; i++)
            {
                Figure figure = CreateFigure(SelectedFigureKind.Value);

                // Смещение и позиционирование
                SetFigurePosition(figure, i);

                Figures.Add(figure);
            }
        }

        [RelayCommand]
        private void ClearField()
        {
            Figures.Clear();
        }

        [RelayCommand]
        private async Task OpenSettingsWindow()
        {
            FigureSettings newSettings;

            newSettings = await dialogService.ShowSettingsWindowAsync(figureSettings);

            if (newSettings == null)
                return;

            figureSettings = newSettings;
        }

        private Figure CreateFigure(FigureKind kind)
        {
            Figure figure;

            if (kind == FigureKind.Circle)
            {
                figure = new Circle();
                figure.Width = figureSettings.Width;
                figure.Height = figureSettings.Height;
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
                figure.Width = figureSettings.Width;
                figure.Height = figureSettings.Height;
            }
            else if (kind == FigureKind.Square)
            {
                figure = new Square();
                figure.Width = figureSettings.Width;
                figure.Height = figureSettings.Height;
            }
            else if (kind == FigureKind.Quadrilateral)
            {
                figure = new Quadrilateral();
                figure.Width = figureSettings.Width;
                figure.Height = figureSettings.Height;
            }
            else
                throw new ArgumentException("Неизвестный тип фигуры");
            
            figure.Stroke = figureSettings.Stroke;
            figure.StrokeThickness = figureSettings.StrokeThickness;

            return figure;
        }

        private void SetFigurePosition(Figure figure, int index)
        {
            double offset = figureSettings.Offset;

            figure.X = figureSettings.X;
            figure.Y = figureSettings.Y;

            if (figureSettings.MoveDirection == MoveDirection.Right)
            {
                figure.X = figureSettings.X + index * offset;
            }
            else if (figureSettings.MoveDirection == MoveDirection.Left)
            {
                figure.X = figureSettings.X - index * offset;
            }
            else if (figureSettings.MoveDirection == MoveDirection.Down)
            {
                figure.Y = figureSettings.Y + index * offset;
            }
            else if (figureSettings.MoveDirection == MoveDirection.Up)
            {
                figure.Y = figureSettings.Y - index * offset;
            }
            else if (figureSettings.MoveDirection == MoveDirection.RightDown)
            {
                figure.X = figureSettings.X + index * offset;
                figure.Y = figureSettings.Y + index * offset;
            }
            else if (figureSettings.MoveDirection == MoveDirection.RightUp)
            {
                figure.X = figureSettings.X + index * offset;
                figure.Y = figureSettings.Y - index * offset;
            }
            else if (figureSettings.MoveDirection == MoveDirection.LeftDown)
            {
                figure.X = figureSettings.X - index * offset;
                figure.Y = figureSettings.Y + index * offset;
            }
            else if (figureSettings.MoveDirection == MoveDirection.LeftUp)
            {
                figure.X = figureSettings.X - index * offset;
                figure.Y = figureSettings.Y - index * offset;
            }
        }
    }
}
