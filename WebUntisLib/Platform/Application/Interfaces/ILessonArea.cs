using WebUntis.Platform.Domain.Entities.Lessons;

namespace WebUntis.Platform.Application.Interfaces
{
    /// <summary>Lessons with their teachers and students. Students without a user account are included.</summary>
    public interface ILessonArea
    {
        /// <summary>Returns lessons. At least one of the parameters before <paramref name="ct"/> is required.</summary>
        /// <param name="start">First day, or null.</param>
        /// <param name="end">Last day, or null.</param>
        /// <param name="changedAfter">Only lessons that were changed after this time, or null.</param>
        /// <param name="lessonIds">Only these lessons (at most 50 internal ids), or null.</param>
        /// <param name="ct">Cancels the request.</param>
        /// <returns>The lessons.</returns>
        Task<List<Lesson>> GetAllAsync(DateOnly? start = null, DateOnly? end = null, DateTimeOffset? changedAfter = null, IEnumerable<long>? lessonIds = null, CancellationToken ct = default);
    }
}
