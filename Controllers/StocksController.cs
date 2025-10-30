using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockMarketSocial.Data;
using StockMarketSocial.Dtos.Stocks;
using StockMarketSocial.Interfaces;
using StockMarketSocial.Mappers;
using StockMarketSocial.Models;

namespace StockMarketSocial.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StocksController : ControllerBase
    {

        private readonly ApplicationDBContext _context;
        private readonly IStockRepository _stockRepo;
        public StocksController(ApplicationDBContext context, IStockRepository stockRepo)
        {
            _context = context;
            _stockRepo = stockRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var Stocks = await _stockRepo.GetAllAsync();
            var _stock = Stocks.Select(s => s.ToStockDto()).ToList();

            return Ok(_stock);
        }

        [HttpGet()]
        [Route("{id}")]
        public async Task<IActionResult>  GetById([FromRoute] int id)
        {
            var Stock = await _context.Stocks.FindAsync(id);

            if (Stock == null)
            {
                return NotFound();
            }
            return Ok(Stock.ToStockDto());
        }

        [HttpPost]
        public async Task<IActionResult> CreateStock([FromBody] CreateStockDto stock)
        {
            var data = stock.ToStockFromCreateStockDto();
            await _context.Stocks.AddAsync(data);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = data.Id }, data.ToStockDto());
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateStock([FromRoute] int id, [FromBody] UpdateStockDto stock)
        {
            var _stock = await _context.Stocks.FirstOrDefaultAsync(e => e.Id == id);

            if (_stock == null)
            {
                return NotFound();
            }
            _stock.Symbol = stock.Symbol;
            _stock.CompanyName = stock.CompanyName;
            _stock.Dividend = stock.Dividend;
            _stock.Industry = stock.Industry;
            _stock.MarketCap = stock.MarketCap;
            _stock.Purchase = stock.Purchase;
            _stock.LastDiv = stock.LastDiv;
            await _context.SaveChangesAsync();

            return Ok(_stock.ToStockDto());
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteStock([FromRoute] int id)
        {
            var _stock = await _context.Stocks.FirstOrDefaultAsync(e => e.Id == id);
            if (_stock == null)
            {
                return NotFound();
            }
            _context.Stocks.Remove(_stock);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}