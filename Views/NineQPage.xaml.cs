using PsychiApp.Stores;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PsychiApp.Views;

[QueryProperty(nameof(UserId), "id")]
[QueryProperty(nameof(Assessor), "assessor")]
[QueryProperty(nameof(Gender), "gender")]
[QueryProperty(nameof(Age), "age")]
[QueryProperty(nameof(Address), "address")]
public partial class NineQPage : ContentPage
{
    public NineQVm Vm { get; } = new();
    private readonly MentalHealthSurveyStore _store;

    public NineQPage(MentalHealthSurveyStore store)
    {
        InitializeComponent();
        BindingContext = Vm;

        _store = store ?? throw new ArgumentNullException(nameof(store));

        // ✅ restore ถ้าเคยตอบแล้ว
        Vm.Q1 = _store.Nq1;
        Vm.Q2 = _store.Nq2;
        Vm.Q3 = _store.Nq3;
        Vm.Q4 = _store.Nq4;
        Vm.Q5 = _store.Nq5;
        Vm.Q6 = _store.Nq6;
        Vm.Q7 = _store.Nq7;
        Vm.Q8 = _store.Nq8;
        Vm.Q9 = _store.Nq9;

        // ✅ ถ้ามีค่าที่ restore มา ให้ highlight ตามค่าที่เคยเลือกไว้
        RestoreHighlight();

        // ตั้งค่า “สี/ขอบ” ให้ทุกแถว (ยังไม่เลือก)
        InitRow(Q1Grid);
        InitRow(Q2Grid);
        InitRow(Q3Grid);
        InitRow(Q4Grid);
        InitRow(Q5Grid);
        InitRow(Q6Grid);
        InitRow(Q7Grid);
        InitRow(Q8Grid);
        InitRow(Q9Grid);
    }

    private void RestoreHighlight()
    {
        if (Vm.Q1 is not null) HighlightRow(Q1Grid, Vm.Q1.Value);
        if (Vm.Q2 is not null) HighlightRow(Q2Grid, Vm.Q2.Value);
        if (Vm.Q3 is not null) HighlightRow(Q3Grid, Vm.Q3.Value);
        if (Vm.Q4 is not null) HighlightRow(Q4Grid, Vm.Q4.Value);
        if (Vm.Q5 is not null) HighlightRow(Q5Grid, Vm.Q5.Value);
        if (Vm.Q6 is not null) HighlightRow(Q6Grid, Vm.Q6.Value);
        if (Vm.Q7 is not null) HighlightRow(Q7Grid, Vm.Q7.Value);
        if (Vm.Q8 is not null) HighlightRow(Q8Grid, Vm.Q8.Value);
        if (Vm.Q9 is not null) HighlightRow(Q9Grid, Vm.Q9.Value);
    }

    private void SaveNineQToStore(int qNo, int choice)
    {
        choice = Math.Clamp(choice, 0, 3);

        switch (qNo)
        {
            case 1: _store.Nq1 = choice; break;
            case 2: _store.Nq2 = choice; break;
            case 3: _store.Nq3 = choice; break;
            case 4: _store.Nq4 = choice; break;
            case 5: _store.Nq5 = choice; break;
            case 6: _store.Nq6 = choice; break;
            case 7: _store.Nq7 = choice; break;
            case 8: _store.Nq8 = choice; break;
            case 9: _store.Nq9 = choice; break;
        }

        // ✅ อัปเดตรวมทุกครั้งที่เลือก
        _store.NineQScore = CalcNineQScoreFromStore();
    }

    private int CalcNineQScoreFromStore()
    {
        return (_store.Nq1 ?? 0) + (_store.Nq2 ?? 0) + (_store.Nq3 ?? 0) +
               (_store.Nq4 ?? 0) + (_store.Nq5 ?? 0) + (_store.Nq6 ?? 0) +
               (_store.Nq7 ?? 0) + (_store.Nq8 ?? 0) + (_store.Nq9 ?? 0);
    }



