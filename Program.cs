using System;

public class DynamicContainer<T>
{
    private T[] data;
    private int size;
    private int capacity;

    public DynamicContainer()
    {
        capacity = 4;
        data = new T[capacity];
        size = 0;
    }

    private void Resize()
    {
        capacity *= 2;
        T[] newData = new T[capacity];
        for (int i = 0; i < size; i++)
            newData[i] = data[i];
        data = newData;
    }

    public void Add(T item)
    {
        if (size >= capacity)
            Resize();
        data[size] = item;
        size++;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException();
            return data[index];
        }
        set
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException();
            data[index] = value;
        }
    }

    public int Count
    {
        get { return size; }
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException();

        for (int i = index; i < size - 1; i++)
            data[i] = data[i + 1];

        size--;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException();

        if (size >= capacity)
            Resize();

        for (int i = size; i > index; i--)
            data[i] = data[i - 1];

        data[index] = item;
        size++;
    }
}

class Program
{
    static void Main()
    {
        DynamicContainer<int> container = new DynamicContainer<int>();

        for (int i = 0; i < 1000; i++)
            container.Add(i * 2);

        Console.WriteLine(container[0]);
        Console.WriteLine(container[500]);
        Console.WriteLine(container[999]);

        container.RemoveAt(0);
        container.Insert(0, 9999);
        Console.WriteLine(container[0]);

        try
        {
            Console.WriteLine(container[2000]);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Индекс вне диапазона");
        }
    }
}