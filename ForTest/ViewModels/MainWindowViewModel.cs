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
            Figures.Clear();

            int count = Convert.ToInt32(FigureCount);

            for (int i = 0; i < count; i++)
            {
                Figure figure = CreateFigure(SelectedFigureKind.Value);

                //// Смещение хардкорное
                //figure.X = 50 + i * 20;
                //figure.Y = 50 + i * 20;
                //figure.X = figureSettings.X + i * 20;
                //figure.Y = figureSettings.Y + i * 20;
                figure.X = figureSettings.X + i * figureSettings.Offset;
                figure.Y = figureSettings.Y + i * figureSettings.Offset;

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
    }
}
