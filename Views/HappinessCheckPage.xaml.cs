using PsychiApp.Stores;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PsychiApp.Views;

[QueryProperty(nameof(UserId), "id")]
[QueryProperty(nameof(Assessor), "assessor")]
[QueryProperty(nameof(Gender), "gender")]
[QueryProperty(nameof(Age), "age")]
[QueryProperty(nameof(Address), "address")]
public partial class HappinessCheckPage : ContentPage
{
    public HappinessCheckVm Vm { get; } = new();
    private readonly MentalHealthSurveyStore _store;

    public HappinessCheckPage(MentalHealthSurveyStore store)
    {
        InitializeComponent();
        BindingContext = Vm;
        _store = store;

        // ถ้าย้อนกลับมาหน้านี้ ให้แสดงค่าที่เคยเลือกไว้
        if (_store.HappinessScore is not null)
        {
            Vm.SelectedScore = _store.HappinessScore;
            HighlightSelectedScore(_store.HappinessScore.Value);
        }
    }

    // QueryProperties -> bind เข้า VM
    public string UserId
    {
        set => Vm.UserId = Uri.UnescapeDataString(value ?? "");
    }

    public string Assessor
    {
        set => Vm.Assessor = Uri.UnescapeDataString(value ?? "");
    }

    public string Gender
    {
        set => Vm.Gender = Uri.UnescapeDataString(value ?? "");
    }

    public string Age
    {
        set => Vm.Age = Uri.UnescapeDataString(value ?? "");
    }

    public string Address
    {
        set => Vm.Address = Uri.UnescapeDataString(value ?? "");
    }

    private void Score_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn && int.TryParse(btn.CommandParameter?.ToString(), out var score))
        {
            Vm.SelectedScore = score;

            // ? เก็บคะแนนลง Store ทันที
            _store.HappinessScore = score;

            // ? highlight ปุ่มที่เลือก (เพิ่มขอบ/เงาแบบง่าย)
            HighlightSelectedScore(score);
        }
    }

    private void HighlightSelectedScore(int score)
    {
        // ไล่หา button ทั้งหมดในหน้า แล้วปรับ opacity / scale ให้ดูเหมือนเลือก
        foreach (var v in FindButtons(this))
        {
            if (int.TryParse(v.CommandParameter?.ToString(), out var s) && s >= 1 && s <= 10)
            {
                v.Opacity = (s == score) ? 1.0 : 0.45;
                v.Scale = (s == score) ? 1.08 : 1.0;
            }
        }
    }

    private static IEnumerable<Button> FindButtons(Element root)
    {
        if (root is Button b) yield return b;

        if (root is IElementController c)
        {
            foreach (var child in c.LogicalChildren)
            {
                foreach (var x in FindButtons(child))
                    yield return x;
            }
        }
    }

    private async void Next_Clicked(object sender, EventArgs e)
    {
        if (Vm.SelectedScore is null)
        {
            await DisplayAlert("แจ้งเตือน", "กรุณาเลือกคะแนน 1-10 ก่อน", "OK");
            return;
        }

        // ? ส่งต่อข้อมูล + คะแนน happiness ไปหน้า RQ
        var route =
            $"{nameof(ResilienceCheckPage)}" +
            $"?id={Uri.EscapeDataString(Vm.UserId ?? "")}" +
            $"&assessor={Uri.EscapeDataString(Vm.Assessor ?? "")}" +
            $"&gender={Uri.EscapeDataString(Vm.Gender ?? "")}" +
            $"&age={Uri.EscapeDataString(Vm.Age ?? "")}" +
            $"&address={Uri.EscapeDataString(Vm.Address ?? "")}" +
            $"&happiness={Vm.SelectedScore.Value}";

        await Shell.Current.GoToAsync(route);
    }


    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}

public class HappinessCheckVm : INotifyPropertyChanged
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

    private int? _selectedScore;
    public int? SelectedScore
    {
        get => _selectedScore;
        set
        {
            _selectedScore = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedScoreText));
        }
    }

    public string SelectedScoreText => SelectedScore is null ? "-" : SelectedScore.Value.ToString();
}



