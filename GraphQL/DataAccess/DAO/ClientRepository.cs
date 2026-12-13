using GraphQL.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.DataAccess.DAO
{
    public class ClientRepository
    {
        private readonly TransportDbContext _context;

        public ClientRepository(TransportDbContext context)
        {
            _context = context;
        }

        public List<Client> GetAll()
        {
            return _context.Clients.AsNoTracking()
                .OrderBy(c => c.FullName)
                .ToList();
        }

        public async Task<Client?> GetByIdAsync(long id)
        {
            return await _context.Clients.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Client> CreateAsync(Client client)
        {
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task<Client?> DeleteAsync(long id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return null;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return client;
        }
    }
}
