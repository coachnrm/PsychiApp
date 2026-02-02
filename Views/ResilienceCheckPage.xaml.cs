using PsychiApp.Stores;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PsychiApp.Views;

[QueryProperty(nameof(UserId), "id")]
[QueryProperty(nameof(Assessor), "assessor")]
[QueryProperty(nameof(Gender), "gender")]
[QueryProperty(nameof(Age), "age")]
[QueryProperty(nameof(Address), "address")]
[QueryProperty(nameof(HappinessScore), "happiness")]
public partial class ResilienceCheckPage : ContentPage
{
    public ResilienceVm Vm { get; } = new();
    private readonly MentalHealthSurveyStore _store;

    public ResilienceCheckPage(MentalHealthSurveyStore store)
    {
        InitializeComponent();
        BindingContext = Vm;
        _store = store;

        // ? ตั้งค่าสีปุ่มวงกลม 1-10 ให้เป็นน้ำเงินอ่อน -> น้ำเงินเข้ม
        ApplyBlueScale(Q1Grid);
        ApplyBlueScale(Q2Grid);
        ApplyBlueScale(Q3Grid);

        // ? ถ้าย้อนกลับมาหน้านี้ ให้โหลดค่าที่เคยตอบไว้
        if (_store.Rq1 is not null) { Vm.Q1 = _store.Rq1; HighlightRow(Q1Grid, _store.Rq1.Value); }
        if (_store.Rq2 is not null) { Vm.Q2 = _store.Rq2; HighlightRow(Q2Grid, _store.Rq2.Value); }
        if (_store.Rq3 is not null) { Vm.Q3 = _store.Rq3; HighlightRow(Q3Grid, _store.Rq3.Value); }
    }

    public string UserId { set => Vm.UserId = Uri.UnescapeDataString(value ?? ""); }
    public string Assessor { set => Vm.Assessor = Uri.UnescapeDataString(value ?? ""); }
    public string Gender { set => Vm.Gender = Uri.UnescapeDataString(value ?? ""); }
    public string Age { set => Vm.Age = Uri.UnescapeDataString(value ?? ""); }
    public string Address { set => Vm.Address = Uri.UnescapeDataString(value ?? ""); }
    public string HappinessScore { set => Vm.HappinessScore = value; }

    private void Q1_Clicked(object sender, EventArgs e) => PickScore(sender, 1, Q1Grid);
    private void Q2_Clicked(object sender, EventArgs e) => PickScore(sender, 2, Q2Grid);
    private void Q3_Clicked(object sender, EventArgs e) => PickScore(sender, 3, Q3Grid);

    //private void PickScore(object sender, int qNo, Grid grid)
    //{
    //    if (sender is not Button btn) return;
    //    if (!int.TryParse(btn.CommandParameter?.ToString(), out var score)) return;

    //    if (qNo == 1) Vm.Q1 = score;
    //    if (qNo == 2) Vm.Q2 = score;
    //    if (qNo == 3) Vm.Q3 = score;

    //    HighlightRow(grid, score);
    //    RqError.IsVisible = false;
    //}

    private void PickScore(object sender, int qNo, Grid grid)
    {
        if (sender is not Button btn) return;
        if (!int.TryParse(btn.CommandParameter?.ToString(), out var score)) return;

        if (qNo == 1)
        {
            Vm.Q1 = score;
            _store.Rq1 = score;
        }
        if (qNo == 2)
        {
            Vm.Q2 = score;
            _store.Rq2 = score;
        }
        if (qNo == 3)
        {
            Vm.Q3 = score;
            _store.Rq3 = score;
        }

        // ? update total ใน store แบบ realtime ได้เลย (optional)
        if (_store.Rq1 is not null && _store.Rq2 is not null && _store.Rq3 is not null)
            _store.ResilienceScore = _store.Rq1.Value + _store.Rq2.Value + _store.Rq3.Value;

        HighlightRow(grid, score);
        RqError.IsVisible = false;
    }

    private async void Next_Clicked(object sender, EventArgs e)
    {
        if (Vm.Q1 is null || Vm.Q2 is null || Vm.Q3 is null)
        {
            RqError.Text = "กรุณาเลือกคะแนนให้ครบทั้ง 3 ข้อ";
            RqError.IsVisible = true;
            return;
        }

        // ? final save ลง store (ชัวร์สุด)
        _store.Rq1 = Vm.Q1;
        _store.Rq2 = Vm.Q2;
        _store.Rq3 = Vm.Q3;
        _store.ResilienceScore = Vm.Q1.Value + Vm.Q2.Value + Vm.Q3.Value;

        // ? ส่งต่อข้อมูล + คะแนน happiness ไปหน้า RQ
        var route =
            $"{nameof(BurnoutCheckPage)}" +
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

    /* ---------- UI helpers ---------- */

    private void ApplyBlueScale(Grid grid)
    {
        // อ่อน -> เข้ม (10 ระดับ)
        string[] blues =
        {
            "#BFDBFE", "#A5B4FC", "#93C5FD", "#7DD3FC", "#60A5FA",
            "#3B82F6", "#2563EB", "#1D4ED8", "#1E40AF", "#1E3A8A"
        };

        foreach (var child in grid.Children)
        {
            if (child is Button b && int.TryParse(b.CommandParameter?.ToString(), out var score))
            {
                var idx = Math.Clamp(score - 1, 0, 9); // ? ใช้ score 1-10
                b.BackgroundColor = Color.FromArgb(blues[idx]);
                b.Opacity = 0.55; // default ยังไม่เลือก
                b.Scale = 1.0;
            }
        }
    }

    private void HighlightRow(Grid grid, int selectedScore)
    {
        foreach (var child in grid.Children)
        {
            if (child is Button b && int.TryParse(b.CommandParameter?.ToString(), out var s))
            {
                b.Opacity = (s == selectedScore) ? 1.0 : 0.45;
                b.Scale = (s == selectedScore) ? 1.08 : 1.0;
            }
        }
    }
}

/* -------------------- VM -------------------- */

public class ResilienceVm : INotifyPropertyChanged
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

    // ส่งมาจากหน้า Happiness
    public string HappinessScore { get; set; } = "";

    private int? _q1;
    public int? Q1
    {
        get => _q1;
        set
        {
            _q1 = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Q1Text));
        }
    }

    private int? _q2;
    public int? Q2
    {
        get => _q2;
        set
        {
            _q2 = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Q2Text));
        }
    }

    private int? _q3;
    public int? Q3
    {
        get => _q3;
        set
        {
            _q3 = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Q3Text));
        }
    }

    public string Q1Text => Q1 is null ? "-" : Q1.Value.ToString();
    public string Q2Text => Q2 is null ? "-" : Q2.Value.ToString();
    public string Q3Text => Q3 is null ? "-" : Q3.Value.ToString();
}

