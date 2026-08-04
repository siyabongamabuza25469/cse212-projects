using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TakingTurns;

namespace TakingTurns.Tests
{
    [TestClass]
    public class TakingTurnsQueueTests
    {
        private TakingTurnsQueue _queue;

        [TestInitialize]
        public void Setup()
        {
            _queue = new TakingTurnsQueue();
        }

        [TestMethod]
        public void AddPerson_IncreasesLength()
        {
            _queue.AddPerson("Alice", 3);
            Assert.AreEqual(1, _queue.Length);
        }

        [TestMethod]
        public void GetNextPerson_ReturnsPersonAndDecrementsTurns()
        {
            _queue.AddPerson("Bob", 2);

            var first = _queue.GetNextPerson();
            Assert.AreEqual("Bob", first.Name);
            Assert.AreEqual(2, first.Turns);  // Turns start at 2 on first retrieval?

            var second = _queue.GetNextPerson();
            Assert.AreEqual("Bob", second.Name);
            Assert.AreEqual(1, second.Turns);

            // After turns go to 0, the person should be removed from the queue
            var third = _queue.GetNextPerson();
            Assert.AreEqual("Bob", third.Name);
            Assert.AreEqual(0, third.Turns);

            // Now queue length should be zero, since Bob's turns reached 0
            Assert.AreEqual(0, _queue.Length);
        }

        [TestMethod]
        public void PersonWithInfiniteTurns_IsAlwaysReEnqueued()
        {
            // Adding person with 0 turns means infinite turns
            _queue.AddPerson("Charlie", 0);

            for (int i = 0; i < 5; i++)
            {
                var person = _queue.GetNextPerson();
                Assert.AreEqual("Charlie", person.Name);
                Assert.IsTrue(person.Turns <= 0);  // Infinite turns stays 0 or negative
                Assert.AreEqual(1, _queue.Length);  // Person never removed
            }
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void GetNextPerson_ThrowsExceptionWhenQueueIsEmpty()
        {
            _queue.GetNextPerson(); // Should throw because queue is empty
        }
    }
}