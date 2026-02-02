using PsychiApp.Stores;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PsychiApp.Views;

[QueryProperty(nameof(UserId), "id")]
[QueryProperty(nameof(Assessor), "assessor")]
[QueryProperty(nameof(Gender), "gender")]
[QueryProperty(nameof(Age), "age")]
[QueryProperty(nameof(Address), "address")]

// (optional) รับค่าจาก step ก่อนหน้าไว้ส่งต่อ
[QueryProperty(nameof(HappinessScore), "happiness")]
[QueryProperty(nameof(Rq1), "rq1")]
[QueryProperty(nameof(Rq2), "rq2")]
[QueryProperty(nameof(Rq3), "rq3")]
[QueryProperty(nameof(Burn1), "b1")]
[QueryProperty(nameof(Burn2), "b2")]
[QueryProperty(nameof(Burn3), "b3")]
public partial class TwoQPlusPage : ContentPage
{
    public TwoQPlusVm Vm { get; } = new();
    private readonly MentalHealthSurveyStore _store;


    public TwoQPlusPage(MentalHealthSurveyStore store)
    {
        InitializeComponent();
        BindingContext = Vm;
        _store = store;

        // ? restore ถ้าเคยตอบแล้ว
        Vm.Q11 = _store.Q11;
        Vm.Q12 = _store.Q12;
        Vm.Q21 = _store.Q21;

        // init default UI state
        UpdateSegment(Q11Grid, Vm.Q11);
        UpdateSegment(Q12Grid, Vm.Q12);
        UpdateSegment(Q21Grid, Vm.Q21);
    }

    public string UserId { set => Vm.UserId = Uri.UnescapeDataString(value ?? ""); }
    public string Assessor { set => Vm.Assessor = Uri.UnescapeDataString(value ?? ""); }
    public string Gender { set => Vm.Gender = Uri.UnescapeDataString(value ?? ""); }
    public string Age { set => Vm.Age = Uri.UnescapeDataString(value ?? ""); }
    public string Address { set => Vm.Address = Uri.UnescapeDataString(value ?? ""); }

    public string HappinessScore { set => Vm.HappinessScore = Uri.UnescapeDataString(value ?? ""); }
    public string Rq1 { set => Vm.Rq1 = Uri.UnescapeDataString(value ?? ""); }
    public string Rq2 { set => Vm.Rq2 = Uri.UnescapeDataString(value ?? ""); }
    public string Rq3 { set => Vm.Rq3 = Uri.UnescapeDataString(value ?? ""); }
    public string Burn1 { set => Vm.Burn1 = Uri.UnescapeDataString(value ?? ""); }
    public string Burn2 { set => Vm.Burn2 = Uri.UnescapeDataString(value ?? ""); }
    public string Burn3 { set => Vm.Burn3 = Uri.UnescapeDataString(value ?? ""); }

    // ------------- Click handlers -------------
    private void Q11_No_Clicked(object sender, EventArgs e) { Vm.Q11 = false; UpdateSegment(Q11Grid, Vm.Q11); TwoQError.IsVisible = false; }
    private void Q11_Yes_Clicked(object sender, EventArgs e) { Vm.Q11 = true; UpdateSegment(Q11Grid, Vm.Q11); TwoQError.IsVisible = false; }

    private void Q12_No_Clicked(object sender, EventArgs e) { Vm.Q12 = false; UpdateSegment(Q12Grid, Vm.Q12); TwoQError.IsVisible = false; }
    private void Q12_Yes_Clicked(object sender, EventArgs e) { Vm.Q12 = true; UpdateSegment(Q12Grid, Vm.Q12); TwoQError.IsVisible = false; }

    private void Q21_No_Clicked(object sender, EventArgs e) { Vm.Q21 = false; UpdateSegment(Q21Grid, Vm.Q21); TwoQError.IsVisible = false; }
    private void Q21_Yes_Clicked(object sender, EventArgs e) { Vm.Q21 = true; UpdateSegment(Q21Grid, Vm.Q21); TwoQError.IsVisible = false; }

