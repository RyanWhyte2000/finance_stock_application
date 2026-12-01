using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Interfaces
{
    public interface IPortfolioRepository
    {
        Task<List<api.Models.Stock>> GetUserPortfolio(AppUser user);

        Task<api.Models.Portfolio> CreatePortfolio(api.Models.Portfolio portfolio);
        Task<api.Models.Portfolio> DeletePortfolio(AppUser user, string symbol); 
        
        Task<List<api.Models.Portfolio>> GetPortfoliosByUserId(string userId);
    }
}