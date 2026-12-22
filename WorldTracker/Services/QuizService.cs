using System.Text.Json;
using WorldTracker.Models;

namespace WorldTracker.Services
{
    public class QuizService
    {
        private static readonly JsonSerializerOptions _options =
            new JsonSerializerOptions { WriteIndented = true };

        private readonly string _path =
            Path.Combine(FileSystem.Current.AppDataDirectory, "quizresults.json");

        public async Task<List<QuizResult>> LoadAsync()
        {
            if (!File.Exists(_path))
                return new List<QuizResult>();     // First run: no results yet

            try
            {
                string json = await File.ReadAllTextAsync(_path);
                List<QuizResult>? results = JsonSerializer.Deserialize<List<QuizResult>>(json);
                return results ?? new List<QuizResult>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return new List<QuizResult>();    //damaged file start fresh
            }
        }

        public async Task AddResultAsync(int score, int total)
        {
            List<QuizResult> results = await LoadAsync();

            QuizResult result = new QuizResult();
            result.Date = DateTime.Now;
            result.Score = score;
            result.Total = total;
            results.Add(result);

            try
            {
                string json = JsonSerializer.Serialize(results, _options);
                await File.WriteAllTextAsync(_path, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }
    }
}
