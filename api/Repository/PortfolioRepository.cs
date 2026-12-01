using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationnDBContext _context;
        public PortfolioRepository(ApplicationnDBContext context)
        {
            _context = context;
        }
        public Task<Portfolio> CreatePortfolio(Portfolio portfolio)
        {
            throw new NotImplementedException();
        }

        public Task<Portfolio> DeletePortfolio(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Portfolio> GetPortfolioById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Portfolio>> GetPortfoliosByUserId(string userId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Stock>> GetUserPortfolio(AppUser user)
        {
           return await _context.Portfolios
                .Where(p => p.AppUserId == user.Id)
                .Select(stock => new Stock
                {
                    Id = stock.Stock.Id,
                    CompanyName = stock.Stock.CompanyName,
                    Symbol = stock.Stock.Symbol,
                    Purchase = stock.Stock.Purchase,
                    LastDiv = stock.Stock.LastDiv,
                    Industry = stock.Stock.Industry,
                    MarketCap = stock.Stock.MarketCap

                }).ToListAsync();
        }

        public Task<Portfolio> UpdatePortfolio(int id, Portfolio portfolio)
        {
            throw new NotImplementedException();
        }
    }
}