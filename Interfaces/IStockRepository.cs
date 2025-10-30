using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockMarketSocial.Dtos.Stocks;
using StockMarketSocial.Models;

namespace StockMarketSocial.Interfaces
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync();
        Task<Stock?> GetByIdAsync(int id);

        Task<Stock> CreateAsync(Stock stockModel);

        Task<Stock?> UpdateAsync(int id, UpdateStockDto stockDto);

        Task<Stock?> DeleteAsync(int id);
    }
}