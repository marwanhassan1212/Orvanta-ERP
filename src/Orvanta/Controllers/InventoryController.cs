
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Inventory;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin,Manager,Accountant,WarehouseEmployee")]
    public class InventoryController : Controller
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET: Inventory
        public async Task<IActionResult> Index(InventoryStockFilterViewModel filter)
        {
            var result = await _inventoryService.GetStocksAsync(filter);

            return View(result);
        }

        // GET: Inventory/StockDetails/5
        public async Task<IActionResult> StockDetails(int id)
        {
            if (id <= 0)
                return BadRequest();

            var stock = await _inventoryService.GetStockDetailsAsync(id);

            if (stock == null)
                return NotFound();

            return View(stock);
        }

        // GET: Inventory/Transactions
        public async Task<IActionResult> Transactions(
            InventoryTransactionFilterViewModel filter)
        {
            var result = await _inventoryService.GetTransactionsAsync(filter);

            return View(result);
        }

        // GET: Inventory/TransactionDetails/5
        public async Task<IActionResult> TransactionDetails(int id)
        {
            if (id <= 0)
                return BadRequest();

            var transaction =
                await _inventoryService.GetTransactionDetailsAsync(id);

            if (transaction == null)
                return NotFound();

            return View(transaction);
        }
    }
}
