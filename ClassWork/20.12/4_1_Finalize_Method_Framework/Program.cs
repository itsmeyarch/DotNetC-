using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _4_1_Finalize_Method_Framework
{
    internal class Program
    {
        FinalizeObject[] obj;
        static void CreateObjects(FinalizeObject[] obj)
        {

            for (int i = 0; i < 30; i++)
                obj[i] = new FinalizeObject(i.ToString());
            Console.WriteLine("Создано 30 объектов!");
        }
        static void Main(string[] args)
        {
            CreateObjects(new FinalizeObject[30]);
            GC.Collect();
            // Обратите внимание, что даже после завершения метода CreateObjects и
            // соответственно удаления из стека ссылки на объект Person в куче,
            // может не последовать немедленного вызова деструктора. Лишь при завершении
            // всей программы гарантировано произойдет очистка памяти.
            // Однако с .NET 5 и в последующих версиях при завершении программы
            // деструкторы не вызываются. Поэтому в программе выше для более быстрой очистки
            // памяти применяется метод GC.Collect и для гарантированного вызова
            // деструктора устанавливается задержка с помощью вызова Console.Read(),
            // который ожидает от пользователя ввода.
            // После завершения приложения  будет активирована сборка мусора, 
            // которая удалит 30 объектов класса FinalizeObject, при этом запустится деструктор.
            //Console.Read();
            Thread.Sleep(5000);
        }
    }

    class FinalizeObject
    {
        public string id { get; set; }

        public FinalizeObject(string id)
        {
            this.id = id;
        }

        ~FinalizeObject()
        {
            Console.WriteLine("Объект {0} уничтожен", id);
            // Освобождаем неуправляемые ресурсы
        }

        /*        
        При очистке сборщик мусора вызывает не деструктор, а метод Finalize класса FinalizeObject
         Метод Finalize уже определен в базовом для всех типов классе Object, однако данный метод нельзя переопределить. 
         И фактическая его реализация происходит через создание деструктора.
*/
        //protected override void Finalize()
        //{
        //    try
        //    {
        //      Console.WriteLine("Объект {0} уничтожен", id);

        //        // здесь идут инструкции деструктора
        //    }
        //    finally
        //    {
        //        base.Finalize();
        //    }
        //}

    }

}
