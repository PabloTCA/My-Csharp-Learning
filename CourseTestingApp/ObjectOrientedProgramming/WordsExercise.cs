namespace CourseTestingApp.ObjectOrientedProgramming;

public class WordsExercise
{
    public class Exercise
    {
        public List<string> ProcessAll(List<string> words)
        {
            var stringsProcessors = new List<StringsProcessor>
            {
                new StringsTrimmingProcessor(),
                new StringsUppercaseProcessor()
            };
    
            List<string> result = words;
            foreach (var stringsProcessor in stringsProcessors)
            {
                result = stringsProcessor.Process(result);
            }
            return result;
        }
    }
    
    //your code goes here
    public class StringsProcessor
    {
        protected virtual bool Trimming { get; }
        public List<string> Process(List<string> words)
        {
            var processedWords = new List<string>();
            
            foreach(var word in words)
            {
                processedWords.Add(Trimming ? word.Substring(0,word.Length/2) : word.ToUpper());
            }
            return processedWords;
        }
    }
    public class StringsTrimmingProcessor : StringsProcessor
    {
        protected override bool Trimming => true;
    }
    public class StringsUppercaseProcessor :StringsProcessor
    {
    }
}
