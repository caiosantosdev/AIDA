using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Interfaces;
using CardGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CardGenerator.Infrastructure.Persistence.Repositories;

public class ChatRepository : IChatRepository
{
    private readonly AppDbContext _context;

    public ChatRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Chat?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Chats
            .Include(c => c.TicketDrafts)
            .Include(c => c.GrillMeQuestions)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Chat?> GetByIdForOwnerAsync(Guid id, Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await (
            from c in _context.Chats
                .Include(c => c.TicketDrafts)
                .Include(c => c.GrillMeQuestions)
            join p in _context.Projects on c.ProjectId equals p.Id
            where c.Id == id && p.OwnerId == ownerId
            select c
        ).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
    {
        await _context.Chats.AddAsync(chat, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
