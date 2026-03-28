using System;
using System.Collections.Generic;

public class MyTreeMap<K, V>
{
    private class Node
    {
        public K Key { get; set; }
        public V Value { get; set; }
        public Node Left { get; set; }
        public Node Right { get; set; }
        public Node Parent { get; set; }

        public Node(K key, V value, Node parent)
        {
            Key = key;
            Value = value;
            Parent = parent;
        }
    }

    private IComparer<K> comparator;
    private Node root;
    private int size;

    public MyTreeMap()
    {
        comparator = Comparer<K>.Default;
        root = null;
        size = 0;
    }

    public MyTreeMap(IComparer<K> comp)
    {
        comparator = comp;
        root = null;
        size = 0;
    }

    public void Clear()
    {
        root = null;
        size = 0;
    }

    public bool ContainsKey(object key)
    {
        if (key == null || !(key is K))
            return false;
        return GetNode((K)key) != null;
    }

    public bool ContainsValue(object value)
    {
        return ContainsValue(root, value);
    }

    private bool ContainsValue(Node node, object value)
    {
        if (node == null)
            return false;

        if (value == null)
        {
            if (node.Value == null)
                return true;
        }
        else
        {
            if (node.Value != null && node.Value.Equals(value))
                return true;
        }

        return ContainsValue(node.Left, value) || ContainsValue(node.Right, value);
    }

    public List<KeyValuePair<K, V>> EntrySet()
    {
        List<KeyValuePair<K, V>> list = new List<KeyValuePair<K, V>>();
        InOrderEntrySet(root, list);
        return list;
    }

    private void InOrderEntrySet(Node node, List<KeyValuePair<K, V>> list)
    {
        if (node == null)
            return;
        InOrderEntrySet(node.Left, list);
        list.Add(new KeyValuePair<K, V>(node.Key, node.Value));
        InOrderEntrySet(node.Right, list);
    }

    public V Get(object key)
    {
        if (key == null || !(key is K))
            return default(V);

        Node node = GetNode((K)key);
        if (node == null)
            return default(V);
        return node.Value;
    }

    public bool IsEmpty()
    {
        return size == 0;
    }

    public List<K> KeySet()
    {
        List<K> list = new List<K>();
        InOrderKeySet(root, list);
        return list;
    }

    private void InOrderKeySet(Node node, List<K> list)
    {
        if (node == null)
            return;
        InOrderKeySet(node.Left, list);
        list.Add(node.Key);
        InOrderKeySet(node.Right, list);
    }

    public V Put(K key, V value)
    {
        if (key == null)
            throw new ArgumentNullException("key");

        if (root == null)
        {
            root = new Node(key, value, null);
            size++;
            return default(V);
        }

        Node current = root;
        Node parent = null;
        int cmp = 0;

        while (current != null)
        {
            parent = current;
            cmp = comparator.Compare(key, current.Key);

            if (cmp < 0)
                current = current.Left;
            else if (cmp > 0)
                current = current.Right;
            else
            {
                V oldValue = current.Value;
                current.Value = value;
                return oldValue;
            }
        }

        Node newNode = new Node(key, value, parent);

        if (cmp < 0)
            parent.Left = newNode;
        else
            parent.Right = newNode;

        size++;
        return default(V);
    }

    public V Remove(object key)
    {
        if (key == null || !(key is K))
            return default(V);

        Node node = GetNode((K)key);
        if (node == null)
            return default(V);

        V oldValue = node.Value;
        DeleteNode(node);
        return oldValue;
    }

    private void DeleteNode(Node node)
    {
        if (node == null)
            return;

        if (node.Left == null && node.Right == null)
        {
            if (node.Parent == null)
                root = null;
            else if (node.Parent.Left == node)
                node.Parent.Left = null;
            else
                node.Parent.Right = null;
            size--;
        }
        else if (node.Left == null || node.Right == null)
        {
            Node child;
            if (node.Left != null)
                child = node.Left;
            else
                child = node.Right;

            if (node.Parent == null)
                root = child;
            else if (node.Parent.Left == node)
                node.Parent.Left = child;
            else
                node.Parent.Right = child;

            child.Parent = node.Parent;
            size--;
        }
        else
        {
            Node successor = GetMinimum(node.Right);
            node.Key = successor.Key;
            node.Value = successor.Value;
            DeleteNode(successor);
        }
    }

    public int Size()
    {
        return size;
    }

    public K FirstKey()
    {
        if (root == null)
            throw new InvalidOperationException("TreeMap is empty");

        Node min = GetMinimum(root);
        return min.Key;
    }

