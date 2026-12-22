using WorldTracker.Models;
using WorldTracker.Services;

namespace WorldTracker
{
    public partial class QuizPage : ContentPage
    {
        private const int TotalQuestions = 10;

        private readonly CountryService _countryService = new CountryService();
        private readonly QuizService _quizService = new QuizService();
        private readonly Random _random = new Random();
        private readonly List<Button> _options = new List<Button>();

        private List<Country> _pool = new List<Country>();
        private int _questionNumber = 0;
        private int _score = 0;
        private string _correctAnswer = "";
        private bool _answered = false;

        public QuizPage()
        {
            InitializeComponent();
            _options.Add(Option0);
            _options.Add(Option1);
            _options.Add(Option2);
            _options.Add(Option3);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ShowStatsAsync();
        }

        private async Task ShowStatsAsync()
        {
            List<QuizResult> results = await _quizService.LoadAsync();

            if (results.Count == 0)
            {
                StatsLabel.Text = "No quizzes played yet.";
                return;
            }

            int best = 0;
            int totalScore = 0;
            foreach (QuizResult result in results)
            {
                if (result.Score > best)
                    best = result.Score;
                totalScore += result.Score;
            }

            double average = (double)totalScore / results.Count;

            StatsLabel.Text = $"Games played: {results.Count}\n" +
                              $"Best score: {best} out of {TotalQuestions}\n" +
                              $"Average score: {average:0.0}";
        }

        private async void Start_Clicked(object? sender, EventArgs e)
        {
            List<Country> all = await _countryService.GetCountriesAsync();

            // Only use countries that actually have a capital
            _pool = new List<Country>();
            foreach (Country country in all)
            {
                if (country.Capital != null && country.Capital.Count > 0
                    && !string.IsNullOrWhiteSpace(country.Capital[0]))
                {
                    _pool.Add(country);
                }
            }

            if (_pool.Count < 10)
            {
                StatsLabel.Text = "Not enough country data yet. Open the Countries tab first.";
                return;
            }

            _score = 0;
            _questionNumber = 1;
            StartButton.IsVisible = false;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            _answered = false;
            FeedbackLabel.Text = "";
            NextButton.IsVisible = false;

            Country country = _pool[_random.Next(_pool.Count)];
            _correctAnswer = country.Capital[0];

            // The correct answer plus 3 different wrong ones
            List<string> answers = new List<string>();
            answers.Add(_correctAnswer);
            while (answers.Count < 4)
            {
                Country other = _pool[_random.Next(_pool.Count)];
                string capital = other.Capital[0];
                if (!answers.Contains(capital))
                    answers.Add(capital);
            }

            // Shuffle so the correct answer is not always first
            for (int i = answers.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                string temp = answers[i];
                answers[i] = answers[j];
                answers[j] = temp;
            }

            ProgressLabel.Text = $"Question {_questionNumber} of {TotalQuestions}     Score: {_score}";
            QuestionLabel.Text = $"What is the capital of {country.Name.Common}?";

            for (int i = 0; i < _options.Count; i++)
            {
                _options[i].Text = answers[i];
                _options[i].IsVisible = true;
                _options[i].IsEnabled = true;
            }
        }

        private async void Option_Clicked(object? sender, EventArgs e)
        {
            Button? clicked = sender as Button;
            if (clicked == null || _answered)
                return;

            _answered = true;
            foreach (Button button in _options)
                button.IsEnabled = false;

            if (clicked.Text == _correctAnswer)
            {
                _score++;
                FeedbackLabel.Text = "Correct!";
            }
            else
            {
                FeedbackLabel.Text = "Wrong. The answer was " + _correctAnswer + ".";
            }

            if (_questionNumber >= TotalQuestions)
                await FinishAsync();
            else
                NextButton.IsVisible = true;
        }

        private void Next_Clicked(object? sender, EventArgs e)
        {
            _questionNumber++;
            ShowQuestion();
        }

        private async Task FinishAsync()
        {
            await _quizService.AddResultAsync(_score, TotalQuestions);

            foreach (Button button in _options)
                button.IsVisible = false;

            ProgressLabel.Text = "";
            QuestionLabel.Text = $"Quiz finished! You scored {_score} out of {TotalQuestions}.";
            StartButton.Text = "Play again";
            StartButton.IsVisible = true;

            await ShowStatsAsync();
        }
    }
}