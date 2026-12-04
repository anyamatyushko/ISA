using System;
using System.Collections.Generic;
using System.Windows;
using ISA.Presenter.MVVM;

namespace ISA.WpfView
{
    public class ViewManager
    {
        // Словарь из презентации: сопоставляет конкретный экземпляр ViewModel и открытое окно BaseView
        private readonly Dictionary<ViewModel, BaseView> _vVmComparator = new Dictionary<ViewModel, BaseView>();

        public ViewManager(VMManager vmManager)
        {
            vmManager.OnShowWindowRequested += ShowWindow;
            vmManager.OnShowDialogRequested += ShowDialog;
            vmManager.OnCloseWindowRequested += CloseWindow;
            vmManager.OnShowMessageRequested += ShowMessage;
        }

        // Фабричный метод без рефлексии (строгая проверка типов через pattern matching)
        private BaseView CreateViewForViewModel(ViewModel viewModel)
        {
            BaseView view = viewModel switch
            {
                MainViewModel => new MainWindow(),
                CarEditorViewModel => new CarEditorWindow(),
                BudgetViewModel => new BudgetWindow(),
                _ => throw new InvalidOperationException($"Не найдено окно для {viewModel.GetType().Name}")
            };

            // ViewModel First: присваиваем готовую VM в DataContext окна
            view.BindViewModel(viewModel);
            _vVmComparator[viewModel] = view;

            view.Closed += (_, _) => _vVmComparator.Remove(viewModel);
            return view;
        }

        public void ShowWindow(ViewModel viewModel)
        {
            var view = CreateViewForViewModel(viewModel);
            view.Show();
        }

        public void ShowDialog(ViewModel viewModel, Action<bool> onClosed)
        {
            var view = CreateViewForViewModel(viewModel);
            bool result = view.ShowDialog() ?? false;
            onClosed?.Invoke(result);
        }

        public void CloseWindow(ViewModel viewModel)
        {
            if (_vVmComparator.TryGetValue(viewModel, out var view))
            {
                view.Close();
            }
        }

        private void ShowMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
