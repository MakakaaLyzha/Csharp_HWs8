#nullable enable
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание №1");
        Storage<Weapon, int> armory = new Storage<Weapon, int>();
        armory.Add(new Weapon(1, "Меч", 25));
        armory.Add(new Weapon(2, "Лук", 15));
        armory.Add(new Weapon(3, "Посох", 30));

        Weapon? found = armory.FindById(2);
        Console.WriteLine(found?.Name);
        List<Weapon> strong = armory.FindAll(w => w.Damage > 20);
        Console.WriteLine(strong.Count);

        Storage<QuestItem, string> questBag = new Storage<QuestItem, string>();
        questBag.Add(new QuestItem("key_01", "Ржавый ключ"));
        questBag.Add(new QuestItem("gem_02", "Рубин дракона"));
        QuestItem? gem = questBag.FindById("gem_02");
        Console.WriteLine(gem?.Name);

        Console.WriteLine("\nЗадание №2");
        EffectApplier<DamageEffect> damageApplier = new EffectApplier<DamageEffect>();
        damageApplier.CreateAndAdd();
        damageApplier.ApplyAll();

        EffectApplier<HealEffect> healApplier = new EffectApplier<HealEffect>();
        healApplier.CreateAndAdd();
        healApplier.CreateAndAdd();
        Console.WriteLine(healApplier.GetDescriptions().Count);

        

        Console.WriteLine("\nЗадание №3");
        MyList<string> items = new MyList<string>(2);
        items.Add("Меч");
        items.Add("Лук");
        items.Add("Посох"); // буфер заполнился, теперь ёмкость 4
        Console.WriteLine($"Размер: {items.Size}, ёмкость: {items.Capacity}");

        items.Erase(1);
        for (int i = 0; i < items.Size; i++)
        {
            Console.WriteLine(items[i]);
        }
    }
}

public interface IItem<T>
{
    T Id { get; }
    string Name { get; }
}

public class Weapon : IItem<int>
{
    public int Id { get; }
    public string Name { get; }
    public int Damage { get; }

    public Weapon(int id, string name, int damage)
    {
        Id = id;
        Name = name;
        Damage = damage;
    }
}

public class QuestItem : IItem<string>
{
    public string Id { get; }
    public string Name { get; }

    public QuestItem(string id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class Storage<T, I> where T : IItem<I> where I : notnull
{
    private readonly List<T> _items = new List<T>();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public T? FindById(I id)
    {
        foreach (T item in _items)
        {
            if (item.Id.Equals(id))
            {
                return item;
            }
        }

        return default;
    }

    public List<T> FindAll(Predicate<T> condition)
    {
        List<T> result = new List<T>();
        foreach (T item in _items)
        {
            if (condition(item))
            {
                result.Add(item);
            }
        }

        return result;
    }
}

public abstract class GameEffect
{
    public abstract string Description { get; }
    public abstract void Apply();
}

public class DamageEffect : GameEffect
{
    public int Amount { get; }
    public override string Description => $"Урон {Amount}";

    public DamageEffect() : this(0) { }

    public DamageEffect(int amount)
    {
        Amount = amount;
    }

    public override void Apply()
    {
        Console.WriteLine($"Нанесён урон: {Amount}");
    }
}

public class HealEffect : GameEffect
{
    public int Amount { get; }
    public override string Description => $"Лечение {Amount}";

    public HealEffect() : this(0) { }

    public HealEffect(int amount)
    {
        Amount = amount;
    }

    public override void Apply()
    {
        Console.WriteLine($"Восстановлено: {Amount}");
    }
}

public class EffectApplier<T> where T : GameEffect, new()
{
    private readonly List<T> _effects = new List<T>();

    public T CreateAndAdd()
    {
        T effect = new T();
        _effects.Add(effect);
        return effect;
    }

    public void ApplyAll()
    {
        foreach (T effect in _effects)
        {
            effect.Apply();
        }
    }

    public List<string> GetDescriptions()
    {
        List<string> result = new List<string>();
        foreach (T effect in _effects)
        {
            result.Add(effect.Description);
        }

        return result;
    }
}

public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList() : this(4) { }

    public MyList(int cap)
    {
        if (cap < 0 || cap > Array.MaxLength)
        {
            throw new ArgumentOutOfRangeException(nameof(cap));
        }

        _buffer = new T[cap];
        _capacity = cap;
    }

    public int Size => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < _size || value > Array.MaxLength)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            if (value == _capacity)
            {
                return;
            }

            T[] newBuffer = new T[value];
            Array.Copy(_buffer, newBuffer, _size);
            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            if (_capacity == Array.MaxLength)
            {
                throw new InvalidOperationException("Список достиг максимальной ёмкости.");
            }

            Capacity = _capacity == 0 ? 4 : (int)Math.Min(_capacity * 2L, Array.MaxLength);
        }

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        CheckIndex(idx);
        for (int i = idx; i < _size - 1; i++)
        {
            _buffer[i] = _buffer[i + 1];
        }

        _size--;
        _buffer[_size] = default!;
    }

    public T this[int idx]
    {
        get
        {
            CheckIndex(idx);
            return _buffer[idx];
        }
        set
        {
            CheckIndex(idx);
            _buffer[idx] = value;
        }
    }

    private void CheckIndex(int idx)
    {
        if (idx < 0 || idx >= _size)
        {
            throw new ArgumentOutOfRangeException(nameof(idx));
        }
    }
}
