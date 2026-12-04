using System.Windows;
using ISA.Presenter.MVVM;

namespace ISA.WpfView
{
    public class BaseView : Window
    {
        public void BindViewModel(ViewModel viewModel)
        {
            DataContext = viewModel;
        }
    }
}
