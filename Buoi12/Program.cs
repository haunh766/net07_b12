class Program
{
    public static void Main(string[] args)
    {
       
        // khai báo class generic
        // tạo box với t là string 
        Box<string> boxA = new Box<string>();
        boxA.GiaTri = "hello";
        //boxA.GiaTri = 14; // lỗi vì 14 là cố nguyên không phải string
        Box<int> boxB = new Box<int>();
        boxB.GiaTri = 4; // GiaTri chi nhan so nguyên
        Box<NhanVien> boxC = new Box<NhanVien>();

        Box<CucGach> boxD = new Box<CucGach>();

        Box<List<NhanVien>> boxE = new Box<List<NhanVien>>();
        Box<object> boxF = new Box<object>();
        // T không giới hạn về KDL nhận vào 
        // QuanLy<T> where : class
        // không nhận valuetype

        QuanLy<string> quanLy = new QuanLy<string>();

        QuanLy<NhanVien> quanLy1 = new QuanLy<NhanVien>();

        QuanLy<CucGach> quanLy2 = new QuanLy<CucGach>();

        // QuanLyHanhChinh<T> where : INhanVien
        // chỉ nhận những class có implêmnt INhanVien
        // QuanLyHanhChinh<CucGach> qlhc1 = new QuanLyHanhChinh<CucGach>();
        QuanLyHanhChinh<NVVP> qlhc1 = new QuanLyHanhChinh<NVVP>();


        // Manager<Student>
        Manager<Student> managerStu = new Manager<Student>();
        managerStu.Add(new Student("Nguyễn Văn An", "Toán Cao Cấp 1", 1990));
        managerStu.Add(new Student("Trần Văn Bảo", "Toán Cao Cấp 2", 1990));
        managerStu.Add(new Student("Lê Thị Bé", "Toán Cao Cấp 3", 1990));
        managerStu.Add(new Student("Nguyễn Thị An", "Toán Cao Cấp 4", 1990));

        // managerStu.AddByInput();
        managerStu.Display();



        // book
        Manager<Book> managerBook = new Manager<Book>();
        managerBook.Add(new Book("Sách giáo khoa lớp 1", "Bộ giáo dục", 2000));
        managerBook.Add(new Book("Sách giáo khoa lớp 2", "Bộ giáo dục", 2000));
        managerBook.Add(new Book("Sách giáo khoa lớp 3", "Bộ giáo dục", 2000));
        managerBook.Add(new Book("Sách giáo khoa lớp 4", "Bộ giáo dục", 2000));

    // managerBook.AddByInput();
        managerBook.Display();



        // ACTIVATOR
        // sử dụng tạo instance không dung từ khoá new
        // khởi tạo với class không có contructor
        Type tCucGach = typeof(CucGach);

        Console.WriteLine(tCucGach);
        dynamic cucGach1 = Activator.CreateInstance(tCucGach);
        // CucGach cucGach1 = new CucGach();
        cucGach1.Ten = "Cục gạch nhỏ màu đen";
        Console.WriteLine(cucGach1.Ten);

        // khoi tao bang activatỏ cho contructỏ có tham so
        // dynamic 
        Cat cat1 = new Cat("Hihi");
        object meoMun = Activator.CreateInstance(typeof(Cat), "Doremi");
        Cat cat = (Cat)meoMun;
        cat.Speak();

    ChimCachCut chimCachCut1 = new ChimCachCut();
    // chimCachCut1.Fly();







    }
}