    public string UserId { set => Vm.UserId = Uri.UnescapeDataString(value ?? ""); }
    public string Assessor { set => Vm.Assessor = Uri.UnescapeDataString(value ?? ""); }
    public string Gender { set => Vm.Gender = Uri.UnescapeDataString(value ?? ""); }
    public string Age { set => Vm.Age = Uri.UnescapeDataString(value ?? ""); }
    public string Address { set => Vm.Address = Uri.UnescapeDataString(value ?? ""); }

    // CommandParameter = "qNo|choice"

        

    private void Q_Clicked(object sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        var raw = btn.CommandParameter?.ToString() ?? "";
        var parts = raw.Split('|');
        if (parts.Length != 2) return;

        if (!int.TryParse(parts[0], out var qNo)) return;
        if (!int.TryParse(parts[1], out var choice)) return; // 0..3

        Vm.SetAnswer(qNo, choice);
        // ✅ save ลง store + update NineQScore ทุกครั้งที่เลือก
        SaveNineQToStore(qNo, choice);

        var grid = GetGridByQ(qNo);
        if (grid != null)
        {
            HighlightRow(grid, choice);
        }

        NineQError.IsVisible = false;
    }

    private Grid? GetGridByQ(int qNo) => qNo switch
    {
        1 => Q1Grid,
        2 => Q2Grid,
        3 => Q3Grid,
        4 => Q4Grid,
        5 => Q5Grid,
        6 => Q6Grid,
        7 => Q7Grid,
        8 => Q8Grid,
        9 => Q9Grid,
        _ => null
    };

    private void InitRow(Grid grid)
    {
        // 0=Green, 1=Blue, 2=Yellow, 3=Red
        var colors = new[]
        {
            Color.FromArgb("#16A34A"),
            Color.FromArgb("#2563EB"),
            Color.FromArgb("#F59E0B"),
            Color.FromArgb("#DC2626")
        };

        for (int i = 0; i < grid.Children.Count; i++)
        {
            if (grid.Children[i] is Button b)
            {
                var c = colors[Math.Clamp(i, 0, 3)];
                b.BorderColor = c;
                b.TextColor = c;
                b.BackgroundColor = Colors.Transparent;
                b.Opacity = 1.0;
                b.Scale = 1.0;
            }
        }
    }

    private void HighlightRow(Grid grid, int selectedChoice)
    {
        var colors = new[]
        {
            Color.FromArgb("#16A34A"),
            Color.FromArgb("#2563EB"),
            Color.FromArgb("#F59E0B"),
            Color.FromArgb("#DC2626")
        };

        for (int i = 0; i < grid.Children.Count; i++)
        {
            if (grid.Children[i] is not Button b) continue;

            var c = colors[Math.Clamp(i, 0, 3)];

            if (i == selectedChoice)
            {
                b.BackgroundColor = c;
                b.TextColor = Colors.White;
                b.BorderColor = c;
                b.Scale = 1.02;
            }
            else
            {
                b.BackgroundColor = Colors.Transparent;
                b.TextColor = c;
                b.BorderColor = c;
                b.Scale = 1.0;
            }
        }
    }

