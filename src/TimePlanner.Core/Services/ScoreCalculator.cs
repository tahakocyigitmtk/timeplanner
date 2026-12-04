using TimePlanner.Core.Domain;

namespace TimePlanner.Core.Services;

// Skoru hesaplayan saf sınıf: saat ya da veritabanı bilmez (ADR-006, ADR-022).
public static class ScoreCalculator
{
    // Her görev için tek bir TaskScore üretir. Geç eklenen görevler dışarıda kalır (ADR-008).
    public static IReadOnlyList<TaskScore> CalculateTasks(
        IEnumerable<TaskItem> tasks, IEnumerable<Block> blocks)
    {
        var result = new List<TaskScore>();

        foreach (var task in tasks)
        {
            if (task.IsLateAdded) continue;

            // Aynı göreve ait tüm blokların süresi toplanır; blok yoksa 0 olur.
            int actualSeconds = blocks
                .Where(b => b.TaskId == task.Id)
                .Sum(b => b.DurationSeconds);

            // Dakika -> saniye çevirimi sadece burada yapılır (ADR-021).
            int plannedSeconds = task.PlannedMinutes * 60;

            result.Add(new TaskScore(task.Id, plannedSeconds, actualSeconds));
        }

        return result;
    }

    // Görev bazlı sonuçları toplayıp tek bir ScoreResult üretir.
    public static ScoreResult Calculate(
        IEnumerable<TaskItem> tasks, IEnumerable<Block> blocks)
    {
        var taskScores = CalculateTasks(tasks, blocks);

        return new ScoreResult(
            taskScores.Sum(t => t.PlannedSeconds),
            taskScores.Sum(t => t.CreditedSeconds));
    }
}