    public K LastKey()
    {
        if (root == null)
            throw new InvalidOperationException("TreeMap is empty");

        Node max = GetMaximum(root);
        return max.Key;
    }

    public MyTreeMap<K, V> HeadMap(K end)
    {
        MyTreeMap<K, V> result = new MyTreeMap<K, V>(comparator);
        HeadMap(root, end, result);
        return result;
    }

    private void HeadMap(Node node, K end, MyTreeMap<K, V> result)
    {
        if (node == null)
            return;

        int cmp = comparator.Compare(node.Key, end);

        if (cmp < 0)
        {
            HeadMap(node.Left, end, result);
            result.Put(node.Key, node.Value);
            HeadMap(node.Right, end, result);
        }
        else
        {
            HeadMap(node.Left, end, result);
        }
    }

    public MyTreeMap<K, V> SubMap(K start, K end)
    {
        if (comparator.Compare(start, end) > 0)
            throw new ArgumentException("Start key must be less than end key");

        MyTreeMap<K, V> result = new MyTreeMap<K, V>(comparator);
        SubMap(root, start, end, result);
        return result;
    }

    private void SubMap(Node node, K start, K end, MyTreeMap<K, V> result)
    {
        if (node == null)
            return;

        int cmpStart = comparator.Compare(node.Key, start);
        int cmpEnd = comparator.Compare(node.Key, end);

        if (cmpStart >= 0 && cmpEnd < 0)
        {
            SubMap(node.Left, start, end, result);
            result.Put(node.Key, node.Value);
            SubMap(node.Right, start, end, result);
        }
        else if (cmpStart < 0)
        {
            SubMap(node.Right, start, end, result);
        }
        else
        {
            SubMap(node.Left, start, end, result);
        }
    }

    public MyTreeMap<K, V> TailMap(K start)
    {
        MyTreeMap<K, V> result = new MyTreeMap<K, V>(comparator);
        TailMap(root, start, result);
        return result;
    }

    private void TailMap(Node node, K start, MyTreeMap<K, V> result)
    {
        if (node == null)
            return;

        int cmp = comparator.Compare(node.Key, start);

        if (cmp >= 0)
        {
            TailMap(node.Left, start, result);
            result.Put(node.Key, node.Value);
            TailMap(node.Right, start, result);
        }
        else
        {
            TailMap(node.Right, start, result);
        }
    }

    public KeyValuePair<K, V>? LowerEntry(K key)
    {
        Node node = GetLowerNode(key);
        if (node == null)
            return null;
        return new KeyValuePair<K, V>(node.Key, node.Value);
    }

    public KeyValuePair<K, V>? FloorEntry(K key)
    {
        Node node = GetFloorNode(key);
        if (node == null)
            return null;
        return new KeyValuePair<K, V>(node.Key, node.Value);
    }

    public KeyValuePair<K, V>? HigherEntry(K key)
    {
        Node node = GetHigherNode(key);
        if (node == null)
            return null;
        return new KeyValuePair<K, V>(node.Key, node.Value);
    }

    public KeyValuePair<K, V>? CeilingEntry(K key)
    {
        Node node = GetCeilingNode(key);
        if (node == null)
            return null;
        return new KeyValuePair<K, V>(node.Key, node.Value);
    }

    public K LowerKey(K key)
    {
        Node node = GetLowerNode(key);
        if (node == null)
            return default(K);
        return node.Key;
    }

    public K FloorKey(K key)
    {
        Node node = GetFloorNode(key);
        if (node == null)
            return default(K);
        return node.Key;
    }

    public K HigherKey(K key)
    {
        Node node = GetHigherNode(key);
        if (node == null)
            return default(K);
        return node.Key;
    }

    public K CeilingKey(K key)
    {
        Node node = GetCeilingNode(key);
        if (node == null)
            return default(K);
        return node.Key;
    }

    public KeyValuePair<K, V>? PollFirstEntry()
    {
        if (root == null)
            return null;

        Node min = GetMinimum(root);
        KeyValuePair<K, V> entry = new KeyValuePair<K, V>(min.Key, min.Value);
        DeleteNode(min);
        return entry;
    }

    public KeyValuePair<K, V>? PollLastEntry()
    {
        if (root == null)
            return null;

        Node max = GetMaximum(root);
        KeyValuePair<K, V> entry = new KeyValuePair<K, V>(max.Key, max.Value);
        DeleteNode(max);
        return entry;
    }

    public KeyValuePair<K, V>? FirstEntry()
    {
        if (root == null)
            return null;

        Node min = GetMinimum(root);
        return new KeyValuePair<K, V>(min.Key, min.Value);
    }

