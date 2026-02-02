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
public partial class StressCheckPage : ContentPage
{
    public StressVm Vm { get; } = new();
    private readonly MentalHealthSurveyStore _store;

    public StressCheckPage(MentalHealthSurveyStore store)
    {
        InitializeComponent();
        BindingContext = Vm;
        _store = store;

        // ? ถ้าย้อนกลับมาหน้านี้ ให้โหลดค่าที่เคยตอบไว้
        if (_store.St1 is not null) Vm.Q1 = _store.St1;
        if (_store.St2 is not null) Vm.Q2 = _store.St2;
        if (_store.St3 is not null) Vm.Q3 = _store.St3;
        if (_store.St4 is not null) Vm.Q4 = _store.St4;
        if (_store.St5 is not null) Vm.Q5 = _store.St5;

        // init (ยังไม่เลือก)
        UpdateRow(Q1Grid, Vm.Q1);
        UpdateRow(Q2Grid, Vm.Q2);
        UpdateRow(Q3Grid, Vm.Q3);
        UpdateRow(Q4Grid, Vm.Q4);
        UpdateRow(Q5Grid, Vm.Q5);
    }

    //public string UserId { set => Vm.UserId = Uri.UnescapeDataString(value ?? ""); }
    //public string Assessor { set => Vm.Assessor = Uri.UnescapeDataString(value ?? ""); }
    //public string Gender { set => Vm.Gender = Uri.UnescapeDataString(value ?? ""); }
    //public string Age { set => Vm.Age = Uri.UnescapeDataString(value ?? ""); }
    //public string Address { set => Vm.Address = Uri.UnescapeDataString(value ?? ""); }

    // ? user info sync VM + Store
    public string UserId
    {
        set { var v = Uri.UnescapeDataString(value ?? ""); Vm.UserId = v; _store.UserId = v; }
    }
    public string Assessor
    {
        set { var v = Uri.UnescapeDataString(value ?? ""); Vm.Assessor = v; _store.Assessor = v; }
    }
    public string Gender
    {
        set { var v = Uri.UnescapeDataString(value ?? ""); Vm.Gender = v; _store.Gender = v; }
    }
    public string Age
    {
        set { var v = Uri.UnescapeDataString(value ?? ""); Vm.Age = v; _store.Age = v; }
    }
    public string Address
    {
        set { var v = Uri.UnescapeDataString(value ?? ""); Vm.Address = v; _store.Address = v; }
    }

    public string HappinessScore { set => Vm.HappinessScore = Uri.UnescapeDataString(value ?? ""); }
    public string Rq1 { set => Vm.Rq1 = Uri.UnescapeDataString(value ?? ""); }
    public string Rq2 { set => Vm.Rq2 = Uri.UnescapeDataString(value ?? ""); }
    public string Rq3 { set => Vm.Rq3 = Uri.UnescapeDataString(value ?? ""); }
    public string Burn1 { set => Vm.Burn1 = Uri.UnescapeDataString(value ?? ""); }
    public string Burn2 { set => Vm.Burn2 = Uri.UnescapeDataString(value ?? ""); }
    public string Burn3 { set => Vm.Burn3 = Uri.UnescapeDataString(value ?? ""); }

    private void Q1_Clicked(object sender, EventArgs e) => Pick(sender, 1, Q1Grid);
    private void Q2_Clicked(object sender, EventArgs e) => Pick(sender, 2, Q2Grid);
    private void Q3_Clicked(object sender, EventArgs e) => Pick(sender, 3, Q3Grid);
    private void Q4_Clicked(object sender, EventArgs e) => Pick(sender, 4, Q4Grid);
    private void Q5_Clicked(object sender, EventArgs e) => Pick(sender, 5, Q5Grid);

    private void Pick(object sender, int qNo, Grid grid)
    {
        if (sender is not Button btn) return;
        if (!int.TryParse(btn.CommandParameter?.ToString(), out var val)) return;

        switch (qNo)
        {
            case 1: Vm.Q1 = val; break;
            case 2: Vm.Q2 = val; break;
            case 3: Vm.Q3 = val; break;
            case 4: Vm.Q4 = val; break;
            case 5: Vm.Q5 = val; break;
        }

        UpdateRow(grid, val);
        StError.IsVisible = false;
    }

