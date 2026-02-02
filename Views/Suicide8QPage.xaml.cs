using PsychiApp.Stores;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PsychiApp.Views;

[QueryProperty(nameof(UserId), "id")]
[QueryProperty(nameof(Assessor), "assessor")]
[QueryProperty(nameof(Gender), "gender")]
[QueryProperty(nameof(Age), "age")]
[QueryProperty(nameof(Address), "address")]

// ถ้าจะส่งต่อคะแนน/คำตอบจากหน้า 9Q ก็เพิ่มได้ เช่น:
// [QueryProperty(nameof(NineQScore), "nineq")]

public partial class Suicide8QPage : ContentPage
{
    public Suicide8QVm Vm { get; } = new();
    private readonly MentalHealthSurveyStore _store;

    public Suicide8QPage(MentalHealthSurveyStore store)
    {
        InitializeComponent();
        BindingContext = Vm;

        _store = store ?? throw new ArgumentNullException(nameof(store));

        // ? restore ถ้าเคยตอบแล้ว (0/1 -> bool?)
        Vm.Q1 = ToBool(_store.E8Q1);
        Vm.Q2 = ToBool(_store.E8Q2);
        Vm.Q3 = ToBool(_store.E8Q3);
        Vm.Q4 = ToBool(_store.E8Q4);
        Vm.Q5 = ToBool(_store.E8Q5);
        Vm.Q6 = ToBool(_store.E8Q6);
        Vm.Q7 = ToBool(_store.E8Q7);
        Vm.Q8 = ToBool(_store.E8Q8);

        // ? restore highlight
        if (Vm.Q1 is not null) UpdateRowHighlight(1);
        if (Vm.Q2 is not null) UpdateRowHighlight(2);
        if (Vm.Q3 is not null) UpdateRowHighlight(3);
        if (Vm.Q4 is not null) UpdateRowHighlight(4);
        if (Vm.Q5 is not null) UpdateRowHighlight(5);
        if (Vm.Q6 is not null) UpdateRowHighlight(6);
        if (Vm.Q7 is not null) UpdateRowHighlight(7);
        if (Vm.Q8 is not null) UpdateRowHighlight(8);
    }

    private static bool? ToBool(int? v) => v switch
    {
        0 => false,
        1 => true,
        _ => null
    };

    private static int To01(bool yes) => yes ? 1 : 0;

    public string UserId { set => Vm.UserId = Uri.UnescapeDataString(value ?? ""); }
    public string Assessor { set => Vm.Assessor = Uri.UnescapeDataString(value ?? ""); }
    public string Gender { set => Vm.Gender = Uri.UnescapeDataString(value ?? ""); }
    public string Age { set => Vm.Age = Uri.UnescapeDataString(value ?? ""); }
    public string Address { set => Vm.Address = Uri.UnescapeDataString(value ?? ""); }

    // ---------- Click handlers (No/Yes) ----------
    private void Q1_No_Clicked(object s, EventArgs e) => Pick(1, false);
    private void Q1_Yes_Clicked(object s, EventArgs e) => Pick(1, true);

    private void Q2_No_Clicked(object s, EventArgs e) => Pick(2, false);
    private void Q2_Yes_Clicked(object s, EventArgs e) => Pick(2, true);

    private void Q3_No_Clicked(object s, EventArgs e) => Pick(3, false);
    private void Q3_Yes_Clicked(object s, EventArgs e) => Pick(3, true);

    private void Q4_No_Clicked(object s, EventArgs e) => Pick(4, false);
    private void Q4_Yes_Clicked(object s, EventArgs e) => Pick(4, true);

    private void Q5_No_Clicked(object s, EventArgs e) => Pick(5, false);
    private void Q5_Yes_Clicked(object s, EventArgs e) => Pick(5, true);

    private void Q6_No_Clicked(object s, EventArgs e) => Pick(6, false);
    private void Q6_Yes_Clicked(object s, EventArgs e) => Pick(6, true);

    private void Q7_No_Clicked(object s, EventArgs e) => Pick(7, false);
    private void Q7_Yes_Clicked(object s, EventArgs e) => Pick(7, true);

    private void Q8_No_Clicked(object s, EventArgs e) => Pick(8, false);
    private void Q8_Yes_Clicked(object s, EventArgs e) => Pick(8, true);

