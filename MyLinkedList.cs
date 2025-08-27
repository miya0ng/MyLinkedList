using System.Collections;
using System.Collections.Generic;

public class MyLinkedList<T> : ICollection<T>
{

    public MyLinkedListNode<T> First { get; set; }
    private MyLinkedListNode<T> last;
    public MyLinkedListNode<T> Last
    {
        get { return last; }
        private set
        {
            last = value;
            if (last != null)
                last.Next = null;
        }
    }

    private int count = 0;
    public int Count => count;
    public bool IsReadOnly => false;


    public void Add(T item)
    {
        var newNode = new MyLinkedListNode<T>(item);

        if (item == null) return;
        if (Count == 0)
        {
            Last = First = newNode;
        }
        else
        {
            Last = newNode;
            Last.Previous = Last;
        }
        count++;
    }

    public void Clear()
    {
        var current = First;
        while (current != null)
        {
            First.Next = null;
            count--;
        }
    }

    public bool Contains(T item)
    {
        var current = First;
        while (current != null)
        {
            if (current.Equals(item)) //EqualityComparer<T>
            {
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    public void CopyTo(T[] array, int arrayIndex)
    {
        this.CopyTo(array, arrayIndex);
    }

    public IEnumerator<T> GetEnumerator()
    {
        var current = First;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    public bool Remove(T item)
    {

        return false;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void AddFirst(T item)
    {
        //  (B) - C 
        // ㅁ - (B) - C 
        // A - B - C

        var newNode = new MyLinkedListNode<T>(item);

        First.Previous = newNode;
        First = newNode;
        First.Previous = null;
        count++;
    }
    public void AddLast(T item)
    {
        if (item == null) return;
        var newNode = new MyLinkedListNode<T>(item);
        //Last.Next = newNode;
        //newNode.Previous = Last;
        //Last = newNode;
        //newNode.Next = null;

        newNode.Next = null;
        Last = newNode;
        Last.Previous = Last;
        count++;
    }

    //public MyLinkedListNode<T> AddBefore(MyLinkedListNode<T> target, MyLinkedListNode<T> item)
    //{
    //    return new MyLinkedListNode<T>(item);
    //}
    public MyLinkedListNode<T> AddBefore(MyLinkedListNode<T> target, T item)
    {
        var current = First.Next;
        var newNode = new MyLinkedListNode<T>(item);
        while (current != null)
        {
            if (current == target)
            {
                var temp = target.Previous;
                target.Previous = newNode;
                target.Previous.Next = target;
                newNode.Previous = temp;
            }
            current = current.Next;
        }
        count++;
        return newNode;
    }
    //public LinkedListNode<T> AddAfter(MyLinkedListNode<T>target, MyLinkedListNode<T>item)
    //{
    //    return new MyLinkedListNode<T>(item);
    //}
    public MyLinkedListNode<T> AddAfter(MyLinkedListNode<T> target, T item)
    {
        var current = First.Next;
        var newNode = new MyLinkedListNode<T>(item);
        while (current != null)
        {
            if (current == target)
            {
                var temp = target.Next;
                target.Next = newNode;
                target.Next.Previous = target;
                newNode.Next = temp;
            }
            current = current.Next;
        }
        count++;
        return newNode;
    }
    public void RemoveFirst()
    {
        First = First.Next;
        First.Previous = null;
    }
    public void RemoveLast()
    {
        Last = Last.Previous;
        Last.Next = null;
    }
    public MyLinkedListNode<T> Find(T item)
    {
        int i = Count;
        var current = First;
        while (current != null)
        {
            current = current.Next;
            if (EqualityComparer<T>.Default.Equals(Last.Previous.Value, item))
            {
                return Last.Previous;
            }
            i--;
        }
        return null;
    }
    public MyLinkedListNode<T> FindLast(T item)
    {
        int i = Count;
        var current = Last;
        while (current != null)
        { 
            current = current.Previous;
            if (EqualityComparer<T>.Default.Equals(Last.Previous.Value, item))
            {
                return Last.Previous;
            }
        }
        return null;
    }

    // ICollection<T> 구현 및 추가 메서드들...
}