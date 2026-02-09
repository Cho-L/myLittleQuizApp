namespace QuizApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question[] questions = new Question[]
            {
                new Question("대한민국의 수도는 무엇입니까?", 
                new string[]{"워싱턴D.C", "서울", "도쿄", "베이징"}, 
                1),
                new Question("2 + 2 = ?",
                new string[]{"4", "5", "6", "7"},
                0),
                new Question("다음 롤의 챔피언 중 원딜이 아닌 것은?",
                new string[]{"자야", "루시안", "칼리스타", "갱플랭크"},
                3)
            };

            Quiz myQuiz = new Quiz(questions);
            myQuiz.StartQuiz();
        }
    }
}
