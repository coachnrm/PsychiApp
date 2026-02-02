using PsychiApp.Stores;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PsychiApp.Views;

// --- ผู้ประเมินตัวเอง ---
[QueryProperty(nameof(UserId), "id")]
[QueryProperty(nameof(Assessor), "assessor")]
[QueryProperty(nameof(Gender), "gender")]
[QueryProperty(nameof(Age), "age")]
[QueryProperty(nameof(Address), "address")]

// --- Scores from steps ---
[QueryProperty(nameof(Happiness), "happiness")] // 1..10

[QueryProperty(nameof(Rq1), "rq1")]
[QueryProperty(nameof(Rq2), "rq2")]
[QueryProperty(nameof(Rq3), "rq3")]

[QueryProperty(nameof(B1), "b1")]
[QueryProperty(nameof(B2), "b2")]
[QueryProperty(nameof(B3), "b3")]

[QueryProperty(nameof(St1), "st1")]
[QueryProperty(nameof(St2), "st2")]
[QueryProperty(nameof(St3), "st3")]
[QueryProperty(nameof(St4), "st4")]
[QueryProperty(nameof(St5), "st5")]

// 2Q+ (true/false)
[QueryProperty(nameof(Q11), "q11")]
[QueryProperty(nameof(Q12), "q12")]
[QueryProperty(nameof(Q21), "q21")]

// 9Q total (0..27) แนะนำส่งมาเป็นรวมคะแนน
[QueryProperty(nameof(NineQ), "nineq")]


// 8Q (true/false) ถ้าคุณส่งมาเป็นรายข้อ
[QueryProperty(nameof(E8Q1), "e8q1")]
[QueryProperty(nameof(E8Q2), "e8q2")]
[QueryProperty(nameof(E8Q3), "e8q3")]
[QueryProperty(nameof(E8Q4), "e8q4")]
[QueryProperty(nameof(E8Q5), "e8q5")]
[QueryProperty(nameof(E8Q6), "e8q6")]
[QueryProperty(nameof(E8Q7), "e8q7")]
[QueryProperty(nameof(E8Q8), "e8q8")]
public partial class MentalHealthResultPage : ContentPage
{
    public MentalHealthResultVm Vm { get; } = new();
    private readonly MentalHealthSurveyStore _store;

