using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls.Primitives;
using PlaylistDoubleLinkedList.Models;

namespace PlaylistDoubleLinkedList.Models
{
    public class DoublyLinkedList
    {
        public class DoublyNode
        {
            public Track Data { get; set; }
            public DoublyNode? Next { get; set; }
            public DoublyNode? Prev { get; set; }

            public DoublyNode(Track data)
            {
                Data = data;
            }
        }

        public DoublyNode? Head { get; private set; }
        public DoublyNode? Tail { get; private set; }
        public DoublyNode? Current { get; private set; }

        public void Add(Track track)
        {
            var node = new DoublyNode(track);
            if (Head == null)
            {
                Head = Tail = Current = node;
            }
            else
            {
                Tail!.Next = node;
                node.Prev = Tail;
                Tail = node;
            }
        }

        public void RemoveCurrent()
        {
            if (Current == null) return;

            if (Current == Head && Current == Tail)
            {
                Head = Tail = Current = null;
            }
            else if (Current == Head)
            {
                Head = Head.Next;
                Head!.Prev = null;
                Current = Head;
            }
            else if (Current == Tail)
            {
                Tail = Tail.Prev;
                Tail!.Next = null;
                Current = Tail;
            }
            else
            {
                Current.Prev!.Next = Current.Next;
                Current.Next!.Prev = Current.Prev;
                Current = Current.Next;
            }
        }

        public void Next() => Current = Current?.Next;
        public void Prev() => Current = Current?.Prev;

        public void Shuffle()
        {
            if (Head == null) return;

            var list = new List<Track>();
            var node = Head;
            while (node != null)
            {
                list.Add(node.Data);
                node = node.Next;
            }

            var rand = new Random();
            list = list.OrderBy(_ => rand.Next()).ToList();

            Head = Tail = Current = null;
            foreach (var track in list)
                Add(track);
        }
    }
}