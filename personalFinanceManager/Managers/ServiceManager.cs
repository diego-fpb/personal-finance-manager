using Microsoft.EntityFrameworkCore;
using personalFinanceManager.Context;
using personalFinanceManager.Entities;
using personalFinanceManager.Models;

namespace personalFinanceManager.Managers
{
    public class ServiceManager(AppDbContext _dbContext)
    {
        public List<ServiceVM> GetAll(int userId)
        {
            var list = _dbContext.Service
                .Where(item=>item.UserId==userId)
                .Select(item=>new ServiceVM
                {
                    ServiceId=item.ServiceId,
                    UserId=item.UserId,
                    ServiceName=item.ServiceName,
                    Type=item.Type
                })
                .ToList();
                
            return list;
        }

        public int New(ServiceVM viewModel)
        {
            var entity = new Service
            {
                ServiceName = viewModel.ServiceName,
                Type = viewModel.Type,
                UserId = viewModel.UserId
            };

            _dbContext.Service.Add(entity);
            var affected_rows = _dbContext.SaveChanges();
            return affected_rows;
        }

        public ServiceVM GetById(int id)
        {
            var entity = _dbContext.Service.Find(id);

            var model = new ServiceVM
            {
                ServiceId = id,
                ServiceName = entity.ServiceName,
                Type = entity.Type
            };
            return model;
        }

        public int Edit(ServiceVM model)
        {
            var entity = _dbContext.Service.Find(model.ServiceId);
            entity.ServiceName = model.ServiceName;
            entity.Type = model.Type;

            _dbContext.Service.Update(entity);
            var affected_rows = _dbContext.SaveChanges();
            return affected_rows;
        }

        public int Delete(int id)
        {
            var entity = _dbContext.Service.Find(id);
            _dbContext.Service.Remove(entity);
            var affected_rows = _dbContext.SaveChanges();
            return affected_rows;
        }   

        public List<ServiceVM> GetByType(int userId, string type)
        {
            var list = _dbContext.Service
                .Where(item => 
                item.UserId == userId &&
                    item.Type == type)
                .Select(item => new ServiceVM
                {
                    ServiceId = item.ServiceId,
                    ServiceName = item.ServiceName,
                }).ToList();
            return list;
        }
    }
}
