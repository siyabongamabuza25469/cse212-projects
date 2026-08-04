using System;
using System.Collections.Generic;

namespace TakingTurns
{
    public class TakingTurnsQueue
    {
        private readonly Queue<Person> _queue = new();

        public int Length => _queue.Count;

        /// <summary>
        /// Adds a person with a given number of turns.
        /// If turns <= 0, consider it infinite turns.
        /// </summary>
        public void AddPerson(string name, int turns)
        {
            var person = new Person(name, turns);
            _queue.Enqueue(person);
        }

        /// <summary>
        /// Returns the next person in queue.
        /// Decrements their turns if turns is positive.
        /// Removes them from queue if turns reach 0.
        /// Infinite turns (<=0) persons are always re-enqueued.
        /// Throws InvalidOperationException if queue is empty.
        /// </summary>
        public Person GetNextPerson()
        {
            if (_queue.Count == 0)
                throw new InvalidOperationException("The queue is empty.");

            var person = _queue.Dequeue();

            // Return a copy with current turns BEFORE decrementing
            var returnPerson = new Person(person.Name, person.Turns);

            // Decrement turns if positive (finite turns)
            if (person.Turns > 0)
            {
                person.Turns--;
            }

            // Re-enqueue based on turns count
            if (person.Turns != 0)  // zero means no turns left, remove permanently
            {
                _queue.Enqueue(person);
            }

            return returnPerson;
        }
    }
}