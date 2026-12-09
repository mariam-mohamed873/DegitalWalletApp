using DegitalWallet.Application.Models;
using DegitalWallet.Application.UseCases.RecieveMoney;
using Microsoft.AspNetCore.Mvc;

namespace DegitalWalletApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class WebhookController : Controller
    {
        private readonly IAddTranasactionsCommand _addTranasactionsCommand;

        public WebhookController(IAddTranasactionsCommand addTranasactionsCommand)
        {
            _addTranasactionsCommand = addTranasactionsCommand;
        }
        [HttpPost]
        public async Task<ActionResult> AddTranasactions([FromBody] WebhookTransactionModel model)
        {
           await _addTranasactionsCommand.ExecuteAsync(model);
            return Ok();
        }
    }
}