    // ------------- segmented styling -------------
    private void UpdateSegment(Grid segmentGrid, bool? value)
    {
        // Grid has 3 children: Button(no), BoxView(divider), Button(yes)
        var noBtn = segmentGrid.Children.OfType<Button>().FirstOrDefault();
        var yesBtn = segmentGrid.Children.OfType<Button>().Skip(1).FirstOrDefault(); // second button

        if (noBtn is null || yesBtn is null) return;

        var blue = Color.FromArgb("#2563EB");
        var red = Color.FromArgb("#DC2626");
        var dark = Color.FromArgb("#111827");
        var border = Color.FromArgb("#E5E7EB");

        // reset
        noBtn.BackgroundColor = Colors.Transparent;
        noBtn.TextColor = dark;

        yesBtn.BackgroundColor = Colors.Transparent;
        yesBtn.TextColor = dark;

        // selected
        if (value == false)
        {
            noBtn.BackgroundColor = blue;
            noBtn.TextColor = Colors.White;

            // keep yes outlined feel
            yesBtn.BackgroundColor = Colors.Transparent;
            yesBtn.TextColor = dark;
        }
        else if (value == true)
        {
            yesBtn.BackgroundColor = red;
            yesBtn.TextColor = Colors.White;

            noBtn.BackgroundColor = Colors.Transparent;
            noBtn.TextColor = dark;
        }

        // slight hint when nothing selected
        if (value is null)
        {
            noBtn.BackgroundColor = Colors.Transparent;
            yesBtn.BackgroundColor = Colors.Transparent;
            noBtn.TextColor = dark;
            yesBtn.TextColor = dark;
        }

        // divider consistent (optional)
        var divider = segmentGrid.Children.OfType<BoxView>().FirstOrDefault();
        if (divider != null) divider.BackgroundColor = border;
    }

    //private async void Next_Clicked(object sender, EventArgs e)
    //{
    //    if (Vm.Q11 is null || Vm.Q12 is null || Vm.Q21 is null)
    //    {
    //        TwoQError.Text = "กรุณาตอบให้ครบทุกข้อก่อนกดถัดไป";
    //        TwoQError.IsVisible = true;
    //        return;
    //    }

    //    // TODO: ส่ง API หรือไป STEP 6/8
    //    // ตัวอย่างส่งต่อ:
    //    // await Shell.Current.GoToAsync(nameof(NextPage), new Dictionary<string, object>{ ... });

    //    await DisplayAlert("2Q PLUS", $"คำตอบ: Q1.1={Vm.Q11}, Q1.2={Vm.Q12}, Q2.1={Vm.Q21}", "OK");
    //}

    private async void Next_Clicked(object sender, EventArgs e)
    {
        if (Vm.Q11 is null || Vm.Q12 is null || Vm.Q21 is null)
        {
            TwoQError.Text = "กรุณาตอบให้ครบทุกข้อก่อนกดถัดไป";
            TwoQError.IsVisible = true;
            return;
        }

        TwoQError.IsVisible = false;

        // ? final save + calc score (ใช่=1, ไม่ใช่=0) เฉพาะ 2Q: Q11,Q12
        _store.Q11 = Vm.Q11;
        _store.Q12 = Vm.Q12;
        _store.Q21 = Vm.Q21;
        _store.TwoQScore = (Vm.Q11.Value ? 1 : 0) + (Vm.Q12.Value ? 1 : 0);

        // ? ส่งต่อข้อมูล + คะแนน happiness ไปหน้า RQ
        var route =
            $"{nameof(NineQPage)}" +
            $"?id={Uri.EscapeDataString(Vm.UserId ?? "")}" +
            $"&assessor={Uri.EscapeDataString(Vm.Assessor ?? "")}" +
            $"&gender={Uri.EscapeDataString(Vm.Gender ?? "")}" +
            $"&age={Uri.EscapeDataString(Vm.Age ?? "")}" +
            $"&address={Uri.EscapeDataString(Vm.Address ?? "")}";

        await Shell.Current.GoToAsync(route);

    }


    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}

/* -------------------- VM -------------------- */

public class TwoQPlusVm : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private string _userId = "";
    public string UserId { get => _userId; set { _userId = value; OnPropertyChanged(); } }

    private string _assessor = "";
    public string Assessor { get => _assessor; set { _assessor = value; OnPropertyChanged(); } }

    private string _gender = "";
    public string Gender { get => _gender; set { _gender = value; OnPropertyChanged(); } }

    private string _age = "";
    public string Age { get => _age; set { _age = value; OnPropertyChanged(); } }

    private string _address = "";
    public string Address { get => _address; set { _address = value; OnPropertyChanged(); } }

    // ส่งต่อค่าจากขั้นก่อนหน้า (optional)
    public string HappinessScore { get; set; } = "";
    public string Rq1 { get; set; } = "";
    public string Rq2 { get; set; } = "";
    public string Rq3 { get; set; } = "";
    public string Burn1 { get; set; } = "";
    public string Burn2 { get; set; } = "";
    public string Burn3 { get; set; } = "";

    private bool? _q11;
    public bool? Q11 { get => _q11; set { _q11 = value; OnPropertyChanged(); } }

    private bool? _q12;
    public bool? Q12 { get => _q12; set { _q12 = value; OnPropertyChanged(); } }

    private bool? _q21;
    public bool? Q21 { get => _q21; set { _q21 = value; OnPropertyChanged(); } }
}
