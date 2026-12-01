using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Interfaces
{
    public interface IPortfolioRepository
    {
        Task<api.Models.Portfolio> GetPortfolioById(int id);
        Task<List<api.Models.Stock>> GetUserPortfolio(AppUser user);

        Task<api.Models.Portfolio> CreatePortfolio(api.Models.Portfolio portfolio);
        Task<api.Models.Portfolio> UpdatePortfolio(int id, api.Models.Portfolio portfolio);
        Task<api.Models.Portfolio> DeletePortfolio(int id); 
        
        Task<List<api.Models.Portfolio>> GetPortfoliosByUserId(string userId);
    }
}