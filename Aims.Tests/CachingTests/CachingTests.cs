namespace Aims.Tests.CachingTests
{
    #region References

    using System;
    using System.Data.Entity;
    using System.Linq;
    using Core;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Models;

    #endregion

    [TestClass]
    public class CachingTests
    {
        private IEntityRepository<Data> dataRepository;

        [TestMethod]
        public void SingleItemCaching()
        {
            Setup();
            var id = Guid.NewGuid();
            dataRepository.Add(new Data {Id = id, Item = "item1"}, true);
            var item = dataRepository.GetById(id);
            Assert.AreEqual(item.Id, id);
        }

        [TestMethod]
        public void MultipleItemsCaching()
        {
            Setup();
            var id = Guid.NewGuid();
            dataRepository.Add(new Data { Id = id, Item = "item1" }, true);
            dataRepository.Save();
            var datii = dataRepository.GetAll(true);

            var item = dataRepository.GetSingle(id);
            Assert.AreEqual(item.Id, id);
        }

        [TestMethod]
        public void MultipleItemsCachingLists()
        {
            Setup();
            var id = Guid.NewGuid();
            dataRepository.Add(new Data { Id = id, Item = "item1" }, true);
            dataRepository.Save();
            var datii1 = dataRepository.GetAll(true);
            var datii2 = dataRepository.GetAll(true);

            Assert.AreEqual(datii1.Count(), datii2.Count());
        }

        [TestMethod]
        public void SingleItemUsingGetByIdCaching()
        {
            Setup();
            var id = Guid.Parse("b44f98aa-6625-488d-8384-a7fe0643bd6e");
            dataRepository.Add(new Data { Id = id, Item = "item1" }, true);

            var datii = dataRepository.GetAll(true);

            var item = dataRepository.GetById(id);
            Assert.AreEqual(item.Id, id);
        }

        [TestMethod]
        public void SingleItemUsingGetByIdCachingManyTimes()
        {
            Setup();
            var id = Guid.Parse("b44f98aa-6625-488d-8384-a7fe0643bd6e");
            dataRepository.Add(new Data { Id = id, Item = "item1" }, true);
            var datii = dataRepository.GetAll(true);

            var item1 = dataRepository.GetById(id);
            var item2 = dataRepository.GetById(id);
            var item3 = dataRepository.GetById(id);
            var item4 = dataRepository.GetById(id);
            var item5 = dataRepository.GetById(id);
            var item6 = dataRepository.GetById(id);
            var item7 = dataRepository.GetById(id);
            var item8 = dataRepository.GetById(id);
            Assert.AreEqual(item1.Id, id);
        }

        [TestMethod]
        public void SingleItemUsingFirst()
        {
            Setup();
            var id = Guid.Parse("b44f98aa-6625-488d-8384-a7fe0643bd6e");
            var item = dataRepository.GetAll().First();

            var item1 = dataRepository.GetById(item.Id);

            var item2 = dataRepository.GetById(id);
            Assert.AreEqual(item1.Id, item.Id);
        }

        [TestMethod]
        public void SingleItemInvalidation()
        {
            Setup();
            var item0 = dataRepository.GetAll().First();
            var item = dataRepository.GetAll().ToList().Last();

            var item1 = dataRepository.GetById(item.Id);
            var item2 = dataRepository.GetById(item0.Id);
            Assert.AreEqual(item1.Id, item.Id);
        }

        [TestMethod]
        public void MultipleItemsCachingWithoutSaving()
        {
            Setup();
            var id1 = Guid.NewGuid();
            var id2 = Guid.NewGuid();
            var id3 = Guid.NewGuid();
            var id4 = Guid.NewGuid();

            dataRepository.Add(new Data { Id = id1, Item = "item1" }, true);
            dataRepository.Add(new Data { Id = id2, Item = "item1" }, true);
            dataRepository.Add(new Data { Id = id3, Item = "item1" }, true);
            dataRepository.Add(new Data { Id = id4, Item = "item1" }, true);

            Assert.IsTrue(dataRepository.GetAll(true).Any(i => i.Id == id1));
            Assert.IsTrue(dataRepository.GetAll(true).Any(i => i.Id == id2));
            Assert.IsTrue(dataRepository.GetAll(true).Any(i => i.Id == id3));
            Assert.IsTrue(dataRepository.GetAll(true).Any(i => i.Id == id4));
        }

        [TestMethod]
        public void SingleItemInvalidationDeletion()
        {
            Setup();
            dataRepository.Database.ExecuteSqlCommand(TransactionalBehavior.EnsureTransaction, "DELETE FROM Data");
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Add(new Data {Id = Guid.NewGuid(), Item = "item1"}, true);
            dataRepository.Save();

            var item = dataRepository.GetAll().ToList().Last();
            dataRepository.Delete(item);
            dataRepository.Save();

            var data1 = dataRepository.GetAll(true);
            var data2 = dataRepository.GetAll();
            Assert.AreEqual(data1.Count(), data2.Count());
        }


        [TestMethod]
        public void MultipleItemsLife()
        {
            Setup();
            dataRepository.Database.ExecuteSqlCommand(TransactionalBehavior.EnsureTransaction, "DELETE FROM Data");
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Save();
            var data1 = dataRepository.GetAll(true);
            var data2 = dataRepository.GetAll();

            Assert.AreEqual(data1.Count(), data2.Count());
        }

        [TestMethod]
        public void SingleItemEdit()
        {
            Setup();
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            var id = Guid.Parse("b44f98aa-6625-488d-8384-a7fe0643bd6e");
            var item = dataRepository.GetAll().First();
            dataRepository.Add(item);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);

            item.Item = "ABCDEFG";
            dataRepository.Edit(item, data => item.Id == id);

            var item1 = dataRepository.GetById(item.Id);
            Assert.AreEqual(item1.Item, item.Item);
        }

        [TestMethod]
        public void SingleItemDelete()
        {
            Setup();
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            var id = Guid.Parse("b44f98aa-6625-488d-8384-a7fe0643bd6e");
            var item = new Data {Id = id, Item = "item1"};
            dataRepository.Add(item);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);
            dataRepository.Add(new Data { Id = Guid.NewGuid(), Item = "item1" }, true);

            dataRepository.Delete(item);
            var item2 = dataRepository.GetAll().FirstOrDefault(i => i.Id == id);

            Assert.IsNull(item2);
        }


        private void Setup()
        {
            dataRepository = new EntityRepository<Data>(new DataContext(), new InMemoryCacheClient());
        }
    }

    internal class Data : IEntity
    {
        public Guid Id { get; set; }
        public string Item { get; set; }
    }

    internal class DataContext : DbContext
    {

        public DataContext()
            : base("AimsTest")
        {
        }

        public DbSet<Data> Datii { get; set; }
    }
}