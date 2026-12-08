using System.Collections;

namespace FxKit;

/// <summary>
///     The errors of an invalid <see cref="Validation{TValid,TInvalid}" />, in the order they were
///     collected. It's empty for a valid one.
/// </summary>
/// <remarks>
///     A single error is stored as is, so most invalid validations don't allocate an array for
///     their errors. <c>foreach</c>, the indexer, <see cref="Count" />, <see cref="First" /> and
///     <see cref="FirstOrDefault" /> don't allocate either.
///     Passing it as an <see cref="IEnumerable{T}" /> or an <see cref="IReadOnlyList{T}" /> boxes it,
///     like any struct.
/// </remarks>
public readonly struct ErrorList<T> : IReadOnlyList<T>, IEquatable<ErrorList<T>>
    where T : notnull
{
    // When `Count` is 1, this is the error itself, and when it's more, it's a `T[]`. We go by
    // `Count` instead of checking the type, since `T` could be an array itself.
    //
    // We only use checked casts on it. A racing write to a field that holds a `Validation` can
    // tear it, so a reader could see `Count` from 1 write and `_items` from another. A checked
    // cast throws in that case, while an unchecked one would read memory as the wrong type.
    private readonly object? _items;

    /// <summary>
    ///     Creates a list with a single error.
    /// </summary>
    internal ErrorList(T error)
    {
        _items = error;
        Count = 1;
    }

    /// <summary>
    ///     Creates a list that uses the array as is, so nothing may change the array afterwards.
    /// </summary>
    private ErrorList(T[] errors)
    {
        _items = errors.Length == 1 ? errors[0] : errors;
        Count = errors.Length;
    }

    /// <inheritdoc />
    public int Count { get; }

    /// <inheritdoc />
    public T this[int index]
    {
        get
        {
            if ((uint)index >= (uint)Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            return Count == 1 ? (T)_items! : ((T[])_items!)[index];
        }
    }

    /// <summary>
    ///     Returns the first error.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    ///     The list is empty, which means the validation is valid.
    /// </exception>
    public T First() =>
        Count > 0
            ? this[0]
            : throw new InvalidOperationException(
                "The error list is empty because the validation is valid, so it has no first error.");

    /// <summary>
    ///     Returns the first error, or <c>default</c> when the list is empty because the validation
    ///     is valid.
    /// </summary>
    public T? FirstOrDefault() => Count > 0 ? this[0] : default;

    /// <summary>
    ///     Creates a list from a sequence that has at least 1 error.
    /// </summary>
    internal static ErrorList<T> From(IEnumerable<T> errors)
    {
        var list = errors switch
        {
            ErrorList<T> errorList => errorList,
            T[] array              => new ErrorList<T>(array),
            _                      => new ErrorList<T>(errors.ToArray())
        };

        // An empty list means valid, so we can't let an invalid one have no errors.
        return list.Count > 0
            ? list
            : throw new InvalidOperationException("A Validation can't be constructed with no errors.");
    }

    /// <summary>
    ///     Collects the errors of every list into one list, in order.
    /// </summary>
    internal static ErrorList<T> Collect(params ReadOnlySpan<ErrorList<T>> lists)
    {
        var total = 0;
        ErrorList<T> last = default;
        foreach (var list in lists)
        {
            if (list.Count > 0)
            {
                last = list;
                total += list.Count;
            }
        }

        // When only 1 list has errors, we can share it as is.
        if (total == last.Count)
        {
            return last;
        }

        var errors = new T[total];
        var offset = 0;
        foreach (var list in lists)
        {
            list.CopyTo(errors.AsSpan(offset));
            offset += list.Count;
        }

        return new ErrorList<T>(errors);
    }

    /// <summary>
    ///     Maps every error with the selector, in order.
    /// </summary>
    /// <remarks>
    ///     We map right away instead of lazily, so the selector runs once per error and not again
    ///     every time the errors are read.
    /// </remarks>
    internal ErrorList<R> Map<R>(Func<T, R> selector)
        where R : notnull
    {
        if (Count == 1)
        {
            return new ErrorList<R>(selector((T)_items!));
        }

        var source = (T[])_items!;
        var mapped = new R[source.Length];
        for (var i = 0; i < source.Length; i++)
        {
            mapped[i] = selector(source[i]);
        }

        return new ErrorList<R>(mapped);
    }

    /// <summary>
    ///     Returns an enumerator that doesn't allocate when used with <c>foreach</c>.
    /// </summary>
    public Enumerator GetEnumerator() => new(this);

    /// <inheritdoc />
    IEnumerator<T> IEnumerable<T>.GetEnumerator() =>
        Count > 1 ? ((IEnumerable<T>)_items!).GetEnumerator() : EnumerateSingle();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)this).GetEnumerator();

    /// <summary>
    ///     Whether both lists have equal errors, in the same order.
    /// </summary>
    public bool Equals(ErrorList<T> other)
    {
        if (Count != other.Count)
        {
            return false;
        }

        for (var i = 0; i < Count; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ErrorList<T> other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var error in this)
        {
            hash.Add(error);
        }

        return hash.ToHashCode();
    }

    /// <inheritdoc />
    public override string ToString() => $"[{string.Join(", ", this)}]";

    /// <summary>
    ///     Copies the errors into the span, which must be at least <see cref="Count" /> long.
    /// </summary>
    private void CopyTo(Span<T> destination)
    {
        if (Count == 1)
        {
            destination[0] = (T)_items!;
        }
        else if (Count > 1)
        {
            ((T[])_items!).CopyTo(destination);
        }
    }

    /// <summary>
    ///     Enumerates the single error, or nothing when the list is empty.
    /// </summary>
    private IEnumerator<T> EnumerateSingle()
    {
        if (Count == 1)
        {
            yield return (T)_items!;
        }
    }

    /// <summary>
    ///     Enumerates the errors of an <see cref="ErrorList{T}" />.
    /// </summary>
    public struct Enumerator
    {
        private readonly ErrorList<T> _list;
        private          int          _index;

        internal Enumerator(ErrorList<T> list)
        {
            _list = list;
            _index = -1;
        }

        /// <summary>
        ///     Moves to the next error.
        /// </summary>
        public bool MoveNext() => ++_index < _list.Count;

        /// <summary>
        ///     The current error.
        /// </summary>
        public readonly T Current => _list[_index];
    }
}
