using System;
using Volo.Abp.Domain.Entities;

namespace AbpSolution1
{
    public class TestAggregate : AggregateRoot<Guid>
    {
        public string Name { get; set; }
    }
}
