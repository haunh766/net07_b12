class SOLID
{



    // 
    // new order 
    // order.CreateOrder()
    // Facade Pattern
    // tạo ra cổng_chun_mua(){
    // order
    //  payment  tồn kho. shipping
    //}
    // cổng_chun_mua.order
    // cổng_chun_mua.payment
}/// /

// order -  xử lý đơn hàng
// payment
// tồn kho
// giao hàng
// thông báo
// tích điểm


// 
public class OrderSer
{
    public void CreateOrder() { }
}
public class PaymentSer { }
public class UpdateInventorSẻ { }
public class ShippingSer { }
public class NotiSer { }
public class PointSer { }


// S: 
interface IGuiThongBao
{
    // gửi mail
    void Gui();
    //gửi zalo
}
// O: 
/*
    Đóng: đóng code cũ / class / function đã dùng, module đã deploy. Hạn chế thay đổi trực tiếp khi có yêu cầu mới 
    
    Mở: kế thừa , implement , override để mình mở rộng thêm
*/

//L : Nguyên tắc thay thế Liskov -  Điều này có nghĩa là khi một lớp con kế thừa từ một lớp cha, nó phải duy trì được các hành vi và chức năng của lớp cha.


abstract class Bird
{
    public string Ten { get; set; }
}
interface IFly
{
    public void Fly();
}
//chim se
class ChimSe : Bird, IFly
{

    public void Fly()
    {
        Console.WriteLine("ChimSe bay cao");
    }
}

class ChimCachCut : Bird
{
    // public override void Fly()
    // {
    //     throw new NotImplementedException();
    // }
}

// I: => hướng về tách interface
// phân tách interface thành nhiều caí hơn , không đồn quá nhiều method vào trong 1 interface
// 1 class không nên bị hụ thuộc vào những interface mà nó không dùng đên => giảm sự phụ thuộc , 

interface IPrinter
{
    void Photo();


    void Scan();

    void PhotoColor();
    
}



public class MayIn1990 : IPrinter
{
    public void Photo()
    {
        Console.WriteLine("Photo copy");
    }

    public void PhotoColor()
    {
        // máy cũ kh photo màu dc
        throw new NotImplementedException();
    }

    public void Scan()
    {
        // mấy cùid bắp kh scan được
        throw new NotImplementedException();
    }
}
//git remote add origin https://github.com/haunh766/net07_b12.git
public class MayIn2010 : IPrinter
{
    public void Photo()
    {
        Console.WriteLine("Photo copy");
    }

    public void PhotoColor()
    {
       Console.WriteLine("Photo màu");
    }

    public void Scan()
    {
        // mấy cùid bắp kh scan được
        throw new NotImplementedException();
    }
}