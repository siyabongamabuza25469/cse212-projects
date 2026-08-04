using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TakingTurns;

namespace TakingTurns.Tests
{
    [TestClass]
    public class PriorityQueue_Tests
    {
        private PersonQueue _queue;

        [TestInitialize]
        public void Setup()
        {
            _queue = new PersonQueue();
        }

        [TestMethod]
        public void AddPerson_IncreasesLength()
        {
            _queue.AddPerson("Alice", 2, priority: 5);
            Assert.AreEqual(1, _queue.Length);
        }

        [TestMethod]
        public void GetNextPerson_ReturnsHighestPriorityPersonFirst()
        {
            _queue.AddPerson("LowPriority", 1, priority: 10);
            _queue.AddPerson("HighPriority", 1, priority: 1);

            // First returned person should be HighPriority
            var p1 = _queue.GetNextPerson();
            Assert.AreEqual("HighPriority", p1.Name);

            // Second should be LowPriority
            var p2 = _queue.GetNextPerson();
            Assert.AreEqual("LowPriority", p2.Name);
        }

        [TestMethod]
        public void GetNextPerson_DecrementsTurnsAndRemovesPersonAtZero()
        {
            _queue.AddPerson("Bob", 2, priority: 1);

            var first = _queue.GetNextPerson();
            Assert.AreEqual("Bob", first.Name);
            Assert.AreEqual(2, first.Turns);

            var second = _queue.GetNextPerson();
            Assert.AreEqual("Bob", second.Name);
            Assert.AreEqual(1, second.Turns);

            var third = _queue.GetNextPerson();
            Assert.AreEqual("Bob", third.Name);
            Assert.AreEqual(0, third.Turns);

            Assert.AreEqual(0, _queue.Length);
        }

        [TestMethod]
        public void PersonWithInfiniteTurns_RemainsInQueueIndefinitely()
        {
            // Here turns = 0 means infinite turns
            _queue.AddPerson("Infinite", 0, priority: 1);

            // Call GetNextPerson multiple times, ensure person stays
            for (int i = 0; i < 10; i++)
            {
                var p = _queue.GetNextPerson();
                Assert.AreEqual("Infinite", p.Name);
                Assert.AreEqual(0, p.Turns); // Turn count remains 0
                Assert.AreEqual(1, _queue.Length); // Person still in queue
            }
        }
    }
}