    public KeyValuePair<K, V>? LastEntry()
    {
        if (root == null)
            return null;

        Node max = GetMaximum(root);
        return new KeyValuePair<K, V>(max.Key, max.Value);
    }

    private Node GetNode(K key)
    {
        Node current = root;

        while (current != null)
        {
            int cmp = comparator.Compare(key, current.Key);

            if (cmp < 0)
                current = current.Left;
            else if (cmp > 0)
                current = current.Right;
            else
                return current;
        }

        return null;
    }

    private Node GetMinimum(Node node)
    {
        while (node.Left != null)
            node = node.Left;
        return node;
    }

    private Node GetMaximum(Node node)
    {
        while (node.Right != null)
            node = node.Right;
        return node;
    }

    private Node GetLowerNode(K key)
    {
        Node current = root;
        Node result = null;

        while (current != null)
        {
            int cmp = comparator.Compare(current.Key, key);

            if (cmp < 0)
            {
                result = current;
                current = current.Right;
            }
            else
            {
                current = current.Left;
            }
        }

        return result;
    }

    private Node GetFloorNode(K key)
    {
        Node current = root;
        Node result = null;

        while (current != null)
        {
            int cmp = comparator.Compare(current.Key, key);

            if (cmp <= 0)
            {
                result = current;
                current = current.Right;
            }
            else
            {
                current = current.Left;
            }
        }

        return result;
    }

    private Node GetHigherNode(K key)
    {
        Node current = root;
        Node result = null;

        while (current != null)
        {
            int cmp = comparator.Compare(current.Key, key);

            if (cmp > 0)
            {
                result = current;
                current = current.Left;
            }
            else
            {
                current = current.Right;
            }
        }

        return result;
    }

    private Node GetCeilingNode(K key)
    {
        Node current = root;
        Node result = null;

        while (current != null)
        {
            int cmp = comparator.Compare(current.Key, key);

            if (cmp >= 0)
            {
                result = current;
                current = current.Left;
            }
            else
            {
                current = current.Right;
            }
        }

        return result;
    }
}

class Program
{
    static MyTreeMap<int, string> treeMap = new MyTreeMap<int, string>();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Меню MyTreeMap");
            Console.WriteLine("1. Конструктор MyTreeMap() - создает пустое отображение");
            Console.WriteLine("2. Конструктор с компаратором - создает пустое отображение с компаратором");
            Console.WriteLine("3. Clear() - удаляет все пары ключ-значение");
            Console.WriteLine("4. ContainsKey(key) - проверяет, содержит ли отображение указанный ключ");
            Console.WriteLine("5. ContainsValue(value) - проверяет, содержит ли отображение указанное значение");
            Console.WriteLine("6. EntrySet() - возвращает множество всех пар ключ-значение");
            Console.WriteLine("7. Get(key) - возвращает значение по ключу");
            Console.WriteLine("8. IsEmpty() - проверяет, пустое ли отображение");
            Console.WriteLine("9. KeySet() - возвращает множество всех ключей");
            Console.WriteLine("10. Put(key, value) - добавляет пару ключ-значение");
            Console.WriteLine("11. Remove(key) - удаляет пару по ключу");
            Console.WriteLine("12. Size() - возвращает количество пар");
            Console.WriteLine("13. FirstKey() - возвращает первый ключ");
            Console.WriteLine("14. LastKey() - возвращает последний ключ");
            Console.WriteLine("15. HeadMap(end) - возвращает отображение с ключами меньше end");
            Console.WriteLine("16. SubMap(start, end) - возвращает отображение с ключами от start до end");
            Console.WriteLine("17. TailMap(start) - возвращает отображение с ключами больше start");
            Console.WriteLine("18. LowerEntry(key) - возвращает пару с ключом меньше заданного");
            Console.WriteLine("19. FloorEntry(key) - возвращает пару с ключом меньше или равным заданному");
            Console.WriteLine("20. HigherEntry(key) - возвращает пару с ключом больше заданного");
            Console.WriteLine("21. CeilingEntry(key) - возвращает пару с ключом больше или равным заданному");
            Console.WriteLine("22. LowerKey(key) - возвращает ключ, который меньше заданного");
            Console.WriteLine("23. FloorKey(key) - возвращает ключ, который меньше или равен заданному");
            Console.WriteLine("24. HigherKey(key) - возвращает ключ, который больше заданного");
            Console.WriteLine("25. CeilingKey(key) - возвращает ключ, который больше или равен заданному");
            Console.WriteLine("26. PollFirstEntry() - удаляет и возвращает первый элемент");
            Console.WriteLine("27. PollLastEntry() - удаляет и возвращает последний элемент");
            Console.WriteLine("28. FirstEntry() - возвращает первый элемент без удаления");
            Console.WriteLine("29. LastEntry() - возвращает последний элемент без удаления");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите функцию: ");