    private void UpdateRow(Grid grid, int? selected)
    {
        // Buttons are at columns 0,1,2,3 but we also have BoxView dividers.
        // We'll loop only buttons, by CommandParameter 0..3.
        var green = Color.FromArgb("#16A34A");
        var blue = Color.FromArgb("#2563EB");
        var yellow = Color.FromArgb("#F59E0B");
        var red = Color.FromArgb("#DC2626");
        var dark = Color.FromArgb("#111827");

        Color PickColor(int v) => v switch
        {
            0 => green,
            1 => blue,
            2 => yellow,
            3 => red,
            _ => blue
        };

        foreach (var child in grid.Children)
        {
            if (child is not Button b) continue;
            if (!int.TryParse(b.CommandParameter?.ToString(), out var v)) continue;

            if (selected is null)
            {
                b.BackgroundColor = Colors.Transparent;
                b.TextColor = dark;
                b.Opacity = 1.0;
                continue;
            }

            var isSel = (v == selected.Value);
            b.BackgroundColor = isSel ? PickColor(v) : Colors.Transparent;
            b.TextColor = isSel ? Colors.White : dark;
            b.Opacity = isSel ? 1.0 : 1.0;
        }
    }

    private async void Next_Clicked(object sender, EventArgs e)
    {
        if (Vm.Q1 is null || Vm.Q2 is null || Vm.Q3 is null || Vm.Q4 is null || Vm.Q5 is null)
        {
            StError.Text = "กรุณาตอบให้ครบทั้ง 5 ข้อก่อนกดถัดไป";
            StError.IsVisible = true;
            return;
        }

        // ? final save ลง store (ชัวร์สุด)
        _store.St1 = Vm.Q1;
        _store.St2 = Vm.Q2;
        _store.St3 = Vm.Q3;
        _store.St4 = Vm.Q4;
        _store.St5 = Vm.Q5;
        _store.StressScore = Vm.Q1.Value + Vm.Q2.Value + Vm.Q3.Value + Vm.Q4.Value + Vm.Q5.Value;

        // ? TODO: ไป STEP 5/8 (2Q PLUS) หรือส่ง API
        // ตัวอย่าง: ไปหน้า TwoQPlusPage (ถ้าคุณทำ route แล้ว)
        await Shell.Current.GoToAsync(nameof(TwoQPlusPage), new Dictionary<string, object>
        {
            ["id"] = Vm.UserId,
            ["assessor"] = Vm.Assessor,
            ["gender"] = Vm.Gender,
            ["age"] = Vm.Age,
            ["address"] = Vm.Address,

            // ส่งคะแนน ST-5 ต่อ
            ["st1"] = Vm.Q1!.Value.ToString(),
            ["st2"] = Vm.Q2!.Value.ToString(),
            ["st3"] = Vm.Q3!.Value.ToString(),
            ["st4"] = Vm.Q4!.Value.ToString(),
            ["st5"] = Vm.Q5!.Value.ToString(),

            // ส่งของเดิมต่อ (ถ้ามี)
            ["happiness"] = Vm.HappinessScore ?? "",
            ["rq1"] = Vm.Rq1 ?? "",
            ["rq2"] = Vm.Rq2 ?? "",
            ["rq3"] = Vm.Rq3 ?? "",
            ["b1"] = Vm.Burn1 ?? "",
            ["b2"] = Vm.Burn2 ?? "",
            ["b3"] = Vm.Burn3 ?? "",
        });
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}

/* -------------------- VM -------------------- */

public class StressVm : INotifyPropertyChanged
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

    // optional carry
    public string HappinessScore { get; set; } = "";
    public string Rq1 { get; set; } = "";
    public string Rq2 { get; set; } = "";
    public string Rq3 { get; set; } = "";
    public string Burn1 { get; set; } = "";
    public string Burn2 { get; set; } = "";
    public string Burn3 { get; set; } = "";

    public int? Q1 { get; set; }
    public int? Q2 { get; set; }
    public int? Q3 { get; set; }
    public int? Q4 { get; set; }
    public int? Q5 { get; set; }
}
