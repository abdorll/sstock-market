using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StockMarketSocial.Data;
using StockMarketSocial.Dtos.Stocks;
using StockMarketSocial.Interfaces;
using StockMarketSocial.Models;

namespace StockMarketSocial.Repository
{
    public class StockRepository : IStockRepository
    {


        private readonly ApplicationDBContext _context;
        public StockRepository(ApplicationDBContext dBContext)
        {
            _context = dBContext;
        }
        public Task<List<Stock>> GetAllAsync()
        {
            return _context.Stocks.ToListAsync();
        }

        Task<Stock> IStockRepository.CreateAsync(Stock stockModel)
        {
            throw new NotImplementedException();
        }

        Task<Stock?> IStockRepository.DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        Task<Stock?> IStockRepository.GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        Task<Stock?> IStockRepository.UpdateAsync(int id, UpdateStockDto stockDto)
        {
            throw new NotImplementedException();
        }
    }
}