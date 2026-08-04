using System;
using System.Collections.Generic;

namespace TakingTurns
{
    public class PersonQueue
    {
        // Internal class to hold person and priority
        private class PriorityEntry : IComparable<PriorityEntry>
        {
            public Person Person { get; }
            public int Priority { get; }

            public PriorityEntry(Person person, int priority)
            {
                Person = person;
                Priority = priority;
            }

            // Sorting by Priority ascending (lower number = higher priority)
            public int CompareTo(PriorityEntry other)
            {
                if (other == null) return -1;
                return Priority.CompareTo(other.Priority);
            }
        }

        private readonly List<PriorityEntry> _list = new();

        public int Length => _list.Count;

        /// <summary>
        /// Adds a person with a given priority and turns.
        /// Lower integer priority means higher priority.
        /// </summary>
        public void AddPerson(string name, int turns, int priority)
        {
            var person = new Person(name, turns);
            var entry = new PriorityEntry(person, priority);

            // Insert in sorted order (priority ascending)
            int index = _list.BinarySearch(entry);
            if (index < 0) index = ~index; // BinarySearch returns complement if not found
            _list.Insert(index, entry);
        }

        /// <summary>
        /// Returns the next person with highest priority (lowest priority number).
        /// Decrements turns unless infinite (turns <= 0).
        /// Removes person if turns reach zero.
        /// Throws if empty.
        /// </summary>
        public Person GetNextPerson()
        {
            if (_list.Count == 0)
                throw new InvalidOperationException("The queue is empty.");

            var entry = _list[0];
            _list.RemoveAt(0);

            var person = entry.Person;

            // Make copy for returning state before decrement
            var returnPerson = new Person(person.Name, person.Turns);

            if (person.Turns > 0)
            {
                person.Turns--;
            }

            if (person.Turns != 0)
            {
                // Re-insert person maintaining priority order
                var newEntry = new PriorityEntry(person, entry.Priority);
                int index = _list.BinarySearch(newEntry);
                if (index < 0) index = ~index;
                _list.Insert(index, newEntry);
            }

            return returnPerson;
        }
    }
}