using AbpSolution1.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace AbpSolution1
{
    public interface  ITest
    {
        Task TestInsert();
        
    }
    /// <summary>
    /// this could be internal service in libraries that inject DbContext directly and rely on save changes async from higher level services
    /// </summary>
    public class Test : ITest, IScopedDependency
    {
        readonly AbpSolution1DbContext _dbContext;

        public Test(AbpSolution1DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task TestInsert()
        {
            var missingTest = new TestAggregate
            {
                Name = "Test Name"
            };

            _dbContext.Tests.Add(missingTest);
            return Task.CompletedTask;

        }
    }
    public class TestApplicationService : ApplicationService
    {
        readonly ITest _test;
        readonly IRepository<TestAggregate, Guid> _testRepository;

        public TestApplicationService(ITest test, IRepository<TestAggregate, Guid> testRepository)
        {
            _test = test;
            _testRepository = testRepository;
        }

        public async Task TestInsert()
        {
            var missingTest = new TestAggregate
            {
                Name = "Test Name from Application Service"
            };
            await _testRepository.InsertAsync(missingTest);
            await _test.TestInsert();
        }
    }
}
