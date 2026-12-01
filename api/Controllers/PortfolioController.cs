using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Extension;
using api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Microsoft.AspNetCore.Components.Route("api/[controller]") ]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<api.Models.AppUser> _userManager;
        private readonly IStockRepository _stockRepository;
        private readonly IPortfolioRepository _portfolioRepository;
        public PortfolioController(UserManager<api.Models.AppUser> userManager, IStockRepository stockRepository, IPortfolioRepository portfolioRepository)
        {
            _userManager = userManager;
            _stockRepository = stockRepository;
            _portfolioRepository = portfolioRepository;
        }
     
        
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserPortfolio()
        {
            var userName = User.GetUserName();
            var user = await _userManager.FindByNameAsync(userName);
            var portfolio = await _portfolioRepository.GetUserPortfolio(user);
            return Ok(portfolio);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddPortfolio(string symbol)
        {
            var userName = User.GetUserName();
            var user = await _userManager.FindByNameAsync(userName);
            var stock = await _stockRepository.GetStocksBySymbolAsync(symbol);
            if (stock == null)
            {
                return NotFound($"Stock with symbol {symbol} not found.");
            }
            var portfolio = new api.Models.Portfolio
            {
                AppUserId = user.Id,
                StockId = stock.Id
            };
            var userPortfolio = await _portfolioRepository.GetUserPortfolio(user);

            if(userPortfolio.Any(e => e.Symbol.ToLower() == symbol.ToLower()))
            {
                return BadRequest($"Stock with symbol {symbol} is already in the user's portfolio.");
            }
            var createdPortfolio =  new api.Models.Portfolio
            {
                AppUserId = user.Id,
                StockId = stock.Id
            };
            await _portfolioRepository.CreatePortfolio(createdPortfolio);
            if (createdPortfolio == null)
            {
                return StatusCode(500, "Failed to create portfolio.");
            }
            else
            {
                return Created();
                
            }
        }
        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeletePortfolio(string symbol)
        {
            var userName = User.GetUserName();
            var user = await _userManager.FindByNameAsync(userName); 
            if (user == null)
            {
                return NotFound("User not found.");
            }
            var userPortfolio = await _portfolioRepository.GetUserPortfolio(user);
            var portfolioToDelete = userPortfolio.Where(p => p.Symbol.ToLower() == symbol.ToLower());
            if (portfolioToDelete.Count()==1)
            {
                await _portfolioRepository.DeletePortfolio(user, symbol);
                return Ok($"Stock with symbol {symbol} has been removed from the user's portfolio.");
            }
            else
            {
                return NotFound($"Stock with symbol {symbol} not found in the user's portfolio.");
            }
        }

        
    }
}