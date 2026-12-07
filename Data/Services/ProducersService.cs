using eTickets.Data.Base;
using eTickets.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eTickets.Data.Services
{
    public class ProducersService:EntityBaseRepository<Producer>, IProducersService
    {
        private readonly AppDbContext _context;
        public ProducersService(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Producer> GetProducerByIdAsync(int id)
        {
            var producerDetails = await _context.Producers
                .FirstOrDefaultAsync(n => n.Id == id);

            return producerDetails;
        }
    }
}
