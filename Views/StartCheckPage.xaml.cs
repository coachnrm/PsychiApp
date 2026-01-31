using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PsychiApp.Views;

public partial class StartCheckPage : ContentPage
{
    private StartCheckVm Vm => (StartCheckVm)BindingContext;

    public StartCheckPage()
    {
        InitializeComponent();
        BindingContext = new StartCheckVm();

        // ทำให้จอเล็กเป็นแถวเดียว (stack), จอใหญ่เป็น 2 คอลัมน์
        SizeChanged += (_, __) => ApplyResponsiveLayout(Width);
    }

    private void ApplyResponsiveLayout(double width)
    {
        // ปรับ threshold ได้ตามต้องการ
        var isNarrow = width < 900;

        if (isNarrow)
        {
            // 1 คอลัมน์ 2 แถว
            ContentGrid.ColumnDefinitions.Clear();
            ContentGrid.RowDefinitions.Clear();

            ContentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            ContentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            ContentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

            Grid.SetRow(LeftCard, 0);
            Grid.SetColumn(LeftCard, 0);

            Grid.SetRow(RightCard, 1);
            Grid.SetColumn(RightCard, 0);
        }
        else
        {
            // 2 คอลัมน์ 1 แถว
            ContentGrid.ColumnDefinitions.Clear();
            ContentGrid.RowDefinitions.Clear();

            ContentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            ContentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            ContentGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

            Grid.SetRow(LeftCard, 0);
            Grid.SetColumn(LeftCard, 0);

            Grid.SetRow(RightCard, 0);
            Grid.SetColumn(RightCard, 1);
        }
    }

    private void Gender_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        // กันกรณีเช็คซ้อน
        if (!e.Value) return;

        // อิงจาก Binding IsMale/IsFemale อยู่แล้ว แต่ทำให้แน่ใจว่าอีกฝั่งเป็น false
        if (sender is RadioButton rb)
        {
            // ถ้า IsMale ถูกติ๊ก => IsFemale false
            if (Vm.IsMale) Vm.IsFemale = false;
            if (Vm.IsFemale) Vm.IsMale = false;
        }
    }

    private void Province_Changed(object sender, EventArgs e)
    {
        Vm.LoadDistricts();
    }

    private void District_Changed(object sender, EventArgs e)
    {
        Vm.LoadSubdistricts();
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        // ถ้าเข้าหน้านี้จาก Shell route
        await Shell.Current.GoToAsync("..");
    }

    private void CancelId_Clicked(object sender, EventArgs e)
    {
        Vm.YourId = "";
    }

    //private async void StartCheck_Clicked(object sender, EventArgs e)
    //{
    //    LeftError.IsVisible = false;
    //    RightError.IsVisible = false;

    //    var leftOk = Vm.ValidateLeft(out var leftMsg);
    //    var rightOk = Vm.ValidateRight(out var rightMsg);

    //    if (!leftOk)
    //    {
    //        LeftError.Text = leftMsg;
    //        LeftError.IsVisible = true;
    //    }

    //    if (!rightOk)
    //    {
    //        RightError.Text = rightMsg;
    //        RightError.IsVisible = true;
    //    }

    //    if (!leftOk || !rightOk)
    //        return;

    //    // ตรงนี้คือจุดที่คุณจะไป Step 2 หรือเริ่มแบบสอบถาม
    //    await DisplayAlert("ผ่านการตรวจสอบ", "เริ่มตรวจเช็คสุขภาพใจ (ไปขั้นตอนถัดไปได้)", "OK");

    //    // ตัวอย่าง: ไปหน้า Step2
    //    // await Shell.Current.GoToAsync(nameof(Step2Page));
    //}

    private async void StartCheck_Clicked(object sender, EventArgs e)
    {
        LeftError.IsVisible = false;
        RightError.IsVisible = false;

        var leftOk = Vm.ValidateLeft(out var leftMsg);
        var rightOk = Vm.ValidateRight(out var rightMsg);

        if (!leftOk)
        {
            LeftError.Text = leftMsg;
            LeftError.IsVisible = true;
        }

        if (!rightOk)
        {
            RightError.Text = rightMsg;
            RightError.IsVisible = true;
        }

        if (!leftOk || !rightOk)
            return;

        // ? ส่งข้อมูลไปหน้าใหม่ผ่าน query string (Shell navigation)
        var route =
            $"{nameof(HappinessCheckPage)}" +
            $"?id={Uri.EscapeDataString(Vm.YourId ?? "")}" +
            $"&assessor={Uri.EscapeDataString(Vm.SelectedAssessor ?? "")}" +
            $"&gender={Uri.EscapeDataString(Vm.IsMale ? "ชาย" : "หญิง")}" +
            $"&age={Uri.EscapeDataString(Vm.SelectedAge ?? "")}" +
            $"&address={Uri.EscapeDataString($"{Vm.Address} {Vm.SelectedSubdistrict} {Vm.SelectedDistrict} {Vm.SelectedProvince}")}";

        await Shell.Current.GoToAsync(route);
    }

}

