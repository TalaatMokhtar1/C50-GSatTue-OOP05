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
        }
    }
}
