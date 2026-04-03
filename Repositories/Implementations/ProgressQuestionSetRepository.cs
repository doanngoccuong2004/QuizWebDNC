using Microsoft.EntityFrameworkCore;
using QuizWeb_TrioForce.Data;
using QuizWeb_TrioForce.Models;
using QuizWeb_TrioForce.Repositories.Interfaces;

namespace QuizWeb_TrioForce.Repositories.Implementations
{
    public class ProgressQuestionSetRepository : IProgressQuestionSetRepository
    {
        private readonly AppDbContext _context;

        public ProgressQuestionSetRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddProgressQuestionSet(ProgressQuestionSet progressQuestionSet)
        {
            await _context.ProgressQuestionSets.AddAsync(progressQuestionSet);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProgressQuestionSet(ProgressQuestionSet progressQuestionSet)
        {
                _context.ProgressQuestionSets.Remove(progressQuestionSet);
                await _context.SaveChangesAsync();
        }

        public async Task<List<ProgressQuestionSet>> GetAllProgressQuestionSets(string username)
        {
            return await _context.ProgressQuestionSets
                .AsNoTracking()
                .Include(pqs => pqs.QuestionSet)
                    .ThenInclude(qs => qs.Questions)
                .Where(pqs => pqs.UserName == username && !pqs.IsCompleted)
                .ToListAsync();
        }

        public async Task<ProgressQuestionSet?> GetProgressQuestionSetByUsernameAndQSetId(string username, int id)
        {
            return await _context.ProgressQuestionSets.AsNoTracking().Where(pqs => pqs.UserName == username && pqs.QSetId == id).FirstOrDefaultAsync();
        }

        public async Task UpdateProgressQuestionSet(ProgressQuestionSet progressQuestionSet)
        {
            _context.ProgressQuestionSets.Update(progressQuestionSet);
            await _context.SaveChangesAsync();
        }
    }
}
