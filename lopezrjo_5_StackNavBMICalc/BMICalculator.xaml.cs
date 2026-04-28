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

        //Calculate BMI - imperial formula: BMI = (weight in pounds x 703) / (height in inches)^2) 
        double bmi = (weight * 703.0) / Math.Pow(height, 2);

        string status = GetHealthStatus(_selectedGender, bmi);
        string recommendations = GetRecommendation(status);

        string message =
            $"Gender: {_selectedGender}\n" +
            $"BMI: {bmi:F1}\n" +
            $"Health Status: {status}\n" +
            $"Recommendation:\n {recommendations}";

        await DisplayAlertAsync("Your Calculated BMI Results are:", message, "OK");

        //Reset form
        ResetForm();
    }

    private static string GetHealthStatus(string gender, double bmi)
    {
        if (gender == "Male") //Male
        {
            if (bmi < 18.5) return "Underweight";
            else if (bmi < 25) return "Normal weight";
            else if (bmi < 30) return "Overweight";
            else return "Obese";
        }
        else //Female
        {
            if (bmi < 18) return "Underweight";
            else if (bmi < 24) return "Normal weight";
            else if (bmi < 29) return "Overweight";
            else return "Obese";
        }
    }

    private static string GetRecommendation(string status) =>
        status switch
        {
            "Underweight" =>
                "  - Increase calorie intake with nutient -rich foods (e.g, nuts, lean protein, whole grains).\n" +
                "  - Incorporate strenght trainign to build muscle mass.\n" +
                "  - Consult a nutritionist if needed.",
            "Normal weight" =>
                "  - Maintain a balanced diet with proteins, healthy fats , and fiber.\n" +
                "  - Stay physically active with at least 150 minutes of excersice per week.\n" +
                "  - Keep regular check-ups to monitor overall health.",
            "Overweight" =>
                "  - Reduce processed foods and focus on portion control.\n" +
                "  - Engage in regular aerobic excersice (e.g., jogging swimming) and strength training.\n" +
                "  - Drink plenty of water and track your progress.",
            "Obese" =>
                "  - Consult a doctor for personalized guidance.\n" +
                "  - Start with a low-impact excersices (e.g., walking, cycling).\n" +
                "  - Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes.\n" +
                "  - Aviod sugary drinks and maintain a consistent sleep schedule.",

            _ => string.Empty
        };

    private void ResetForm()
    {
        _selectedGender = null;

        BorderMale.Shadow.Brush = _defaultBrush;
        BorderFemale.Shadow.Brush = _defaultBrush;

        SliderHeight.Value = 50;
        SliderWeight.Value = 90;
    }
}