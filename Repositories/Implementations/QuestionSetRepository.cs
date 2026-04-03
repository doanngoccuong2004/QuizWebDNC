using Microsoft.EntityFrameworkCore;
using QuizWeb_TrioForce.Data;
using QuizWeb_TrioForce.DTOs;
using QuizWeb_TrioForce.Models;
using QuizWeb_TrioForce.Repositories.Interfaces;

namespace QuizWeb_TrioForce.Repositories.Implementations
{
    public class QuestionSetRepository : IQuestionSetRepository
    {
        private readonly AppDbContext _context;

        public QuestionSetRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddQuestionSetAsync(QuestionSet questionSet)
        {
            await _context.QuestionSets.AddAsync(questionSet);
            //await _context.SaveChangesAsync(); disable because using UoW
        }

        public void DeleteQuestionSet(QuestionSet questionSet)
        {
                _context.QuestionSets.Remove(questionSet);
                //await _context.SaveChangesAsync(); disable because using UoW
        }

        public async Task DeleteRelationalDataForQuestionSetAsync(int id)
        {
            await _context.AnsweredQuestions.Where(x => x.QSetId == id).ExecuteDeleteAsync();
            await _context.ProgressQuestionSets.Where(x => x.QSetId == id).ExecuteDeleteAsync();
            
            var matchIds = _context.DuelMatches.Where(x => x.QSetId == id).Select(x => x.MatchId);
            await _context.DuelAnswers.Where(x => matchIds.Contains(x.MatchId)).ExecuteDeleteAsync();
            await _context.DuelMatches.Where(x => x.QSetId == id).ExecuteDeleteAsync();
            
            var questionIds = _context.Questions.Where(x => x.QSetId == id).Select(x => x.QuestionId);
            await _context.MarkedQuestions.Where(x => questionIds.Contains(x.QuestionId)).ExecuteDeleteAsync();
        }

        public async Task<List<QuestionSet>> GetAllCreatedQuestionSetsByUsernameAsync(string username)
        {
            return await _context.QuestionSets.AsNoTracking().Include(qs => qs.Category).Include(qs => qs.Level).Where(qs => qs.AuthorName == username).ToListAsync();
        }

        public async Task<QuestionSet?> GetQuestionSetByIdAsync(int id)
        {
            return await _context.QuestionSets
                .AsNoTracking()
                //.AsSplitQuery()
                .Include(qs => qs.Category)
                .Include(qs => qs.Level)
                .Include(qs => qs.Questions)
                    .ThenInclude(q => q.Answers)
                .Where(qs => qs.QSetId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<QuestionSet?> GetQuestionSetRandomByNewGuidAsync()
        {
            return await _context.QuestionSets
                .AsNoTracking()
                //.AsSplitQuery()
                .Include(qs => qs.Category)
                .Include(qs => qs.Level)
                .Include(qs => qs.Questions)
                    .ThenInclude(q => q.Answers)
                .OrderBy(q => EF.Functions.Random()).FirstOrDefaultAsync();
        }

        public async Task<QuestionSet?> GetQuestionSetRandomByIdCateAndIdLevel(int idCate, int idLevel)
        {
            var count = await _context.QuestionSets.CountAsync(qs => qs.CategoryId == idCate && qs.LevelId == idLevel);
            if (count == 0)
            {
                return null;
            }

            var rand = new Random();
            var randIndex = rand.Next(count);

            return await _context.QuestionSets
                .AsNoTracking()
                .AsSplitQuery()
                .Include(qs => qs.Category)
                .Include(qs => qs.Level)
                .Include(qs => qs.Questions)
                .ThenInclude(q => q.Answers)
                .Where(qs => qs.CategoryId == idCate && qs.LevelId == idLevel)
                .Skip(randIndex)
                .FirstOrDefaultAsync();
        }

        public void UpdateQuestionSet(QuestionSet questionSet)
        {
            _context.QuestionSets.Update(questionSet);
            //await _context.SaveChangesAsync(); disable because using UoW
        }

        public async Task<List<CorrectAnswerDTO>>GetCorrectAnswerSetByIdAsync(int id)
        {
            return await _context.Questions
                .AsNoTracking()
                .Where(q => q.QSetId == id)
                .Select(q => new CorrectAnswerDTO
                {
                    QuestionId = q.QuestionId,
                    CorrectAnswerIds = q.Answers
                        .Where(a => a.IsCorrect)
                        .Select(a => a.AnswerId)
                        .ToHashSet()
                }).ToListAsync();
        }
    }
}