            string choice = Console.ReadLine();
            if (choice == "0") break;

            try
            {
                switch (choice)
                {
                    case "1":
                        treeMap = new MyTreeMap<int, string>();
                        Console.WriteLine("Создано");
                        break;
                    case "2":
                        treeMap = new MyTreeMap<int, string>(Comparer<int>.Create((x, y) => y.CompareTo(x)));
                        Console.WriteLine("Создано с компаратором");
                        break;
                    case "3":
                        treeMap.Clear();
                        Console.WriteLine("Очищено");
                        break;
                    case "4":
                        TestContainsKey();
                        break;
                    case "5":
                        TestContainsValue();
                        break;
                    case "6":
                        TestEntrySet();
                        break;
                    case "7":
                        TestGet();
                        break;
                    case "8":
                        Console.WriteLine("Пустое: " + treeMap.IsEmpty());
                        break;
                    case "9":
                        TestKeySet();
                        break;
                    case "10":
                        TestPut();
                        break;
                    case "11":
                        TestRemove();
                        break;
                    case "12":
                        Console.WriteLine("Размер: " + treeMap.Size());
                        break;
                    case "13":
                        TestFirstKey();
                        break;
                    case "14":
                        TestLastKey();
                        break;
                    case "15":
                        TestHeadMap();
                        break;
                    case "16":
                        TestSubMap();
                        break;
                    case "17":
                        TestTailMap();
                        break;
                    case "18":
                        TestLowerEntry();
                        break;
                    case "19":
                        TestFloorEntry();
                        break;
                    case "20":
                        TestHigherEntry();
                        break;
                    case "21":
                        TestCeilingEntry();
                        break;
                    case "22":
                        TestLowerKey();
                        break;
                    case "23":
                        TestFloorKey();
                        break;
                    case "24":
                        TestHigherKey();
                        break;
                    case "25":
                        TestCeilingKey();
                        break;
                    case "26":
                        TestPollFirstEntry();
                        break;
                    case "27":
                        TestPollLastEntry();
                        break;
                    case "28":
                        TestFirstEntry();
                        break;
                    case "29":
                        TestLastEntry();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.WriteLine("Нажмите любую клавишу");
            Console.ReadKey();
        }
    }

    static void FillSampleData()
    {
        treeMap.Clear();
        treeMap.Put(5, "Пять");
        treeMap.Put(3, "Три");
        treeMap.Put(8, "Восемь");
        treeMap.Put(1, "Один");
        treeMap.Put(4, "Четыре");
        treeMap.Put(7, "Семь");
        treeMap.Put(9, "Девять");
        Console.WriteLine("Добавлены данные");
    }

    static void TestContainsKey()
    {
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        Console.WriteLine("Результат: " + treeMap.ContainsKey(key));
    }

    static void TestContainsValue()
    {
        Console.Write("Введите значение: ");
        string value = Console.ReadLine();
        Console.WriteLine("Результат: " + treeMap.ContainsValue(value));
    }

    static void TestEntrySet()
    {
        FillSampleData();
        var entries = treeMap.EntrySet();
        foreach (var entry in entries)
        {
            Console.WriteLine(entry.Key + " -> " + entry.Value);
        }
    }

    static void TestGet()
    {
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        string value = treeMap.Get(key);
        if (value != null)
            Console.WriteLine("Значение: " + value);
        else
            Console.WriteLine("Ключ не найден");
    }

    static void TestKeySet()
    {
        FillSampleData();
        var keys = treeMap.KeySet();
        foreach (var key in keys)
        {
            Console.Write(key + " ");
        }
        Console.WriteLine();
    }

    static void TestPut()
    {
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        Console.Write("Введите значение: ");
        string value = Console.ReadLine();
        treeMap.Put(key, value);
        Console.WriteLine("Добавлено");
    }

    static void TestRemove()
    {
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        string removed = treeMap.Remove(key);
        if (removed != null)
            Console.WriteLine("Удалено: " + removed);
        else
            Console.WriteLine("Ключ не найден");
    }

    static void TestFirstKey()
    {
        try
        {
            Console.WriteLine("Первый ключ: " + treeMap.FirstKey());
        }
        catch
        {
            Console.WriteLine("Отображение пустое");
        }
    }