    public MentalHealthResultPage(MentalHealthSurveyStore store)
    {
        InitializeComponent();
        BindingContext = Vm;
        _store = store;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // ? ดึงจาก store มาใส่ VM เพื่อให้ XAML แสดงผล
        //if (string.IsNullOrWhiteSpace(Vm.UserId)) Vm.UserId = _store.UserId;
        //if (string.IsNullOrWhiteSpace(Vm.Assessor)) Vm.Assessor = _store.Assessor;
        //if (string.IsNullOrWhiteSpace(Vm.Gender)) Vm.Gender = _store.Gender;
        //if (string.IsNullOrWhiteSpace(Vm.Age)) Vm.Age = _store.Age;
        //if (string.IsNullOrWhiteSpace(Vm.Address)) Vm.Address = _store.Address;

        // ? สำคัญ: คะแนนความสุข
        if (string.IsNullOrWhiteSpace(Vm.Happiness))
            Vm.Happiness = _store.HappinessScore?.ToString() ?? "";

        // ? RQ 3 ข้อ -> ให้ VM คำนวณ total ได้เองตามเดิม
        if (string.IsNullOrWhiteSpace(Vm.Rq1)) Vm.Rq1 = _store.Rq1?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.Rq2)) Vm.Rq2 = _store.Rq2?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.Rq3)) Vm.Rq3 = _store.Rq3?.ToString() ?? "";

        // ? Burnout 3 ข้อ -> ให้ VM คำนวณ total ได้เองตามเดิม
        if (string.IsNullOrWhiteSpace(Vm.B1)) Vm.B1 = _store.B1?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.B2)) Vm.B2 = _store.B2?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.B3)) Vm.B3 = _store.B3?.ToString() ?? "";

        // ? ST-5 5 ข้อ -> ให้ VM คำนวณ total ได้เองตามเดิม
        if (string.IsNullOrWhiteSpace(Vm.St1)) Vm.St1 = _store.St1?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.St2)) Vm.St2 = _store.St2?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.St3)) Vm.St3 = _store.St3?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.St4)) Vm.St4 = _store.St4?.ToString() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.St5)) Vm.St5 = _store.St5?.ToString() ?? "";

        // ? 2Q+ -> เติม Q11/Q12/Q21 ให้ VM (VM จะคำนวณ TwoQScoreText เอง)
        if (string.IsNullOrWhiteSpace(Vm.Q11)) Vm.Q11 = _store.Q11?.ToString().ToLowerInvariant() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.Q12)) Vm.Q12 = _store.Q12?.ToString().ToLowerInvariant() ?? "";
        if (string.IsNullOrWhiteSpace(Vm.Q21)) Vm.Q21 = _store.Q21?.ToString().ToLowerInvariant() ?? "";

        // ? 9Q total (0..27) ดึงจาก store มาแสดง
        if (string.IsNullOrWhiteSpace(Vm.NineQ))
            Vm.NineQ = (_store.NineQScore ?? 0).ToString();

        // ? 8Q: ดึงจาก store (0/1) -> ใส่เป็น string เพื่อให้ VM คำนวณ EightQYesCount ได้
        if (string.IsNullOrWhiteSpace(Vm.E8Q1)) Vm.E8Q1 = (_store.E8Q1 ?? 0).ToString();
        if (string.IsNullOrWhiteSpace(Vm.E8Q2)) Vm.E8Q2 = (_store.E8Q2 ?? 0).ToString();
        if (string.IsNullOrWhiteSpace(Vm.E8Q3)) Vm.E8Q3 = (_store.E8Q3 ?? 0).ToString();
        if (string.IsNullOrWhiteSpace(Vm.E8Q4)) Vm.E8Q4 = (_store.E8Q4 ?? 0).ToString();
        if (string.IsNullOrWhiteSpace(Vm.E8Q5)) Vm.E8Q5 = (_store.E8Q5 ?? 0).ToString();
        if (string.IsNullOrWhiteSpace(Vm.E8Q6)) Vm.E8Q6 = (_store.E8Q6 ?? 0).ToString();
        if (string.IsNullOrWhiteSpace(Vm.E8Q7)) Vm.E8Q7 = (_store.E8Q7 ?? 0).ToString();
        if (string.IsNullOrWhiteSpace(Vm.E8Q8)) Vm.E8Q8 = (_store.E8Q8 ?? 0).ToString();
    }

    // -------- user info --------
    public string UserId { set => Vm.UserId = Uri.UnescapeDataString(value ?? ""); }
    public string Assessor { set => Vm.Assessor = Uri.UnescapeDataString(value ?? ""); }
    public string Gender { set => Vm.Gender = Uri.UnescapeDataString(value ?? ""); }
    public string Age { set => Vm.Age = Uri.UnescapeDataString(value ?? ""); }
    public string Address { set => Vm.Address = Uri.UnescapeDataString(value ?? ""); }

    // -------- scores --------
    public string Happiness { set => Vm.Happiness = Uri.UnescapeDataString(value ?? ""); }

    public string Rq1 { set => Vm.Rq1 = Uri.UnescapeDataString(value ?? ""); }
    public string Rq2 { set => Vm.Rq2 = Uri.UnescapeDataString(value ?? ""); }
    public string Rq3 { set => Vm.Rq3 = Uri.UnescapeDataString(value ?? ""); }

    public string B1 { set => Vm.B1 = Uri.UnescapeDataString(value ?? ""); }
    public string B2 { set => Vm.B2 = Uri.UnescapeDataString(value ?? ""); }
    public string B3 { set => Vm.B3 = Uri.UnescapeDataString(value ?? ""); }

    public string St1 { set => Vm.St1 = Uri.UnescapeDataString(value ?? ""); }
    public string St2 { set => Vm.St2 = Uri.UnescapeDataString(value ?? ""); }
    public string St3 { set => Vm.St3 = Uri.UnescapeDataString(value ?? ""); }
    public string St4 { set => Vm.St4 = Uri.UnescapeDataString(value ?? ""); }
    public string St5 { set => Vm.St5 = Uri.UnescapeDataString(value ?? ""); }

    public string Q11 { set => Vm.Q11 = Uri.UnescapeDataString(value ?? ""); }
    public string Q12 { set => Vm.Q12 = Uri.UnescapeDataString(value ?? ""); }
    public string Q21 { set => Vm.Q21 = Uri.UnescapeDataString(value ?? ""); }

    public string NineQ { set => Vm.NineQ = Uri.UnescapeDataString(value ?? ""); }

    public string E8Q1 { set => Vm.E8Q1 = Uri.UnescapeDataString(value ?? ""); }
    public string E8Q2 { set => Vm.E8Q2 = Uri.UnescapeDataString(value ?? ""); }
    public string E8Q3 { set => Vm.E8Q3 = Uri.UnescapeDataString(value ?? ""); }
    public string E8Q4 { set => Vm.E8Q4 = Uri.UnescapeDataString(value ?? ""); }
    public string E8Q5 { set => Vm.E8Q5 = Uri.UnescapeDataString(value ?? ""); }
    public string E8Q6 { set => Vm.E8Q6 = Uri.UnescapeDataString(value ?? ""); }
    public string E8Q7 { set => Vm.E8Q7 = Uri.UnescapeDataString(value ?? ""); }
    public string E8Q8 { set => Vm.E8Q8 = Uri.UnescapeDataString(value ?? ""); }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}

