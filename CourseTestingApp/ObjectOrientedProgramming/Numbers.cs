namespace CourseTestingApp.ObjectOrientedProgramming;

public class Numbers
{
    public class NumbersSumCalculator
    {
        public int Calculate(List<int> numbers)
        {
            int sum = 0;
            foreach (var number in numbers)
            {
                if (ShallBeAdded(number))
                {
                    sum += number;
                }
            }
            return sum;
        }

        protected virtual bool ShallBeAdded(int number)
        {
            return true;
        }
    }
    public class PositiveNumbersSumCalculator : NumbersSumCalculator
    {
        protected override bool ShallBeAdded(int number)
        {
            return number > 0;
        }
    }
}