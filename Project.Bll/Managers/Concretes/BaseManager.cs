using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.Managers.Concretes
{
    public abstract class BaseManager<T,U> : IManager<T,U> where T : class,IDto where U : BaseEntity
    {
        private readonly IRepository<U> _repository;
        protected readonly IMapper _mapper;

        protected BaseManager(IRepository<U> repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task CreateAsync(T entity)
        {
            try
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity), "Oluşturulacak entity null olamaz");

                U domainEntity = _mapper.Map<U>(entity);

                domainEntity.CreatedDate = DateTime.Now;
                domainEntity.Status = Entities.Enums.DataStatus.Inserted;

                await _repository.CreateAsync(domainEntity);
            }
            catch (Exception ex)
            {
                throw new Exception($"Create işlemi sırasında hata oluştu: {ex.Message}");
            }
        }

        public List<T> GetActives()
        {
            try
            {
                List<U> values = _repository.Where(x => x.Status != Entities.Enums.DataStatus.Deleted).ToList();
                return _mapper.Map<List<T>>(values);
            }
            catch (Exception ex)
            {
                throw new Exception($"GetActives işlemi sırasında hata oluştu: {ex.Message}");
            }
        }

        public async Task<List<T>> GetAllAsync()
        {
            try
            {
                List<U> values = await _repository.GetAllAsync();
                return _mapper.Map<List<T>>(values);
            }
            catch (Exception ex)
            {
                throw new Exception($"GetAll işlemi sırasında hata oluştu: {ex.Message}");
            }
        }

        public async Task<T> GetByIdAsync(int id)
        {
            try
            {
                U value = await _repository.GetByIdAsync(id);
                if (value == null)
                    throw new ArgumentException($"{id} id'li veri bulunamadı", nameof(id));

                return _mapper.Map<T>(value);
            }
            catch (Exception ex)
            {
                throw new Exception($"GetById işlemi sırasında hata oluştu: {ex.Message}");
            }
        }

        public List<T> GetPassives()
        {
            try
            {
                List<U> values = _repository.Where(x => x.Status == Entities.Enums.DataStatus.Deleted).ToList();
                return _mapper.Map<List<T>>(values);
            }
            catch (Exception ex)
            {
                throw new Exception($"GetPassives işlemi sırasında hata oluştu: {ex.Message}");
            }
        }

        public List<T> GetUpdateds()
        {
            try
            {
                List<U> values = _repository.Where(x => x.Status == Entities.Enums.DataStatus.Updated).ToList();
                return _mapper.Map<List<T>>(values);
            }
            catch (Exception ex)
            {
                throw new Exception($"GetUpdateds işlemi sırasında hata oluştu: {ex.Message}");
            }
        }

        public async Task<string> HardDeleteAsync(int id)
        {
            try
            {
                U originalValue = await _repository.GetByIdAsync(id);
                if (originalValue == null)
                    throw new ArgumentException($"{id} id'li veri bulunamadı", nameof(id));

                if (originalValue.Status != Entities.Enums.DataStatus.Deleted)
                    throw new InvalidOperationException("Sadece bulunabilen ve pasif veriler silinebilir");

                await _repository.DeleteAsync(originalValue);
                return $"{id} id'li veri silinmiştir";
            }
            catch (Exception ex)
            {
                throw new Exception($"HardDelete işlemi sırasında hata oluştu: {ex.Message}");
            }
        }

        public async Task<string> SoftDeleteAsync(int id)
        {
            try
            {
                U originalValue = await _repository.GetByIdAsync(id);
                if (originalValue == null)
                    throw new ArgumentException($"{id} id'li veri bulunamadı", nameof(id));

                if (originalValue.Status == Entities.Enums.DataStatus.Deleted)
                    throw new InvalidOperationException("Veri zaten pasif durumda");

                originalValue.Status = Entities.Enums.DataStatus.Deleted;
                originalValue.DeletedDate = DateTime.Now;
                await _repository.SaveChangesAsync();
                return $"{id} id'li veri pasife cekilmiştir";
            }
            catch (Exception ex)
            {
                throw new Exception($"SoftDelete işlemi sırasında hata oluştu: {ex.Message}");
            }
        }

        public async Task UpdateAsync(T entity)
        {
            try
            {
                if (entity == null)
                    throw new ArgumentNullException(nameof(entity), "Güncellenecek entity null olamaz");

                U originalValue = await _repository.GetByIdAsync(entity.Id);
                if (originalValue == null)
                    throw new ArgumentException($"{entity.Id} id'li veri bulunamadı", nameof(entity.Id));

                U newValue = _mapper.Map<U>(entity);
                newValue.UpdatedDate = DateTime.Now;
                newValue.Status = Entities.Enums.DataStatus.Updated;
                await _repository.UpdateAsync(originalValue, newValue);
            }
            catch (Exception ex)
            {
                throw new Exception($"Update işlemi sırasında hata oluştu: {ex.Message}");
            }
        }
    }
}
