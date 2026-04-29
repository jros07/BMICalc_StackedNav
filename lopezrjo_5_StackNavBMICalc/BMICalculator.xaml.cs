namespace lopezrjo_5_StackNavBMICalc;

public partial class BMICalculator : ContentPage
{
    //Track Gender
    private string? _selectedGender;

    //Color reused for selected
    private readonly SolidColorBrush _selectedMaleBrush = new SolidColorBrush(Colors.Blue);
    private readonly SolidColorBrush _selectedFemaleBrush = new SolidColorBrush(Colors.HotPink);
    private readonly SolidColorBrush _defaultBrush = new SolidColorBrush(Colors.Black);

    public BMICalculator()
	{
		InitializeComponent();
	}

    private void TapMale_Tapped(object sender, TappedEventArgs e)
    {
        _selectedGender = "Male";
        BorderMale.Shadow.Brush = _selectedMaleBrush;
        BorderFemale.Shadow.Brush = _defaultBrush;
    }

    private void TapFemale_Tapped(object sender, TappedEventArgs e)
    {
        _selectedGender = "Female";
        BorderFemale.Shadow.Brush = _selectedFemaleBrush;
        BorderMale.Shadow.Brush = _defaultBrush;
    }

    private async void BtnCalculatedArea_Clicked(object sender, EventArgs e)
    {
        //ensure gender is selected
        if (string.IsNullOrEmpty(_selectedGender))
        {
            await DisplayAlertAsync("Missing Info", "Please select a gender optinon.", "OK");
            return;
        }

        //get height and weight and ensure they are valid

        double weight = SliderWeight.Value;
        double height = SliderHeight.Value;

        if (weight <= 0 || height <= 0)
        {
            await DisplayAlertAsync("Invalid Input", "Height and weight must be greater than 0.", "OK");
            return;
        }

        await Navigation.PushAsync(new BMIResults(_selectedGender, weight, height));
    }
}