using Avalonia.Controls;
using ForTest.Models;
using ForTest.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForTest.Services
{
    public class DialogService
    {
        private readonly Window owner;

        public DialogService(Window owner)
        {
            this.owner = owner;
        }

        public async Task<FigureSettings?> ShowSettingsWindowAsync(FigureSettings currentSettings)
        {
            SettingsWindowViewModel viewModel = new SettingsWindowViewModel(currentSettings);

            SettingsWindow window = new SettingsWindow(viewModel);

            FigureSettings? result = await window.ShowDialog<FigureSettings?>(owner);

            return result;
        }
    }
}
