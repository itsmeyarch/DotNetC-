using System.Diagnostics;

namespace _13_Co_And_CotrVar_in_Delegates
{
    /* В C# ключевые слова in и out строго контролируют направление вариантности:
    - in T1 (Контрвариантность): Говорит компилятору, что тип T1 используется только на вход (в качестве параметров метода) Microsoft Learn.
    - out T2 (Ковариантность): Говорит компилятору, что тип T2 используется только на выход (в качестве возвращаемого значения) Microsoft Learn.
     */
    delegate T2 Deleg<in T1, out T2>(T1 d);

    class Program
    {
        static void Main(string[] args)
        {

            Deleg<C, A> deleg = Method;
            deleg(new C()).Info();
            Method(new A()).Info();


            Deleg<A, C> deleg1 = Method;
            Deleg<C, A> deleg2 = deleg1; // ТУТ БУДЕТ ОШИБКА, если убрать in и out!
            deleg2(new C()).Info();

        }

        public static C Method(A a)
        {
            a.Info();
            return new C();
        }

    }

    class A
    {
        public virtual void Info()
        {

            Console.WriteLine("This is A");
        }
    }
    class B : A
    {
        public override void Info()
        {

            Console.WriteLine("This is B");
        }
    }
    class C : B
    {
        public override void Info()
        {

            Console.WriteLine("This is C");
        }
    }
}

/*
 Зачем нужны in и out, если в первом примере всё работало без них?
Без in и out (как в  первом примере) вариативность делегатов работает только при непосредственном присваивании метода (Method Group Conversion).
Добавление in и out позволяет теперь присваивать один делегат другому.
 */