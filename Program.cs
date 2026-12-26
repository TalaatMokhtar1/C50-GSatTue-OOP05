namespace Assignment09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // a) What happens when you assign one object variable to another object variable?
            // b) Does assigning one object to another create a new object? Explain.
            // c) What is the difference between copying an object and copying its reference?

            // a) إيه اللي بيحصل لما تساوي متغير من نوع object بمتغير تاني (زي shipment2 = shipment1)؟
            //    - اللي بيتنسخ هو ال Reference (العنوان في ال Stack) بس، فالاتنين بيبقوا بيشاوروا على نفس ال Object في ال Heap.
            //    - بالتالي أي تعديل بيحصل من خلال متغير منهم بيسمع فوراً في المتغير التاني.

            // b) هل مساواة object ب object تاني بتعمل object جديد
            //    - لأ، مش بتعمل object جديد في ال Heap خالص.
            //    - هي بس بتخلي المتغير التاني يشاور على نفس العنوان بتاع ال Object الأصلي (نفس ال Identity وال HashCode).

            // c) 
            //    - نسخ ال Reference: بيكون عندنا object واحد بس في ال Heap ومتغيرين بيشاوروا عليه، فالتعديل من أي واحد بيأثر في التاني.
            //    - نسخ ال Object: بيتكريت object جديد خالص في ال Heap بعنوان (Identity) مختلف وبياخد نسخة من البيانات (Object State).

            #endregion
            #region Question 2
            // a) What is a Shallow Copy?
            // b) What is a Deep Copy?
            // c) What happens to reference-type members when a Shallow Copy is created?
            // d) What happens to reference-type members when a Deep Copy is created?
            // e) Give one situation where Deep Copy would be safer than Shallow Copy.

            // a) إيه هو ال Shallow Copy؟
            //    - نسخ سطحي لل Object (عادةً باستخدام MemberwiseClone()): بيعمل object جديد وينسخ قيم ال Value Types زي ما هي،
            //      لكن بالنسبة لل Reference-Type members بينسخ ال Reference (العنوان) بتاعها بس مش بيعمل منها نسخ جديدة.

            // b) إيه هو ال Deep Copy؟
            //    - نسخ عميق وكامل لل Object: بيعمل object جديد وكمان بيعمل نسخ جديدة مستقلة لكل ال Reference-Type members اللي جواه،
            //      بحيث النسخة تبقى منفصلة 100% عن الأصل.

            // c) 
            //    - الأصل والنسخة بيفضلوا مشاركين نفس ال Reference لنفس ال Object الداخلي (زي DeliveryAddress)،
            //      فلو عدلت العنوان من النسخة هيتغير في الأصل كمان.

            // d) 
            //    - بيتعمل object داخلي جديد (new DeliveryAddress) للنسخة، فلو عدلت العنوان في النسخة الأصل مبيتأثرش خالص.

            // e) 
            //    - لما نكون بنعمل نسخة من شحنة (Shipment) عشان نعدل عنوان التوصيل بتاعها لشحنة تانية أو نعمل عليها تجربة (Draft)،
            //      لو استخدمنا Shallow Copy تعديل العنوان هيبوظ عنوان الشحنة الأصلية، أما مع Deep Copy فالأصل بيفضل محمي وسليم.
            #endregion

            #region Question 3
            // a) What is a static field, and how is it different from an instance field?
            // b) What is a static method? Can a static method directly access instance members?
            // c) What is a static constructor, and when is it executed?
            // d) What is a static class? Can you create an object from a static class?

            // a)
            //    - ال static field ده متغير تابع للكلاس نفسه ومشترك بين كل ال objects (نسخة واحدة بس في الميموري زي TotalShipmentsCreated).
            //    - أما ال instance field فده تابع لكل object لوحده، وكل object جديد بيكون ليه نسخته الخاصة من القيمة (زي Weight و TrackingCode).

            // b)  
            //    - ال static method هي method تابعة للكلاس نفسه وبنناديها باسم الكلاس مباشرة من غير ما نعمل object (زي Shipment.GetTotalShipmentsCreated()).
            //    - لأ، مينفعش توصل مباشرة لل instance members لأنها بتشتغل من غير object محدد (مفيش this).

            // c) 
            //    - هو constructor خاص (بدون access modifier وبدون parameters) بيستخدم لتهيئة ال static fields مرة واحدة بس.
            //    - بيتنفذ تلقائياً مرة واحدة بس طول عمر البرنامج قبل أول استخدام للكلاس (سواء قبل أول object أو أول استدعاء ل static member)، وممنوع نناديه يدوي.

            // d) 
            //    - هو كلاس بيحتوي على static members فقط وبيستخدم ك Helper أو Utilities (زي DeliveryUtilities).
            //    - لأ ممنوع تعمل منه object ب new وممنوع أي كلاس يورث منه.
            #endregion

            #region Question 4
            // a) What is an Extension Method?
            // b) What keyword must be used in the first parameter of an extension method?
            // c) Where must an extension method be declared?
            // d) Can an extension method access private members of the class it extends?

            // a)
            //    - هي طريقة بنضيف بيها methods جديدة لنوع أو كلاس موجود بالفعل من غير ما نعدل الكود الأصلي بتاعه ومن غير ما نعمل inheritance منه.

            // b)
            //    - كلمة this (زي: public static string GetSummary(this Shipment shipment)).

            // c) 
            //    - لازم تكون static method ومتعرفة جوا top-level static class (زي ShipmentExtensions).

            // d) 
            //    - لأ، متقدرش توصل لل private members لأنها في الحقيقة method خارجية وبتشوف بس ال members المتاحة (زي public أو internal في نفس المشروع).
            #endregion

            #region Question 5
            // a) What is a Partial Class?
            // b) Why would a developer split one class into multiple files?
            // c) What is a Partial Method?
            // d) What happens if a declared partial method has no implementation?

            // a)
            //    - هو كلاس واحد متقسم على أكتر من ملف .cs باستخدام كلمة partial، وال Compiler بيجمعهم مع بعض ككلاس واحد وقت ال Build (زي Shipment.cs و Shipment.Tracking.cs).

            // b) 
            //    1- عشان لو الكلاس كبير يتنظم حسب الوظيفة (زي فصل كود التتبع في Shipment.Tracking.cs) فيبقى أسهل في القراءة والصيانة.
            //    2- عشان أكتر من مبرمج يقدروا يشتغلوا على نفس الكلاس في نفس الوقت من غير تعارض (وكمان لفصل الكود المولد تلقائياً عن كود المبرمج).

            // c) 
            //    - هي method بتتعرف ال signature بتاعتها في جزء من ال partial class (بوجود كلمة partial)، وممكن يتكتب تنفيذها في جزء تاني من نفس الكلاس.

            // d) 
            //    - ال Compiler بيشيل التعريف بتاعها وبيشيل أي استدعاء ليها تلقائياً وقت ال Compile من غير ما يطلع أي Error ولا يأثر على الأداء.
            #endregion

            #region Question 12
            // 11 - Main() Checklist (Assignment 05 + All Assignment 04 functionality)

            DeliveryUtilities.PrintSystemTitle();

            int initialCount = Shipment.GetTotalShipmentsCreated();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();

            StandardShipment standardShipment = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                "Cairo",
                "Tahrir Street",
                15,
                "In Transit");
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment expressShipment = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                "Mansoura",
                "Hay El-Gamaa Street",
                50,
                30,
                "Out For Delivery");
            Console.WriteLine("Express Shipment Created");

            InternationalShipment internationalShipment = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                "Alexandria",
                "Corniche Street",
                22,
                "Germany",
                100,
                "Delivered");
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            // 1. Object Copying (Reference Assignment vs CopyShipment)
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment assignedShipment = standardShipment;
            Console.WriteLine($"Original Shipment : {standardShipment.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object : {object.ReferenceEquals(standardShipment, assignedShipment)}");

            Shipment copiedByMethod = standardShipment.CopyShipment();
            Console.WriteLine($"CopyShipment Same Object : {object.ReferenceEquals(standardShipment, copiedByMethod)}");

            // 2. Shallow Copy
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("------------------------------------------");

            Shipment shallowCopy = standardShipment.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {standardShipment.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standardShipment.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {object.ReferenceEquals(standardShipment.Destination, shallowCopy.Destination)}");

            // إرجاع العنوان الأصلي إلى Cairo قبل تجربة ال Deep Copy
            standardShipment.Destination.City = "Cairo";

            // 3. Deep Copy
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("------------------------------------------");

            Shipment deepCopy = standardShipment.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standardShipment.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standardShipment.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {object.ReferenceEquals(standardShipment.Destination, deepCopy.Destination)}");

            // 4. Extension Methods
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine(expressShipment.GetSummary());
            Console.WriteLine(internationalShipment.GetSummary());
            Console.WriteLine($"SH001 Is Delivered : {standardShipment.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {internationalShipment.IsDelivered()}");

            // 5. Tracking Status (Partial Class + Partial Method)
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();

            standardShipment.UpdateTrackingStatus("Out For Delivery");

            // 6. Static Utilities
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();

            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            // 7. Partial Method
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();

            standardShipment.UpdateTrackingStatus("Delivered");

           
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            DeliveryCenter center = new DeliveryCenter("Cairo Main Center");
            center.Driver = driver;

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            Console.WriteLine();
            center.PrintAllShipments();
            Console.WriteLine();
            center.PrintTrackingStatuses();
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Insurance (Using IInsurable[])");
            DeliveryUtilities.PrintSeparator();
            IInsurable[] insurables = { standardShipment, expressShipment, internationalShipment };
            foreach (IInsurable item in insurables)
            {
                DeliveryReport.PrintInsurance(item);
            }

            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status (Using ITrackable[])");
            DeliveryUtilities.PrintSeparator();
            ITrackable[] trackables = { standardShipment, expressShipment, internationalShipment };
            foreach (ITrackable item in trackables)
            {
                DeliveryReport.PrintShipment(item);
            }

            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
            #endregion
        }
    }
}
