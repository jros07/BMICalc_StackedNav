using Microsoft.Extensions.DependencyInjection;

namespace lopezrjo_5_StackNavBMICalc
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new BMICalculator()));
        }
    }
}