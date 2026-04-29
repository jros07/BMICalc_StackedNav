namespace lopezrjo_5_StackNavBMICalc;

public partial class Recommendations : ContentPage
{
	public Recommendations(string gender, string status)
	{
		InitializeComponent();
        LblTitle.Text = $"Recommendations for {status}";
        LblRecommendations.Text = GetRecommendation(status);
    }

    private static string GetRecommendation(string status) =>
       status switch
       {
           "Underweight" =>
               "  - Increase calorie intake with nutrient-rich foods (e.g, nuts, lean protein, whole grains).\n \n" +
               "  - Incorporate strength training to build muscle mass.\n \n" +
               "  - Consult a nutritionist if needed.",
           "Normal Weight" =>
               "  - Maintain a balanced diet with proteins, healthy fats , and fiber.\n \n" +
               "  - Stay physically active with at least 150 minutes of excersice per week.\n \n" +
               "  - Keep regular check-ups to monitor overall health.",
           "Overweight" =>
               "  - Reduce processed foods and focus on portion control.\n \n" +
               "  - Engage in regular aerobic exercise (e.g., jogging swimming) and strength training.\n \n" +
               "  - Drink plenty of water and track your progress.",
           "Obese" =>
               "  - Consult a doctor for personalized guidance.\n \n" +
               "  - Start with a low-impact exercises (e.g., walking, cycling).\n \n" +
               "  - Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes.\n \n" +
               "  - Avoid sugary drinks and maintain a consistent sleep schedule.",

           _ => string.Empty
       };

    private async void BtnBackResults_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void BtnBackCalculator_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}