    private void Pick(int qNo, bool yes)
    {
        Vm.SetAnswer(qNo, yes);
        EightQError.IsVisible = false;

        // ? save -> 0/1
        SaveEightQToStore(qNo, yes);

        // highlight UI (เติมสีพื้นให้ปุ่มที่เลือก)
        UpdateRowHighlight(qNo);
    }

    private void SaveEightQToStore(int qNo, bool yes)
    {
        var v = To01(yes); // ไม่ใช่=0, ใช่=1

        switch (qNo)
        {
            case 1: _store.E8Q1 = v; break;
            case 2: _store.E8Q2 = v; break;
            case 3: _store.E8Q3 = v; break;
            case 4: _store.E8Q4 = v; break;
            case 5: _store.E8Q5 = v; break;
            case 6: _store.E8Q6 = v; break;
            case 7: _store.E8Q7 = v; break;
            case 8: _store.E8Q8 = v; break;
        }

        // ? คะแนนรวม 0..8
        _store.EightQScore = CalcEightQScoreFromStore();
    }

    private int CalcEightQScoreFromStore()
    {
        return (_store.E8Q1 ?? 0) + (_store.E8Q2 ?? 0) + (_store.E8Q3 ?? 0) + (_store.E8Q4 ?? 0) +
               (_store.E8Q5 ?? 0) + (_store.E8Q6 ?? 0) + (_store.E8Q7 ?? 0) + (_store.E8Q8 ?? 0);
    }

    private void UpdateRowHighlight(int qNo)
    {
        // mapping ปุ่มตามข้อ
        (Button NoBtn, Button YesBtn) row = qNo switch
        {
            1 => (Q1No, Q1Yes),
            2 => (Q2No, Q2Yes),
            3 => (Q3No, Q3Yes),
            4 => (Q4No, Q4Yes),
            5 => (Q5No, Q5Yes),
            6 => (Q6No, Q6Yes),
            7 => (Q7No, Q7Yes),
            8 => (Q8No, Q8Yes),
            _ => throw new ArgumentOutOfRangeException(nameof(qNo))
        };

        bool? ans = Vm.GetAnswer(qNo);

        // รีเซ็ตให้เป็น outline
        ResetChoice(row.NoBtn, isBlue: true);
        ResetChoice(row.YesBtn, isBlue: false);

        if (ans == false) SelectChoice(row.NoBtn, isBlue: true);
        if (ans == true) SelectChoice(row.YesBtn, isBlue: false);
    }

    private void ResetChoice(Button btn, bool isBlue)
    {
        btn.BackgroundColor = Colors.White;
        btn.Opacity = 1;

        if (isBlue)
        {
            btn.TextColor = Color.FromArgb("#2563EB");
            btn.BorderColor = Color.FromArgb("#2563EB");
        }
        else
        {
            btn.TextColor = Color.FromArgb("#EF4444");
            btn.BorderColor = Color.FromArgb("#EF4444");
        }
    }

    private void SelectChoice(Button btn, bool isBlue)
    {
        btn.TextColor = Colors.White;
        btn.BorderColor = btn.BackgroundColor;

        btn.BackgroundColor = isBlue
            ? Color.FromArgb("#2563EB")
            : Color.FromArgb("#EF4444");
    }

