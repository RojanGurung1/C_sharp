namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // TODO 1: void Increase(ref int number) — add 10 to number
        // TODO 2: void GetFullName(out string fullname) — assign your full name
        // TODO 3: int SumAll(params int[] numbers) — return the total
        public void Increase(ref int number)
        {
            number = number + 10;               // evaluates number + 10 and stores it back in the caller's variable
        }

        public void GetFullName(out string fullname)
        {
            fullname = "Alex Morgan";           // the method must assign this
        }

        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int number in numbers)
            {
                sum = sum + number;             // evaluates sum + number and stores the result back in sum
            }
            return sum;
        }

    }
}
