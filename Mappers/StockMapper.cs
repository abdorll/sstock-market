using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockMarketSocial.Dtos;
using StockMarketSocial.Dtos.Stocks;
using StockMarketSocial.Models;

namespace StockMarketSocial.Mappers
{
    public static class StockMapper
    {
        public static StockDto ToStockDto(this Stock stock)
        {
            return new StockDto
            {
                Id = stock.Id,
                Symbol = stock.Symbol,
                CompanyName = stock.CompanyName,
                Purchase = stock.Purchase,
                Dividend = stock.Dividend,
                LastDiv = stock.LastDiv,
                Industry = stock.Industry,
                MarketCap = stock.MarketCap
            };
        }

        public static Stock ToStockFromCreateStockDto(this CreateStockDto createStockDto)
        {
            Stock stock = new Stock
            {
                Symbol = createStockDto.Symbol,
                CompanyName = createStockDto.CompanyName,
                Purchase = createStockDto.Purchase,
                Dividend = createStockDto.Dividend,
                LastDiv = createStockDto.LastDiv,
                Industry = createStockDto.Industry,
                MarketCap = createStockDto.MarketCap
            };

            return stock;
        }
    }
}