/* -------------------- ViewModel -------------------- */

public class StartCheckVm : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private string _yourId = "11830759";
    public string YourId
    {
        get => _yourId;
        set { _yourId = value; OnPropertyChanged(); }
    }

    public ObservableCollection<string> AgeOptions { get; } = new();
    public ObservableCollection<string> AssessorOptions { get; } = new();

    public ObservableCollection<string> ProvinceOptions { get; } = new();
    public ObservableCollection<string> DistrictOptions { get; } = new();
    public ObservableCollection<string> SubdistrictOptions { get; } = new();

    public ObservableCollection<FactorItem> FactorOptions { get; } = new();

    private string? _selectedAge;
    public string? SelectedAge { get => _selectedAge; set { _selectedAge = value; OnPropertyChanged(); } }

    private string? _selectedAssessor;
    public string? SelectedAssessor { get => _selectedAssessor; set { _selectedAssessor = value; OnPropertyChanged(); } }

    private string? _selectedProvince;
    public string? SelectedProvince { get => _selectedProvince; set { _selectedProvince = value; OnPropertyChanged(); } }

    private string? _selectedDistrict;
    public string? SelectedDistrict { get => _selectedDistrict; set { _selectedDistrict = value; OnPropertyChanged(); } }

    private string? _selectedSubdistrict;
    public string? SelectedSubdistrict { get => _selectedSubdistrict; set { _selectedSubdistrict = value; OnPropertyChanged(); } }

    private string _address = "";
    public string Address { get => _address; set { _address = value; OnPropertyChanged(); } }

    private bool _isMale;
    public bool IsMale { get => _isMale; set { _isMale = value; OnPropertyChanged(); } }

    private bool _isFemale;
    public bool IsFemale { get => _isFemale; set { _isFemale = value; OnPropertyChanged(); } }

    public StartCheckVm()
    {
        // ตัวอย่างข้อมูล (คุณเปลี่ยนเป็นดึงจาก API ได้)
        for (int i = 10; i <= 80; i++) AgeOptions.Add(i.ToString());

        AssessorOptions.Add("ประเมินตนเอง");
        AssessorOptions.Add("ผู้ปกครอง/ญาติ");
        AssessorOptions.Add("เจ้าหน้าที่");

        ProvinceOptions.Add("สมุทรสาคร");
        ProvinceOptions.Add("กรุงเทพมหานคร");
        ProvinceOptions.Add("นครปฐม");

        // เริ่มต้นโหลดอำเภอ/ตำบลจากจังหวัดแรก (optional)
        SelectedProvince = ProvinceOptions.FirstOrDefault();
        LoadDistricts();

        // ปัจจัย (ใส่ให้คล้ายภาพ)
        FactorOptions.Add(new FactorItem("1. ผู้ป่วยโรคติดเชื้อ COVID-19"));
        FactorOptions.Add(new FactorItem("2. ถูกกักตัวที่บ้าน (Home Quarantine)"));
        FactorOptions.Add(new FactorItem("3. สมาชิกในครอบครัวมีผู้ป่วย/ถูกกักตัว"));
        FactorOptions.Add(new FactorItem("4. ว่างงาน/ถูกเลิกจ้างจากงาน"));
        FactorOptions.Add(new FactorItem("5. ธุรกิจประสบปัญหาสภาพคล่อง/ล้มเหลว"));
        FactorOptions.Add(new FactorItem("6. รายได้น้อย/มีหนี้สิน"));
        FactorOptions.Add(new FactorItem("7. ผู้ป่วยเรื้อรังต้องรับยาต่อเนื่อง"));
        FactorOptions.Add(new FactorItem("8. เป็นผู้พิการทางกาย"));
        FactorOptions.Add(new FactorItem("9. เคยป่วยจิตเวชหรือมีปัญหาทางจิต"));
        FactorOptions.Add(new FactorItem("10. ครอบครัวมีผู้สูงอายุ/เด็กแรกเกิด"));
        FactorOptions.Add(new FactorItem("11. ครอบครัวมีผู้พิการ/ทางจิต"));
        FactorOptions.Add(new FactorItem("12. ครอบครัวมีผู้ป่วยติดเตียง"));
        FactorOptions.Add(new FactorItem("13. ไม่อยู่ใกล้กลุ่มที่ระบุข้างต้น"));
    }

    public void LoadDistricts()
    {
        DistrictOptions.Clear();
        SubdistrictOptions.Clear();
        SelectedDistrict = null;
        SelectedSubdistrict = null;

        // ตัวอย่าง mapping
        if (SelectedProvince == "สมุทรสาคร")
        {
            DistrictOptions.Add("เมืองสมุทรสาคร");
            DistrictOptions.Add("กระทุ่มแบน");
            DistrictOptions.Add("บ้านแพ้ว");
        }
        else if (SelectedProvince == "กรุงเทพมหานคร")
        {
            DistrictOptions.Add("บางรัก");
            DistrictOptions.Add("ปทุมวัน");
            DistrictOptions.Add("ดินแดง");
        }
        else
        {
            DistrictOptions.Add("เมือง");
            DistrictOptions.Add("สามพราน");
        }

        SelectedDistrict = DistrictOptions.FirstOrDefault();
        LoadSubdistricts();
    }

    public void LoadSubdistricts()
    {
        SubdistrictOptions.Clear();
        SelectedSubdistrict = null;

        // ตัวอย่าง
        if (SelectedDistrict is null)
            return;

        SubdistrictOptions.Add("ตำบล 1");
        SubdistrictOptions.Add("ตำบล 2");
        SubdistrictOptions.Add("ตำบล 3");

        SelectedSubdistrict = SubdistrictOptions.FirstOrDefault();
    }

    public bool ValidateLeft(out string message)
    {
        if (string.IsNullOrWhiteSpace(SelectedAge))
        {
            message = "กรุณาเลือกอายุ";
            return false;
        }

        if (!IsMale && !IsFemale)
        {
            message = "กรุณาเลือกเพศ";
            return false;
        }

        if (string.IsNullOrWhiteSpace(SelectedAssessor))
        {
            message = "กรุณาเลือกประเภทผู้ประเมิน";
            return false;
        }

        if (string.IsNullOrWhiteSpace(SelectedProvince) ||
            string.IsNullOrWhiteSpace(SelectedDistrict) ||
            string.IsNullOrWhiteSpace(SelectedSubdistrict))
        {
            message = "กรุณาเลือก จังหวัด/อำเภอ/ตำบล ให้ครบ";
            return false;
        }

        message = "";
        return true;
    }

    public bool ValidateRight(out string message)
    {
        // ต้องเลือกอย่างน้อย 1 ข้อ
        if (!FactorOptions.Any(x => x.IsSelected))
        {
            message = "กรุณาเลือกอย่างน้อย 1 ข้อ";
            return false;
        }

        message = "";
        return true;
    }
}

public class FactorItem : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string Title { get; }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set { _isSelected = value; OnPropertyChanged(); }
    }

    public FactorItem(string title) => Title = title;
}
