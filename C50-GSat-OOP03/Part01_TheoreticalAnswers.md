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

---

## Question 2: Sealed Classes and Methods

**a) What is the purpose of the sealed keyword when applied to a class?**

الكلمة `sealed` عند وضعها على الـ class **تمنع الوراثة منه**، أي لا يمكن لأي class آخر أن يرث من هذا الـ class.

```csharp
public sealed class CompletedShipment : Shipment
{
}

// public class ArchivedShipment : CompletedShipment { }   // Error CS0509: cannot derive from sealed type
```

أسباب استخدامها:

1. **تثبيت التصميم:** الـ class مكتمل ولا نريد تغيير سلوكه بالوراثة. مثلًا `CompletedShipment` تمثل شحنة انتهت، فلا حاجة لأنواع جديدة تُبنى عليها.
2. **الحماية من التغيير غير المقصود:** بعض الـ classes الحساسة لا يجب تغيير سلوكها (مثل `string` فهي `sealed`).
3. **تصميم أبسط:** عدم وجود أبناء يعني أن الـ class أسهل في الفهم والصيانة.

ملاحظة: الـ class الـ `sealed` يستطيع أن **يرث** من class آخر (مثل `CompletedShipment` ترث من `Shipment`)، لكنه لا يستطيع أن يكون **أبًا** لغيره.

**b) What is the difference between a sealed class and a sealed method?**

| وجه المقارنة | Sealed Class | Sealed Method |
|---|---|---|
| يُطبَّق على | الـ class كله | method واحدة فقط |
| ماذا يمنع | الوراثة من الـ class | عمل `override` لهذه الـ method في الـ classes الأبناء |
| هل يمكن الوراثة من الـ class؟ | لا | نعم، الـ class نفسه يمكن أن يكون أبًا لغيره |
| شرط الاستخدام | يمكن وضعها على أي class | تُستخدم فقط مع `override` (أي method أعادت تعريف `virtual` موروثة) |
| مثال من المشروع | `CompletedShipment` | `GenerateCustomsReport()` في `PriorityInternationalShipment` |

```csharp
public class InternationalShipment : Shipment
{
    public virtual void GenerateCustomsReport() { ... }
}

public class PriorityInternationalShipment : InternationalShipment
{
    // Sealed method: children of this class cannot override it again.
    public sealed override void GenerateCustomsReport() { ... }
}
```

في هذا المثال يمكن الوراثة من `PriorityInternationalShipment`، لكن لا يمكن عمل `override` للـ method `GenerateCustomsReport()` فيها.

**c) Can a sealed method be overridden? Why?**

**لا، لا يمكن عمل override لـ method من نوع `sealed`.** المحاولة تعطي خطأ في الـ compile:

```csharp
public class SuperPriorityShipment : PriorityInternationalShipment
{
    // Error CS0239: cannot override inherited member because it is sealed
    // public override void GenerateCustomsReport() { ... }
}
```

السبب: وظيفة `sealed` هي **إيقاف سلسلة الـ override** عند هذه النقطة. عندما تكتب `sealed override`، فأنت تعلن أن هذه هي النسخة **النهائية** من الـ method، ولا يُسمح لأي class ابن بتغييرها. هذا يضمن أن سلوكًا مهمًا (مثل إنشاء تقرير الجمارك) لا يتغير بالخطأ في الـ classes الأبناء.

والـ classes الأبناء ما زالت **ترث** الـ method وتستطيع **استدعاءها** عادة؛ الممنوع فقط هو تغيير تنفيذها بـ `override`.

وللتوضيح أيضًا: لا يمكن كتابة `sealed` على method عادية ليست `override` (خطأ CS0238)، لأن الـ method العادية غير الـ `virtual` لا يمكن عمل `override` لها أصلًا.
