namespace C50_GSat_Basics03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //string title = "clean code";

            //string upperTitle = title.ToUpper();

            //Console.WriteLine(title);
            //Console.WriteLine(upperTitle);

            #endregion

            #region question2
            string str1 = "Clean Code";
            string str2 = "Clean Code";

            Console.WriteLine(ReferenceEquals(str1, str2));
            #endregion
        }
    }
}
