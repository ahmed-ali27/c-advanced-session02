namespace Advanced_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Advanced C#

            #region Q1
            //Q1: What is a generic class? Why use generics?
            //Answer ==> انك تخلي الكلاس بتاعك لو جواه بروبرتي يقدر تخلي انه البروبرتي يتبعتلها ايي نوع تايب انت عايزه ف main
            //علشان تحل مشكله تكرار الكود واني مقعدش اعمل لكل حاجه كلاس يعني انا لو انا عندي كلاسس وجواه بروبرتي بخزن فيها داتا والداتا من انواع مختلفه منقعدش نعمل كلاسات كتير
            #endregion

            #region Q2
            //var container = new Container<int>();
            //container.Add(10);

            #endregion

            #region Q3
            //Pair<int, string> pair = new Pair<int, string>()
            //{
            //    IntEmployee = 1,
            //    NameEmployee = "ALi"
            //};

            //Console.WriteLine(pair.IntEmployee);// outPut==> 1;
            //Console.WriteLine(pair.NameEmployee);// outPut==> "Ali";

            #endregion

            #region Q4
            //Q4: What is a generic method?
            //Methods that work with different data types, without repeating code.

            //SwapVariable swap =new SwapVariable();
            //int x = 10;
            //int y = 20;

            //swap.Swap(ref x,ref y);
            //Console.WriteLine(x); // 20
            //Console.WriteLine(y); // 10

            #endregion

            #region Q5
            //int[] number = { 10, 20, 30,90,64,89,22,17 };

            //int result = FIndMax.MaxInt(number);
            //Console.WriteLine(result);// outPut ==> 90 

            #endregion

            #region Q6
            //الـ Generic Interface هو Interface بنستخدم فيه Generic Type Parameter زي <T>، وده بيخلينا نستخدم نفس الـ Interface مع أنواع بيانات مختلفة بدل ما نعمل Interface منفصل لكل نوع.
            #endregion

            #region Q7
            //Q7: What is the 'struct' constraint? Write an example.
            //Answer => انه انا بفرض شرط علي Generic Type Parameter، إن النوع اللي هيتم تمريره لازم فاليو تايب
            // public class NameStruct<T> where T : struct {

            // } //المفروض هنا بقوله انه لازم ال Generic يكون Struct مينفعش يكون حاجه تانيه 
            #endregion

            #region Q8
            //Q8: What is the 'class' constraint? Write an example.
            //Answer => انا بفرض شرط علي ال Generic Type Parameters انه يكون من نوع RfrenceType

            // public class NameClass<T> where T : class{
            // }

            #endregion

            #region Q9
            //Q9: What is the 'new()' constraint? Write an example?
            //Answer =>  إنك بتفرض شرط على  Generic Type Parameter، إن النوع اللي هتبعته لازم يكون عنده Public Parameterless Constructor. 

            //public class NameClass<T> where T : new(){
            // mustBe ==> 
            //public T CreateObject()
            //{
            //    return new T();
            //}
            // 
            //}
            #endregion

            #region Q10
            //Q10: What is the interface constraint? Write an example.
            //Answer => انك بتفرض شرط علي Generics Type Paremter انه يكون من نوع InterFace
            // public class NameClass<T> where T : NameInterFace{
            // }

            #endregion

            #region Q11
            // What is the base class constraint?
            //انك بتفرض علي ال Generics type Parameter انه يكون انه  البيزكلاس دا يكون بيورث من الاب بتاعه عشان لو حطينا كلاس تاني مش بيكون بيورث من الاب مش هينفع
            /*
             * public class Animal
            {
            }

            public class Dog : Animal
             {
              }

              public class Cat : Animal
            {
            }

            public class NameClass<T> where T : Animal
            {
            }
            {
            }

            public class Dog : Animal
            {
            }

            public class Cat : Animal
            {
            }

            public class NameClass<T> where T : Animal
            {
            }
             */
            #endregion

            #region Q12
            //Q12: How do you apply multiple constraints? Write an example.
            //public class NameClass<T> where T : Animal, IPrintable, new(){}



            #endregion

            #region q13
            // What does the 'default' keyword do in generics?
            //يعني هات القيمه الافتراضيه للنوع نفسه مهما كان نوعه
            #endregion
            #endregion
        }
    }
}

