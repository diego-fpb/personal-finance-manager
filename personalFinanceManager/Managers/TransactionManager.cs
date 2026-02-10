using personalFinanceManager.Context;
using personalFinanceManager.DTO_S;
using personalFinanceManager.Entities;


namespace personalFinanceManager.Managers
{
    public class TransactionManager(AppDbContext _dbContext)
    {
        public int New(TransactionDTO modelDTO)
        {
            if (string.IsNullOrEmpty(modelDTO.Date))
                throw new ArgumentException("Date cannot be null or empty", nameof(modelDTO.Date));

            DateOnly parsedDate;
            if (!DateOnly.TryParse(modelDTO.Date, out parsedDate))
            {
                throw new ArgumentException($"Invalid date format: {modelDTO.Date}", nameof(modelDTO.Date));
            }

            var entity = new Transaction
            {
                Date = parsedDate,
                TotalAmount = modelDTO.TotalAmount,
                Comment = modelDTO.Comment ?? string.Empty,
                ServiceId = modelDTO.ServiceId,
                UserId = modelDTO.UserId
            };

            _dbContext.Transaction.Add(entity);
            var affected_rows = _dbContext.SaveChanges();
            return affected_rows;
        }

        public List<HistoryDTO> GetHistory(DateOnly startDate, DateOnly EndDate, int UserId)
        {
            var list = _dbContext.Transaction
                .Where(item =>
                    item.UserId == UserId &&
                    item.Date >= startDate &&
                    item.Date <= EndDate
                )
                .Select(item => new HistoryDTO
                {
                    Date = item.Date.ToString("dd/MM/yyyy"),
                    Month = item.Date.ToString("MMMM"),
                    TypeService = item.Service.Type,
                    Service = item.Service.ServiceName,
                    TotalAmount = item.TotalAmount.ToString("C")
                }).ToList();
            return list;
        }
    }
}
