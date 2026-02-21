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
            #region Q3_part1
            //a) What is `this[int index]` called? Explain its purpose.
            // this is a indexer 
            //control data and provide array like access to object 
            //b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?
            //exception error / we make a condition to ensure the length array
            //c) Can a class have more than one indexer? If yes, give an example of when that would be useful.
            //yes / examble if we have a library we want to search a book using name or using ISBN so we need to make a teo indexer to do this 

            #endregion
            #region Q4_part1
            //a)What does the `static` keyword mean on `TotalOrders`? How is it different from the `Item` field?
            // mean -> the field can't access by object can acess with whole class
            //item access by object
            //b) Can a static method inside `Order` access the `Item` field directly? Why or why not?
            //no because static belong to the class not to object so can't access instance field in it 
            #endregion
        }
    }
}
