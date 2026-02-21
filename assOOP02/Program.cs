namespace assOOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region Q1_Part1
            //a) Identify at least two problems with this design from an encapsulation perspective.
            // 1- owner and balance is a public attribute 2-in the method we don't make a condition to cheak the balance this make the balance negative value and this can't be valid
            //b) Describe how you would fix this class to follow proper encapsulation principles.You do not need to write the full code.
            // make the owner and balance private 
            // make a condition if (balance > 0) {balance-=amount} to cheak the balance
            // c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.
            // because this will make a invalid and make bugs
            #endregion
            #region Q2_part2
            //What is the difference between a field and a property in C#?
            // field -> can't validate it and access direct / property -> can validate it and controll acess
            //Can a property contain logic?
            //yes 
            // Give an example of a read-only property that returns a calculated value.
            /*
             * private int price 
             * private int totalpieces
             * public int total
             * {
             * get {return price * totalpieces }
             * }
             */
            #endregion
        }
    }
}
