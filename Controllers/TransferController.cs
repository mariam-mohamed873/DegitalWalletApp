using DegitalWallet.Application.Models;
using DegitalWallet.Application.UseCases.SendMoney;
using Microsoft.AspNetCore.Mvc;

namespace DegitalWalletApp.API.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("api/[controller]/[action]")]
    public class TransferController : Controller
    {
        private readonly ICreateTransferTransactionCommand _createTransferTransactionCommand;

        public TransferController(ICreateTransferTransactionCommand createTransferTransactionCommand)
        {
            _createTransferTransactionCommand = createTransferTransactionCommand;
        }
        [HttpPost("transfer-request")]
        public async Task<ActionResult> Create([FromBody] CreateTransferTransactionModel model)
        {
           var result = await _createTransferTransactionCommand.ExecuteAsync(model);
            return Content(result.OuterXml, "application/xml");
        }
    }
}
