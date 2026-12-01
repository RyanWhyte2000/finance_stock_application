using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Stock;
using api.helpers;
using api.Models;

namespace api.Interfaces
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync(QueryObject queryObject);
        Task<Stock?> GetByIdAsync(int id);
        Task<Stock> CreateAsync(Stock stock);
        Task<Stock?> UpdateAsync(int id , UpdateStockRequestDto updateStockRequest);
        Task<Stock> DeleteAsync(Stock stock);

        Task<bool> StockExistsAsync(int id);

        Task<Stock?> GetStocksBySymbolAsync(string symbol);

    }
}