    static void TestLastKey()
    {
        try
        {
            Console.WriteLine("Последний ключ: " + treeMap.LastKey());
        }
        catch
        {
            Console.WriteLine("Отображение пустое");
        }
    }

    static void TestHeadMap()
    {
        FillSampleData();
        Console.Write("Введите end: ");
        int end = int.Parse(Console.ReadLine());
        var headMap = treeMap.HeadMap(end);
        foreach (var entry in headMap.EntrySet())
        {
            Console.WriteLine(entry.Key + " -> " + entry.Value);
        }
    }

    static void TestSubMap()
    {
        FillSampleData();
        Console.Write("Введите start: ");
        int start = int.Parse(Console.ReadLine());
        Console.Write("Введите end: ");
        int end = int.Parse(Console.ReadLine());
        var subMap = treeMap.SubMap(start, end);
        foreach (var entry in subMap.EntrySet())
        {
            Console.WriteLine(entry.Key + " -> " + entry.Value);
        }
    }

    static void TestTailMap()
    {
        FillSampleData();
        Console.Write("Введите start: ");
        int start = int.Parse(Console.ReadLine());
        var tailMap = treeMap.TailMap(start);
        foreach (var entry in tailMap.EntrySet())
        {
            Console.WriteLine(entry.Key + " -> " + entry.Value);
        }
    }

    static void TestLowerEntry()
    {
        FillSampleData();
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        var entry = treeMap.LowerEntry(key);
        if (entry.HasValue)
            Console.WriteLine(entry.Value.Key + " -> " + entry.Value.Value);
        else
            Console.WriteLine("Не найдено");
    }

    static void TestFloorEntry()
    {
        FillSampleData();
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        var entry = treeMap.FloorEntry(key);
        if (entry.HasValue)
            Console.WriteLine(entry.Value.Key + " -> " + entry.Value.Value);
        else
            Console.WriteLine("Не найдено");
    }

    static void TestHigherEntry()
    {
        FillSampleData();
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        var entry = treeMap.HigherEntry(key);
        if (entry.HasValue)
            Console.WriteLine(entry.Value.Key + " -> " + entry.Value.Value);
        else
            Console.WriteLine("Не найдено");
    }

    static void TestCeilingEntry()
    {
        FillSampleData();
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        var entry = treeMap.CeilingEntry(key);
        if (entry.HasValue)
            Console.WriteLine(entry.Value.Key + " -> " + entry.Value.Value);
        else
            Console.WriteLine("Не найдено");
    }

    static void TestLowerKey()
    {
        FillSampleData();
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        int result = treeMap.LowerKey(key);
        if (result != 0)
            Console.WriteLine("Найден ключ: " + result);
        else
            Console.WriteLine("Не найдено");
    }

    static void TestFloorKey()
    {
        FillSampleData();
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        int result = treeMap.FloorKey(key);
        if (result != 0)
            Console.WriteLine("Найден ключ: " + result);
        else
            Console.WriteLine("Не найдено");
    }

    static void TestHigherKey()
    {
        FillSampleData();
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        int result = treeMap.HigherKey(key);
        if (result != 0)
            Console.WriteLine("Найден ключ: " + result);
        else
            Console.WriteLine("Не найдено");
    }

    static void TestCeilingKey()
    {
        FillSampleData();
        Console.Write("Введите ключ: ");
        int key = int.Parse(Console.ReadLine());
        int result = treeMap.CeilingKey(key);
        if (result != 0)
            Console.WriteLine("Найден ключ: " + result);
        else
            Console.WriteLine("Не найдено");
    }

    static void TestPollFirstEntry()
    {
        FillSampleData();
        var entry = treeMap.PollFirstEntry();
        if (entry.HasValue)
        {
            Console.WriteLine("Удален: " + entry.Value.Key + " -> " + entry.Value.Value);
        }
    }

    static void TestPollLastEntry()
    {
        FillSampleData();
        var entry = treeMap.PollLastEntry();
        if (entry.HasValue)
        {
            Console.WriteLine("Удален: " + entry.Value.Key + " -> " + entry.Value.Value);
        }
    }

    static void TestFirstEntry()
    {
        FillSampleData();
        var entry = treeMap.FirstEntry();
        if (entry.HasValue)
        {
            Console.WriteLine("Первый: " + entry.Value.Key + " -> " + entry.Value.Value);
        }
    }

    static void TestLastEntry()
    {
        FillSampleData();
        var entry = treeMap.LastEntry();
        if (entry.HasValue)
        {
            Console.WriteLine("Последний: " + entry.Value.Key + " -> " + entry.Value.Value);
        }
    }
}