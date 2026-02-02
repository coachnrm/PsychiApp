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
[QueryProperty(nameof(Rq1), "rq1")]
[QueryProperty(nameof(Rq2), "rq2")]
[QueryProperty(nameof(Rq3), "rq3")]
public partial class BurnoutCheckPage : ContentPage
{
    public BurnoutVm Vm { get; } = new();
    private readonly MentalHealthSurveyStore _store;

    public BurnoutCheckPage(MentalHealthSurveyStore store)
    {
        InitializeComponent();
        BindingContext = Vm;
        _store = store;

        // ตั้งค่าเริ่มต้นให้ปุ่มเป็นแบบ "ยังไม่เลือก"
        ResetRow(B1Grid);
        ResetRow(B2Grid);
        ResetRow(B3Grid);

        // ? ถ้าย้อนกลับมาหน้านี้ ให้โหลดค่าที่เคยตอบไว้
        if (_store.B1 is not null) { Vm.B1 = _store.B1; HighlightByScore(B1Grid, _store.B1.Value); }
        if (_store.B2 is not null) { Vm.B2 = _store.B2; HighlightByScore(B2Grid, _store.B2.Value); }
        if (_store.B3 is not null) { Vm.B3 = _store.B3; HighlightByScore(B3Grid, _store.B3.Value); }
    }

    // ? ใช้ตอน restore highlight จาก store
    private void HighlightByScore(Grid rowGrid, int score)
    {
        foreach (var child in rowGrid.Children)
        {
            if (child is Button b && int.TryParse(b.CommandParameter?.ToString(), out var s) && s == score)
            {
                HighlightSelected(rowGrid, b);
                break;
            }
        }
    }

    public string UserId { set => Vm.UserId = Uri.UnescapeDataString(value ?? ""); }
    public string Assessor { set => Vm.Assessor = Uri.UnescapeDataString(value ?? ""); }
    public string Gender { set => Vm.Gender = Uri.UnescapeDataString(value ?? ""); }
    public string Age { set => Vm.Age = Uri.UnescapeDataString(value ?? ""); }
    public string Address { set => Vm.Address = Uri.UnescapeDataString(value ?? ""); }

    // รับค่าจาก step ก่อนหน้าไว้ส่งต่อได้
    public string HappinessScore { set => Vm.HappinessScore = Uri.UnescapeDataString(value ?? ""); }
    public string Rq1 { set => Vm.Rq1 = Uri.UnescapeDataString(value ?? ""); }
    public string Rq2 { set => Vm.Rq2 = Uri.UnescapeDataString(value ?? ""); }
    public string Rq3 { set => Vm.Rq3 = Uri.UnescapeDataString(value ?? ""); }

    private void B1_Clicked(object sender, EventArgs e) => Pick(sender, 1, B1Grid);
    private void B2_Clicked(object sender, EventArgs e) => Pick(sender, 2, B2Grid);
    private void B3_Clicked(object sender, EventArgs e) => Pick(sender, 3, B3Grid);

    private void Pick(object sender, int qNo, Grid rowGrid)
    {
        if (sender is not Button btn) return;
        if (!int.TryParse(btn.CommandParameter?.ToString(), out var choice)) return;

        // 1=แทบไม่มี, 2=เป็นบางครั้ง, 3=บ่อยครั้ง, 4=เป็นประจำ
        if (qNo == 1) Vm.B1 = choice;
        if (qNo == 2) Vm.B2 = choice;
        if (qNo == 3) Vm.B3 = choice;

        HighlightSelected(rowGrid, btn);
        BurnoutError.IsVisible = false;
    }

    private void ResetRow(Grid rowGrid)
    {
        foreach (var child in rowGrid.Children)
        {
            if (child is Button b)
            {
                // ไม่เลือก: พื้นขาว, ตัวอักษรสีเข้ม, opacity ปกติ
                b.BackgroundColor = Colors.White;
                b.TextColor = Color.FromArgb("#111827");
                b.Opacity = 1.0;
                b.Scale = 1.0;
            }
        }
    }

    private void HighlightSelected(Grid rowGrid, Button selected)
    {
        // ทำทุกปุ่มใน row เป็นไม่เลือกก่อน
        ResetRow(rowGrid);

        // ปุ่มที่เลือก: เติมสีตาม BorderColor แล้วตัวอักษรเป็นขาว
        var fill = selected.BorderColor; // ใช้ BorderColor เป็นสีหลัก
        selected.BackgroundColor = fill;
        selected.TextColor = Colors.White;
        selected.Scale = 1.02;
    }

    private async void Next_Clicked(object sender, EventArgs e)
    {
        if (Vm.B1 is null || Vm.B2 is null || Vm.B3 is null)
        {
            BurnoutError.Text = "กรุณาเลือกคำตอบให้ครบทั้ง 3 ข้อ";
            BurnoutError.IsVisible = true;
            return;
        }

        // ? final save ลง store (ชัวร์สุด)
        _store.B1 = Vm.B1;
        _store.B2 = Vm.B2;
        _store.B3 = Vm.B3;
        _store.BurnoutScore = Vm.B1.Value + Vm.B2.Value + Vm.B3.Value;

        // ? ส่งต่อข้อมูล + คะแนน happiness ไปหน้า RQ
        var route =
            $"{nameof(StressCheckPage)}" +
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

public class BurnoutVm : INotifyPropertyChanged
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

    // เก็บคะแนนจาก step ก่อนหน้า เผื่อส่งต่อ
    public string HappinessScore { get; set; } = "";
    public string Rq1 { get; set; } = "";
    public string Rq2 { get; set; } = "";
    public string Rq3 { get; set; } = "";

    private int? _b1;
    public int? B1 { get => _b1; set { _b1 = value; OnPropertyChanged(); OnPropertyChanged(nameof(B1Text)); } }

    private int? _b2;
    public int? B2 { get => _b2; set { _b2 = value; OnPropertyChanged(); OnPropertyChanged(nameof(B2Text)); } }

    private int? _b3;
    public int? B3 { get => _b3; set { _b3 = value; OnPropertyChanged(); OnPropertyChanged(nameof(B3Text)); } }

    public string B1Text => ChoiceText(B1);
    public string B2Text => ChoiceText(B2);
    public string B3Text => ChoiceText(B3);

    private static string ChoiceText(int? v) => v switch
    {
        1 => "แทบไม่มี",
        2 => "เป็นบางครั้ง",
        3 => "บ่อยครั้ง",
        4 => "เป็นประจำ",
        _ => "-"
    };
}