    // ---------- Next / Back ----------
    private async void Next_Clicked(object sender, EventArgs e)
    {
        if (!Vm.IsComplete)
        {
            EightQError.Text = "กรุณาตอบให้ครบทุกข้อก่อนกดถัดไป";
            EightQError.IsVisible = true;
            return;
        }

        // ? sync store กันพลาด (0/1)
        _store.E8Q1 = To01(Vm.Q1!.Value);
        _store.E8Q2 = To01(Vm.Q2!.Value);
        _store.E8Q3 = To01(Vm.Q3!.Value);
        _store.E8Q4 = To01(Vm.Q4!.Value);
        _store.E8Q5 = To01(Vm.Q5!.Value);
        _store.E8Q6 = To01(Vm.Q6!.Value);
        _store.E8Q7 = To01(Vm.Q7!.Value);
        _store.E8Q8 = To01(Vm.Q8!.Value);
        _store.EightQScore = CalcEightQScoreFromStore();

        // TODO: ส่ง API หรือไป STEP 8/8
        // ตัวอย่างส่งต่อไปหน้าถัดไป:
        // await Shell.Current.GoToAsync(nameof(FinalPage), new Dictionary<string, object>
        // {
        //   ["id"] = Uri.EscapeDataString(Vm.UserId),
        //   ...
        //   ["q1"] = Vm.Q1!.Value ? "Y" : "N",
        // });

        //await DisplayAlert("8Q", Vm.SummaryText, "OK");

        // ? แบบ A (แนะนำ): ไปหน้า Result โดยไม่ต้องส่ง query
        //await Shell.Current.GoToAsync(nameof(MentalHealthResultPage));

        await Shell.Current.GoToAsync(nameof(MentalHealthResultPage), new Dictionary<string, object>
        {
            ["id"] = Uri.EscapeDataString(Vm.UserId),
            ["assessor"] = Uri.EscapeDataString(Vm.Assessor),
            ["gender"] = Uri.EscapeDataString(Vm.Gender),
            ["age"] = Uri.EscapeDataString(Vm.Age),
            ["address"] = Uri.EscapeDataString(Vm.Address),
        });

    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}

public class Suicide8QVm : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string UserId { get => _userId; set { _userId = value; OnPropertyChanged(); } }
    public string Assessor { get => _assessor; set { _assessor = value; OnPropertyChanged(); } }
    public string Gender { get => _gender; set { _gender = value; OnPropertyChanged(); } }
    public string Age { get => _age; set { _age = value; OnPropertyChanged(); } }
    public string Address { get => _address; set { _address = value; OnPropertyChanged(); } }

    private string _userId = "";
    private string _assessor = "";
    private string _gender = "";
    private string _age = "";
    private string _address = "";

    // คำตอบ 8 ข้อ (true=ใช่, false=ไม่ใช่)
    public bool? Q1 { get => _q1; set { _q1 = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsComplete)); } }
    public bool? Q2 { get => _q2; set { _q2 = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsComplete)); } }
    public bool? Q3 { get => _q3; set { _q3 = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsComplete)); } }
    public bool? Q4 { get => _q4; set { _q4 = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsComplete)); } }
    public bool? Q5 { get => _q5; set { _q5 = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsComplete)); } }
    public bool? Q6 { get => _q6; set { _q6 = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsComplete)); } }
    public bool? Q7 { get => _q7; set { _q7 = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsComplete)); } }
    public bool? Q8 { get => _q8; set { _q8 = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsComplete)); } }

    private bool? _q1, _q2, _q3, _q4, _q5, _q6, _q7, _q8;

    public bool IsComplete =>
        Q1.HasValue && Q2.HasValue && Q3.HasValue && Q4.HasValue &&
        Q5.HasValue && Q6.HasValue && Q7.HasValue && Q8.HasValue;

    public void SetAnswer(int qNo, bool yes)
    {
        switch (qNo)
        {
            case 1: Q1 = yes; break;
            case 2: Q2 = yes; break;
            case 3: Q3 = yes; break;
            case 4: Q4 = yes; break;
            case 5: Q5 = yes; break;
            case 6: Q6 = yes; break;
            case 7: Q7 = yes; break;
            case 8: Q8 = yes; break;
        }
    }

    public bool? GetAnswer(int qNo) => qNo switch
    {
        1 => Q1,
        2 => Q2,
        3 => Q3,
        4 => Q4,
        5 => Q5,
        6 => Q6,
        7 => Q7,
        8 => Q8,
        _ => null
    };

    public string SummaryText =>
        $"Q1={(Q1 == true ? "ใช่" : "ไม่ใช่")}, Q2={(Q2 == true ? "ใช่" : "ไม่ใช่")}, Q3={(Q3 == true ? "ใช่" : "ไม่ใช่")}, Q4={(Q4 == true ? "ใช่" : "ไม่ใช่")}, " +
        $"Q5={(Q5 == true ? "ใช่" : "ไม่ใช่")}, Q6={(Q6 == true ? "ใช่" : "ไม่ใช่")}, Q7={(Q7 == true ? "ใช่" : "ไม่ใช่")}, Q8={(Q8 == true ? "ใช่" : "ไม่ใช่")}";
}
