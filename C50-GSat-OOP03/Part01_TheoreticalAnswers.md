# OOP 03 - Part 01: Theoretical Answers (الإجابات النظرية)

## Question 1: Overloading, Overriding, and Binding

**a) What is the difference between Method Overloading and Method Overriding?**

الـ **Method Overloading** هو تعريف أكثر من method بنفس الاسم داخل نفس الـ class، بشرط أن تختلف الـ parameters. أما الـ **Method Overriding** فهو أن يعيد الـ class الابن تعريف method موجودة في الـ class الأب (بنفس الاسم ونفس الـ parameters) ليغيّر سلوكها.

| وجه المقارنة | Method Overloading | Method Overriding |
|---|---|---|
| المعنى | نفس اسم الـ method مع parameters مختلفة | الـ class الابن يعيد تعريف method موروثة |
| مكان الحدوث | عادةً داخل نفس الـ class | بين class أب وclass ابن (يحتاج وراثة) |
| الـ Signature | يجب أن يختلف (عدد الـ parameters أو أنواعها أو ترتيبها) | يجب أن يتطابق (الاسم والـ parameters) |
| نوع الإرجاع | اختلافه وحده لا يكفي للتمييز بين النسختين | لا يُستخدم للتمييز بين النسختين |
| الكلمات المستخدمة | لا يحتاج كلمات خاصة | `virtual` في الأب و`override` في الابن |
| وقت اختيار النسخة | وقت الـ compile (Compile-time Polymorphism) | وقت التشغيل (Run-time Polymorphism) |
| الهدف | استخدام نفس العملية بأكثر من طريقة | تخصيص سلوك الأب لكل نوع ابن |

مثال على الـ Overloading من المشروع (الـ constructors في `Shipment`):

```csharp
// Same name, different parameters
public Shipment(string trackingCode) { ... }
public Shipment(string trackingCode, string description, decimal weight,
                decimal deliveryFee, DeliveryAddress destination) { ... }
```

مثال على الـ Overriding من المشروع (`ExpressShipment` يغيّر طريقة حساب التكلفة):

```csharp
public class Shipment
{
    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }
}

public class ExpressShipment : Shipment
{
    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }
}
```

**b) What is the difference between Static Binding and Dynamic Binding?**

الـ **Binding** هو ربط استدعاء الـ method بالكود الفعلي الذي سيتم تنفيذه.

| وجه المقارنة | Static Binding (Early Binding) | Dynamic Binding (Late Binding) |
|---|---|---|
| وقت الربط | وقت الـ compile | وقت التشغيل (runtime) |
| يعتمد على | النوع المعلَن للمتغير (declared type) | النوع الفعلي للكائن (actual type) |
| أين يظهر | الـ overloaded methods، والـ methods العادية (غير الـ virtual)، والـ static methods، والـ private methods | الـ virtual methods التي تم عمل `override` لها |
| المرونة | أقل | أكبر، وهو أساس الـ Polymorphism |

مثال يوضح الفرق:

```csharp
Shipment shipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address, 30);

shipment.UpdateDeliveryFee(70);          // Static binding: the method is not virtual.
Console.WriteLine(shipment.EstimatedCost); // Dynamic binding: the ExpressShipment version runs.
```

- `UpdateDeliveryFee` ليست `virtual`، لذلك يعرف الـ compiler من النوع المعلَن `Shipment` أي نسخة سيتم استدعاؤها.
- `EstimatedCost` من نوع `virtual`، والمتغير نوعه `Shipment` لكن الكائن الفعلي `ExpressShipment`، فيختار الـ runtime نسخة `ExpressShipment` وتشمل `ExtraFee`.

مثال آخر على الـ Static Binding في الـ overloading:

```csharp
static void Show(object value) { ... }
static void Show(string value) { ... }

object text = "Hello";
Show(text);   // Show(object) runs: the compiler uses the declared type (object).
```

أما الـ Dynamic Binding فيظهر في حلقة مثل `foreach (Shipment s in shipments) s.PrintShipment();` التي ستظهر في الـ Assignment: السطر واحد، لكن النسخة المنفذة تتغير حسب النوع الفعلي لكل كائن.
