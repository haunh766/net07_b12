// T : để chữ gì cũng được nhưng khuyến khích để T cho dev khác dễ hiểu
using System.Reflection;

class Manager<T> where T : class
{
    public List<T> lst = new List<T>();

    //add
    //nhận vào tham số là T
    public void Add(T item)
    {
        lst.Add(item);
    }


// demo này chỉ hỗ trợ nếu property là kiểu base , không dùng được néu là list, hashset,...
    public void AddByInput()
    {
        // T = student -> thì mình cho nhập dữ liệu liện quan đến studen
        // 
        T item = Activator.CreateInstance<T>();// khởi tạo ra 1 item có kiểu là T

        // lấy ra ds property của T để cho nhập liệu phù hợp
        // student => fullname, classname, yob
        // book => .... tương tự
        PropertyInfo[] proplst = typeof(T).GetProperties();
        foreach(PropertyInfo prop in proplst)
        {
            Console.Write($"Nhập {prop.Name}: ");
            string value = Console.ReadLine();
            // int , double , ...
            // chuyển đổi về đúng type
            var valueConvert = Convert.ChangeType(value, prop.PropertyType);

            // set gias trij cho properti hieenj tai vao cho item
            prop.SetValue(item,valueConvert);
            
        }
        // nhap xong properti thif theem item vao lst
        lst.Add(item);


    }

    // Display
    public void Display()
    {
        Console.WriteLine($"\n---Danh Sách của các {typeof(T)}----\n");
        foreach(T item in lst)
        {
            Console.WriteLine(item.ToString());
        }
    }


}

// tạo class Student
// hoten, lop, namsinh

class Student
{
    public string FullName { get; set; }
    public string ClassName { get; set; }
    public int Yob { get; set; }
    public Student(){}
    public Student(string fullname, string className, int yob)
    {
        FullName = fullname;
        ClassName = className;
        Yob = yob;
    }

    public override string ToString()
    {
        return $"Fullname: {FullName} - Class: {ClassName} - Year of bird: {Yob}";
    }

    // log

}

// Book : tensach, tacgia , nam phat hanh
class Book
{
    public string BookName { get; set; }
    public string AuthorName { get; set; }
    public int Year { get; set; }
public Book (){}
    public Book (string bookName, string author, int year)
    {
        BookName = bookName;
        AuthorName = author;
        Year = year;
    }

     public override string ToString()
    {
        return $"BookName: {BookName} - Author: {AuthorName} - Year: {Year}";
    }
}

// sau do dung manager dể khởi tại phần quản lý book và student



// Kế thừa, đa hình , trừu tượng

// Trừu tượng:  quy định cái khung, ẩn đi chi tiết , cụ thể class con sex triển khai

//kế thừa : class con nhận tất cả (public , protectec,...) từ class cha hoặc interface đã định nghĩa
    // kế thừa giúp thực hiện hoá trừu tượng
// Đa hình : 
    // kế thừa + abstract class / vitural/ override => 1 phương thucứ có nhiều cấch thể hiện khác nhau