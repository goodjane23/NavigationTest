using NavigationTest.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NavigationTest.Services
{
    public partial class NavigationService
    {
        private readonly Func<Type, ViewModelBase> _viewModelFactory;

        public NavigationService(Func<Type, ViewModelBase> viewModelFactory)
        {
            _viewModelFactory = viewModelFactory;
        }

        public ViewModelBase NavigateTo<TViewModelbase>() where TViewModelbase : ViewModelBase
        {
            return _viewModelFactory.Invoke(typeof(TViewModelbase));
        }
    }
}
