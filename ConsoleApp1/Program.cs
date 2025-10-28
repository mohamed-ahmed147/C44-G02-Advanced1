namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Assignment 01
            #region Q1
            Range<int> range = new Range<int>('z', 'a');

            //bool isInRange = range.IsInRange('y');
            //Console.WriteLine(isInRange);

            int length = range.Length();

            Console.WriteLine(length);
            #endregion


            #region 
            ArrayList arrayList = new ArrayList() { 1, 2, "khaled", 6, 7.2, 'a' };

            Helper.ReverseArrayList(arrayList); 4 3  2 1
            *
            foreach (object obj in arrayList) *
                Console.Write(obj + " ");
            #endregion

            #region 

            List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            List<int> result = Helper.ReturnEvenOnly(list);

            foreach (int i in result)
                Console.WriteLine(i + "");
            #endregion


            #region 
            FixedList<int> list = new FixedList<int>(5);

            list.Add(1);
            list.Add(2);
            list.Add(3);
            list.Add(4);
            list.Add(5);
            list.Add(6);

            Console.WriteLine(list.Get(3));
            #endregion


            #region Q5

            int index = Helper.FindFirstNonRepeated("KKhaled");
            Console.WriteLine(index);
            #endregion
            #endregion
        }
    }
}
