using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using personalFinanceManager.DTO_S;
using personalFinanceManager.Managers;
using System.Security.Claims;

namespace personalFinanceManager.Controllers
{
    [Authorize]
    public class TransactionController
        (
        ServiceManager _serviceManager,
        TransactionManager _transactionManager
        ) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ServiceByType(string typeService)
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var services = _serviceManager.GetByType(int.Parse(userId), typeService);
            return Ok(services);
        }

        [HttpGet]
        public IActionResult New()
        {
            return View();
        }

        [HttpPost]
        public IActionResult New([FromBody] TransactionDTO modelDto)
        {
            try
            {
                // Log para debugging
                Console.WriteLine($"Received - ServiceId: {modelDto?.ServiceId}, Date: {modelDto?.Date}, Amount: {modelDto?.TotalAmount}");

                if (modelDto == null)
                {
                    return BadRequest(new { message = "Invalid data received" });
                }

                // Validaciones manuales
                if (modelDto.ServiceId <= 0)
                {
                    return BadRequest(new { message = "Please select a valid service" });
                }

                if (string.IsNullOrEmpty(modelDto.Date))
                {
                    return BadRequest(new { message = "Date is required" });
                }

                if (modelDto.TotalAmount <= 0)
                {
                    return BadRequest(new { message = "Total amount must be greater than 0" });
                }

                var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
                modelDto.UserId = int.Parse(userId);
                var response = _transactionManager.New(modelDto);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "An error occurred: " + ex.Message });
            }
        }

        public IActionResult History()
        {
            return View();
        }

        [HttpGet]
        public IActionResult HistoryTransaction(DateOnly startDate, DateOnly EndDate)
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var list = _transactionManager.GetHistory(startDate, EndDate, int.Parse(userId));
            return Ok(new { data = list });
        }
    }
}
