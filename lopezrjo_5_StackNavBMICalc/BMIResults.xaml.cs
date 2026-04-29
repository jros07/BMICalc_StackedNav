namespace lopezrjo_5_StackNavBMICalc;

public partial class BMIResults : ContentPage
{

	//Hold values to be passes to the recommendations page
	private readonly string _gender;
	private readonly string _status;


    public BMIResults(string gender, double weight, double height)
	{
		InitializeComponent();
		
		_gender = gender;

        //Calculate BMI - Imperial formula
        double bmi = (weight * 703.0) / Math.Pow(height, 2);
        _status = GetHealthStatus(gender, bmi);

        //Populate UI labels with results
        LblGender.Text = $"Gender: {_gender}";
        LblBMI.Text = $"BMI:  {bmi:F1}";
        LblStatus.Text = $"Health Status:\n{_status}";
    }

    //Get gender specific health status based on BMI
    private static string GetHealthStatus(string gender, double bmi)
    {
        if (gender == "Male") //Male
        {
            if (bmi < 18.5) return "Underweight";
            else if (bmi < 25) return "Normal Weight";
            else if (bmi < 30) return "Overweight";
            else return "Obese";
        }
        else //Female
        {
            if (bmi < 18) return "Underweight";
            else if (bmi < 24) return "Normal Weight";
            else if (bmi < 29) return "Overweight";
            else return "Obese";
        }
    }

    private async void BtnRecommendations_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Recommendations(_gender, _status));
    }

    private async void BtnBack_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}