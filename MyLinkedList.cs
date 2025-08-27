using System.Collections;
using System.Collections.Generic;

public class MyLinkedList<T> : ICollection<T>
{
    public MyLinkedListNode<T> First { get; private set; }
    public MyLinkedListNode<T> Last { get; private set; }

    private int count = 0;
    public int Count => count;
    public bool IsReadOnly => false;


    public void Add(T item)
    {
        Last = new MyLinkedListNode<T>(item);
        count++;
    }

    public void Clear()
    {
        while (Count > 0)
        {
            First.Next = null;
            count--;
        }
    }

    public bool Contains(T item)
    {
        int i = Count;
        while (i > 0)
        {
            if (First.Next.Equals(item)) //EqualityComparer<T>
            {
                return true;
            }
            i--;
        }
        return false;
    }

    public void CopyTo(T[] array, int arrayIndex)
    {
        this.CopyTo(array, arrayIndex);
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < Count; i++)
        {
            yield return First.Next.Value;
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

        First.Next = newNode;
        First = newNode;
        First.Previous = null;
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
        var Next = First.Next;
        var newNode = new MyLinkedListNode<T>(item);
        for (int i = 0; i < count; i++)
        {
            if (Next == target)
            {
                target.Previous.Value = item;
            }
            Next = Next.Next;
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
        return new MyLinkedListNode<T>(item);
    }
    public void RemoveFirst()
    {

    }
    public void RemoveLast()
    {

    }
    public MyLinkedListNode<T> Find(T item)
    {
        return new MyLinkedListNode<T>(item); //수정
    }
    public void FindLast(T item)
    {

    }

    // ICollection<T> 구현 및 추가 메서드들...
}