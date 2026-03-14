using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DelightAppartment.Core.Models;
using DelightAppartment.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace DelightAppartment.Infrastructure.Repositories
{
    public class RequestRepository : IRequestService
    {
        private readonly AppDbContext _context;

        public RequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ApartmentRequest> CreateRequest(ApartmentRequest request)
        {
            _context.ApartmentRequests.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<ApartmentRequest> GetRequestById(int id)
        {
            return await _context.ApartmentRequests.FindAsync(id);
        }

        public async Task<IEnumerable<ApartmentRequest>> GetAllRequests()
        {
            return await _context.ApartmentRequests.ToListAsync();
        }

        public async Task<ApartmentRequest> UpdateRequest(ApartmentRequest request)
        {
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task DeleteRequest(int id)
        {
            var request = await _context.ApartmentRequests.FindAsync(id);
            if (request != null)
            {
                _context.ApartmentRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
        }
    }
}