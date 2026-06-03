using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ForTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ForTest.ViewModels
{
    public partial class SettingsWindowViewModel : ViewModelBase
    {
        public List<ColorItem> Colors { get; set; }

        [ObservableProperty]
        private ColorItem? selectedColor;

        [ObservableProperty]
        private decimal width;

        [ObservableProperty]
        private decimal height;

        [ObservableProperty]
        private decimal strokeThickness;

        [ObservableProperty]
        private double x;

        [ObservableProperty]
        private double y;

        [ObservableProperty]
        private decimal offset;

        public SettingsWindowViewModel()
        {
            // Сначала надо создать цвет иначе будет потом ошибка
            Colors = CreateColors();

            Width = 50;
            Height = 50;
            StrokeThickness = 2;
            X = 0; 
            Y = 0;
            Offset = 5;
            SelectedColor = Colors.FirstOrDefault(c => c.Name == "Blue");

            if (SelectedColor == null)
            {
                SelectedColor = Colors.FirstOrDefault();
            }
        }

        public SettingsWindowViewModel(FigureSettings settings)
        {
            // Сначала надо создать цвет иначе будет потом ошибка
            Colors = CreateColors();

            Width = Convert.ToDecimal(settings.Width);
            Height = Convert.ToDecimal(settings.Height);
            StrokeThickness = Convert.ToDecimal(settings.StrokeThickness);
            X = Convert.ToDouble(settings.X);
            Y = Convert.ToDouble(settings.Y);
            Offset = Convert.ToDecimal(settings.Offset);

            SelectedColor = Colors.FirstOrDefault(c => c.Name == settings.StrokeColorName);

            if (SelectedColor == null)
            {
                SelectedColor = Colors.FirstOrDefault();
            }
        }

        public FigureSettings GetSettings()
        {
            FigureSettings settings = new FigureSettings();

            settings.Width = Convert.ToDouble(Width);
            settings.Height = Convert.ToDouble(Height);
            settings.StrokeThickness = Convert.ToDouble(StrokeThickness);
            settings.X = Convert.ToDouble(X);
            settings.Y = Convert.ToDouble(Y);
            if (SelectedColor != null)
            {
                settings.Stroke = SelectedColor.Brush;
                settings.StrokeColorName = SelectedColor.Name;
            }
            settings.Offset = Convert.ToDouble(Offset);

            return settings;
        }

        private List<ColorItem> CreateColors()
        {
            List<ColorItem> result = new List<ColorItem>();

            PropertyInfo[] properties = typeof(Avalonia.Media.Colors).GetProperties(
                BindingFlags.Public | BindingFlags.Static);

            foreach (PropertyInfo property in properties)
            {
                if (property.PropertyType == typeof(Color))
                {
                    object? value = property.GetValue(null);

                    if (value != null)
                    {
                        Color color = (Color)value;

                        ColorItem item = new ColorItem(property.Name, color);

                        result.Add(item);
                    }
                }
            }

            return result;
        }
    }
}
