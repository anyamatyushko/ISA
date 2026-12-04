using System;

namespace ISA.Presenter.MVVM
{
    public class VMManager
    {
        // События, на которые подписывается ViewManager в слое View
        public event Action<ViewModel>? OnShowWindowRequested;
        public event Action<ViewModel, Action<bool>>? OnShowDialogRequested;
        public event Action<ViewModel>? OnCloseWindowRequested;
        public event Action<string, string>? OnShowMessageRequested;

        public void ShowWindow(ViewModel viewModel)
        {
            OnShowWindowRequested?.Invoke(viewModel);
        }

        public void ShowDialog(ViewModel viewModel, Action<bool> onClosed)
        {
            OnShowDialogRequested?.Invoke(viewModel, onClosed);
        }

        public void CloseWindow(ViewModel viewModel)
        {
            OnCloseWindowRequested?.Invoke(viewModel);
        }

        public void ShowMessage(string message, string title = "Уведомление")
        {
            OnShowMessageRequested?.Invoke(message, title);
        }
    }
}