/* -------------------- VM -------------------- */

public class MentalHealthResultVm : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // ---------- user info ----------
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

    // ---------- raw inputs (string from query) ----------
    private string _happiness = "";
    public string Happiness
    {
        get => _happiness;
        set { _happiness = value; RaiseAll(); }
    }

    private string _rq1 = "", _rq2 = "", _rq3 = "";
    public string Rq1 { get => _rq1; set { _rq1 = value; RaiseAll(); } }
    public string Rq2 { get => _rq2; set { _rq2 = value; RaiseAll(); } }
    public string Rq3 { get => _rq3; set { _rq3 = value; RaiseAll(); } }

    private string _b1 = "", _b2 = "", _b3 = "";
    public string B1 { get => _b1; set { _b1 = value; RaiseAll(); } }
    public string B2 { get => _b2; set { _b2 = value; RaiseAll(); } }
    public string B3 { get => _b3; set { _b3 = value; RaiseAll(); } }

    private string _st1 = "", _st2 = "", _st3 = "", _st4 = "", _st5 = "";
    public string St1 { get => _st1; set { _st1 = value; RaiseAll(); } }
    public string St2 { get => _st2; set { _st2 = value; RaiseAll(); } }
    public string St3 { get => _st3; set { _st3 = value; RaiseAll(); } }
    public string St4 { get => _st4; set { _st4 = value; RaiseAll(); } }
    public string St5 { get => _st5; set { _st5 = value; RaiseAll(); } }

    // 2Q+ (bool as string "true/false" หรือ "True/False" หรือ "1/0")
    private string _q11 = "", _q12 = "", _q21 = "";
    public string Q11 { get => _q11; set { _q11 = value; RaiseAll(); } }
    public string Q12 { get => _q12; set { _q12 = value; RaiseAll(); } }
    public string Q21 { get => _q21; set { _q21 = value; RaiseAll(); } }

    // 9Q total
    private string _nineq = "";
    public string NineQ { get => _nineq; set { _nineq = value; RaiseAll(); } }

    // 8Q answers (true/false)
    private string _e8q1 = "", _e8q2 = "", _e8q3 = "", _e8q4 = "", _e8q5 = "", _e8q6 = "", _e8q7 = "", _e8q8 = "";
    public string E8Q1 { get => _e8q1; set { _e8q1 = value; RaiseAll(); } }
    public string E8Q2 { get => _e8q2; set { _e8q2 = value; RaiseAll(); } }
    public string E8Q3 { get => _e8q3; set { _e8q3 = value; RaiseAll(); } }
    public string E8Q4 { get => _e8q4; set { _e8q4 = value; RaiseAll(); } }
    public string E8Q5 { get => _e8q5; set { _e8q5 = value; RaiseAll(); } }
    public string E8Q6 { get => _e8q6; set { _e8q6 = value; RaiseAll(); } }
    public string E8Q7 { get => _e8q7; set { _e8q7 = value; RaiseAll(); } }
    public string E8Q8 { get => _e8q8; set { _e8q8 = value; RaiseAll(); } }

    // ---------- computed helpers ----------
    private static int ParseInt(string s)
        => int.TryParse(s, out var v) ? v : 0;

    private static bool? ParseBool(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        s = s.Trim().ToLowerInvariant();

        if (s == "true" || s == "1" || s == "y" || s == "yes") return true;
        if (s == "false" || s == "0" || s == "n" || s == "no") return false;
        return null;
    }

    // Card 2
    public string HappinessScoreText => string.IsNullOrWhiteSpace(Happiness) ? "-" : Happiness;
    public string HappinessHint
    {
        get
        {
            var v = ParseInt(Happiness);
            if (v <= 0) return "ยังไม่มีข้อมูล";
            if (v <= 3) return "ความสุขน้อย";
            if (v <= 6) return "ความสุขปานกลาง";
            return "ความสุขมาก";
        }
    }

    // Card 3
    public int RqTotal => ParseInt(Rq1) + ParseInt(Rq2) + ParseInt(Rq3);
    public string RqTotalText => (Rq1 == "" && Rq2 == "" && Rq3 == "") ? "-" : RqTotal.ToString();
    public string RqHint => (Rq1 == "" && Rq2 == "" && Rq3 == "") ? "ยังไม่มีข้อมูล" : "รวมจาก 3 ข้อ (RQ1–RQ3)";

    // Card 4
    public int BurnoutTotal => ParseInt(B1) + ParseInt(B2) + ParseInt(B3);
    public string BurnoutTotalText => (B1 == "" && B2 == "" && B3 == "") ? "-" : BurnoutTotal.ToString();
    public string BurnoutHint => (B1 == "" && B2 == "" && B3 == "") ? "ยังไม่มีข้อมูล" : "รวมจาก 3 ข้อ (B1–B3)";

    // Card 5
    public int StressTotal => ParseInt(St1) + ParseInt(St2) + ParseInt(St3) + ParseInt(St4) + ParseInt(St5);
    public string StressTotalText => (St1 == "" && St2 == "" && St3 == "" && St4 == "" && St5 == "") ? "-" : StressTotal.ToString();
    public string StressHint => (St1 == "" && St2 == "" && St3 == "" && St4 == "" && St5 == "") ? "ยังไม่มีข้อมูล" : "รวมจาก 5 ข้อ (ST1–ST5)";

    // Card 6 (2Q+) ให้เป็น “จำนวนข้อที่ตอบใช่” (0..2) เฉพาะ 2Q / ส่วน Q21 เป็นคำถามฆ่าตัวตาย
    public int TwoQYesCount
    {
        get
        {
            var yes1 = ParseBool(Q11) == true ? 1 : 0;
            var yes2 = ParseBool(Q12) == true ? 1 : 0;
            return yes1 + yes2;
        }
    }
    public string TwoQScoreText => (ParseBool(Q11) is null || ParseBool(Q12) is null) ? "-" : TwoQYesCount.ToString();
    public string TwoQHint
    {
        get
        {
            var b1 = ParseBool(Q11);
            var b2 = ParseBool(Q12);
            if (b1 is null || b2 is null) return "ยังไม่มีข้อมูล";
            return $"ตอบใช่ {TwoQYesCount}/2 ข้อ";
        }
    }

    // Card 7 (9Q total)
    public int NineQTotal => ParseInt(NineQ);
    public string NineQTotalText => string.IsNullOrWhiteSpace(NineQ) ? "-" : NineQTotal.ToString();
    public string NineQHint => string.IsNullOrWhiteSpace(NineQ) ? "ยังไม่มีข้อมูล" : "คะแนนรวม 9Q (0–27)";

    // Card 8 (8Q) นับจำนวน “ใช่”
    public int EightQYesCount
    {
        get
        {
            int Yes(string x) => ParseBool(x) == true ? 1 : 0;
            return Yes(E8Q1) + Yes(E8Q2) + Yes(E8Q3) + Yes(E8Q4) + Yes(E8Q5) + Yes(E8Q6) + Yes(E8Q7) + Yes(E8Q8);
        }
    }
    public string EightQTotalText
    {
        get
        {
            // ถ้าไม่มีข้อมูลเลย -> "-"
            if (ParseBool(E8Q1) is null && ParseBool(E8Q2) is null && ParseBool(E8Q3) is null && ParseBool(E8Q4) is null &&
                ParseBool(E8Q5) is null && ParseBool(E8Q6) is null && ParseBool(E8Q7) is null && ParseBool(E8Q8) is null)
                return "-";

            return EightQYesCount.ToString();
        }
    }
    public string EightQHint
    {
        get
        {
            if (EightQTotalText == "-") return "ยังไม่มีข้อมูล";
            return $"ตอบใช่ {EightQYesCount}/8 ข้อ";
        }
    }

    public string EightQSummary
    {
        get
        {
            if (EightQTotalText == "-") return "";
            string T(string s) => ParseBool(s) == true ? "ใช่" : "ไม่ใช่";
            return $"Q1={T(E8Q1)}, Q2={T(E8Q2)}, Q3={T(E8Q3)}, Q4={T(E8Q4)}, Q5={T(E8Q5)}, Q6={T(E8Q6)}, Q7={T(E8Q7)}, Q8={T(E8Q8)}";
        }
    }

    private void RaiseAll()
    {
        // แจ้ง UI ทุก property ที่เป็น computed
        OnPropertyChanged(nameof(HappinessScoreText));
        OnPropertyChanged(nameof(HappinessHint));

        OnPropertyChanged(nameof(RqTotal));
        OnPropertyChanged(nameof(RqTotalText));
        OnPropertyChanged(nameof(RqHint));

        OnPropertyChanged(nameof(BurnoutTotal));
        OnPropertyChanged(nameof(BurnoutTotalText));
        OnPropertyChanged(nameof(BurnoutHint));

        OnPropertyChanged(nameof(StressTotal));
        OnPropertyChanged(nameof(StressTotalText));
        OnPropertyChanged(nameof(StressHint));

        OnPropertyChanged(nameof(TwoQYesCount));
        OnPropertyChanged(nameof(TwoQScoreText));
        OnPropertyChanged(nameof(TwoQHint));

        OnPropertyChanged(nameof(NineQTotal));
        OnPropertyChanged(nameof(NineQTotalText));
        OnPropertyChanged(nameof(NineQHint));

        OnPropertyChanged(nameof(EightQYesCount));
        OnPropertyChanged(nameof(EightQTotalText));
        OnPropertyChanged(nameof(EightQHint));
        OnPropertyChanged(nameof(EightQSummary));
    }
}
