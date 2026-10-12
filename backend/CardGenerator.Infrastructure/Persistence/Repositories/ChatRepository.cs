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

    public async Task AddAsync(Chat chat, CancellationToken cancellationToken = default)
    {
        await _context.Chats.AddAsync(chat, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
