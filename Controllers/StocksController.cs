using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StockMarketSocial.Data;
using StockMarketSocial.Dtos.Stocks;
using StockMarketSocial.Mappers;
using StockMarketSocial.Models;

namespace StockMarketSocial.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StocksController : ControllerBase
    {

        private readonly ApplicationDBContext _context;
        public StocksController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet] //Get All Stocks
        public IActionResult GetAll()
        {
            List<Dtos.StockDto> Stocks = _context.Stocks.ToList().Select(s => s.ToStockDto()).ToList();

            return Ok(Stocks);
        }

        [HttpGet("id")] //Get a Stock By Id
        public IActionResult GetById([FromRoute] int id)
        {
            var Stock = _context.Stocks.Find(id);

            if (Stock == null)
            {
                return NotFound();
            }
            return Ok(Stock.ToStockDto());
        }

        [HttpPost]

        public IActionResult CreateStock([FromBody] CreateStockDto stock)
        {
            var data = stock.ToStockFromCreateStockDto();
            _context.Stocks.Add(data);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = data.Id}, data.ToStockDto());
        }
    }
}