    private async void Next_Clicked(object sender, EventArgs e)
    {
        if (!Vm.IsComplete)
        {
            NineQError.Text = "กรุณาตอบให้ครบทั้ง 9 ข้อก่อนกดถัดไป";
            NineQError.IsVisible = true;
            return;
        }

        // ✅ กันพลาด: sync store อีกครั้ง (เผื่อบางกรณี)
        _store.Nq1 = Vm.Q1; _store.Nq2 = Vm.Q2; _store.Nq3 = Vm.Q3;
        _store.Nq4 = Vm.Q4; _store.Nq5 = Vm.Q5; _store.Nq6 = Vm.Q6;
        _store.Nq7 = Vm.Q7; _store.Nq8 = Vm.Q8; _store.Nq9 = Vm.Q9;
        _store.NineQScore = Vm.TotalScore;


        // TODO: ไป STEP 7/8 (ตัวอย่างส่งต่อ)
        // await Shell.Current.GoToAsync(nameof(NextStepPage), new Dictionary<string, object> { ... });

        //await DisplayAlert("9Q", $"บันทึกคำตอบครบแล้ว ✅\nคะแนนรวม (ตัวอย่าง): {Vm.TotalScore}", "OK");

        await Shell.Current.GoToAsync(nameof(Suicide8QPage), new Dictionary<string, object>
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

/* -------------------- VM -------------------- */
public class NineQVm : INotifyPropertyChanged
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

    // choice: 0..3
    public int? Q1 { get => _q1; set { _q1 = value; RaiseQ("Q1"); } }
    public int? Q2 { get => _q2; set { _q2 = value; RaiseQ("Q2"); } }
    public int? Q3 { get => _q3; set { _q3 = value; RaiseQ("Q3"); } }
    public int? Q4 { get => _q4; set { _q4 = value; RaiseQ("Q4"); } }
    public int? Q5 { get => _q5; set { _q5 = value; RaiseQ("Q5"); } }
    public int? Q6 { get => _q6; set { _q6 = value; RaiseQ("Q6"); } }
    public int? Q7 { get => _q7; set { _q7 = value; RaiseQ("Q7"); } }
    public int? Q8 { get => _q8; set { _q8 = value; RaiseQ("Q8"); } }
    public int? Q9 { get => _q9; set { _q9 = value; RaiseQ("Q9"); } }

    private int? _q1, _q2, _q3, _q4, _q5, _q6, _q7, _q8, _q9;

    public void SetAnswer(int qNo, int choice)
    {
        switch (qNo)
        {
            case 1: Q1 = choice; break;
            case 2: Q2 = choice; break;
            case 3: Q3 = choice; break;
            case 4: Q4 = choice; break;
            case 5: Q5 = choice; break;
            case 6: Q6 = choice; break;
            case 7: Q7 = choice; break;
            case 8: Q8 = choice; break;
            case 9: Q9 = choice; break;
        }
    }

    private void RaiseQ(string q)
    {
        OnPropertyChanged(q);
        OnPropertyChanged(q + "Text");
        OnPropertyChanged(nameof(IsComplete));
        OnPropertyChanged(nameof(TotalScore));
    }

    private static string ToText(int? choice) => choice switch
    {
        0 => "ไม่มีเลย",
        1 => "เป็นบางวัน (1-7 วัน)",
        2 => "เป็นบ่อย (>7 วัน)",
        3 => "เป็นทุกวัน",
        _ => "ยังไม่ได้เลือก"
    };

    public string Q1Text => "คะแนนที่เลือก: " + ToText(Q1);
    public string Q2Text => "คะแนนที่เลือก: " + ToText(Q2);
    public string Q3Text => "คะแนนที่เลือก: " + ToText(Q3);
    public string Q4Text => "คะแนนที่เลือก: " + ToText(Q4);
    public string Q5Text => "คะแนนที่เลือก: " + ToText(Q5);
    public string Q6Text => "คะแนนที่เลือก: " + ToText(Q6);
    public string Q7Text => "คะแนนที่เลือก: " + ToText(Q7);
    public string Q8Text => "คะแนนที่เลือก: " + ToText(Q8);
    public string Q9Text => "คะแนนที่เลือก: " + ToText(Q9);

    public bool IsComplete =>
        Q1 is not null && Q2 is not null && Q3 is not null && Q4 is not null && Q5 is not null &&
        Q6 is not null && Q7 is not null && Q8 is not null && Q9 is not null;

    // ตัวอย่าง “คะแนนรวม” (0..27) ถ้าคุณต้องการคำนวณ
    public int TotalScore =>
        (Q1 ?? 0) + (Q2 ?? 0) + (Q3 ?? 0) + (Q4 ?? 0) + (Q5 ?? 0) + (Q6 ?? 0) + (Q7 ?? 0) + (Q8 ?? 0) + (Q9 ?? 0);
}

