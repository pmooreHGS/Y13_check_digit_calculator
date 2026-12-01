namespace Y13_check_digit_calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //DATE: Dec 2026
            //PROGRAM: EAN-13 Check digit calculator
            //AUTHOR: PRM
            //Techniques needed: Array, Iteration, Selection, Modulo division, Arithmetic operations

            int PartialSum = 0, Checkdigit = 0, NearestMultiple = 0;
            int[] myArray = new int[12];
            string uInput = "";

            ////1. VALIDATE INPUT: 12 digits, no chars/letters, not empty
            do
            { 
                Console.Write("Enter a 12 digit bar code all in one go:");
                uInput = Console.ReadLine();
                if (uInput == null || uInput == "")
                {
                    Console.WriteLine("Invalid: empty input");
                }
                else if (!uInput.All(char.IsDigit))
                {
                    Console.WriteLine("Invalid: Just digits (no chars or letters");
                }
                else if (uInput.Length != 12) 
                {
                    Console.WriteLine("Invalid: length must be 12 digits");

                }

            }while (string.IsNullOrEmpty(uInput) || uInput.Length != 12 || !uInput.All(char.IsDigit));

            ////2. CALCULATE PARTIAL SUM AND CHECK DIGIT
            for (int i = 0; i < 12; i++)
            {
                myArray[i] = Convert.ToInt32((uInput[i].ToString())); //uInput[i] is a char, convert it to a string then parse to int
                if (i % 2 == 0)
                {// if the index position is even, multiply by 1 (calculation shown for clarity)
                    PartialSum += myArray[i];
                }
                else
                {//if the index position is odd, multiply by 3
                    PartialSum += myArray[i] * 3;
                }
            }
            Console.WriteLine("Partial sum is: " + PartialSum);


            if (PartialSum % 10 == 0)//if the partial sum is a multiple of 10...
            {
                Checkdigit = 0; //...set check digit to 0 
            }
            else //…otherwise set the check digit to the next multiple of ten…
            {
                //83/10 is 8.3, use Math.Ceiling to rounded up to 9, then multiply by 10 to give 90
                NearestMultiple = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(PartialSum) / 10) * 10);
                //NearestMultiple = (PartialSum / 10 + 1) * 10;
                Checkdigit = NearestMultiple - PartialSum; //…then calculate the checkdigit
            }
            Console.WriteLine("Checkdigit is: " + Checkdigit);

        }
    }
}
