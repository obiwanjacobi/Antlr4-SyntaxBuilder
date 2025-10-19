using System;
using System.Collections.Generic;

namespace Antlr4SyntaxBuilder
{
    internal sealed class CurrentStack<T> where T : class
    {
        private readonly Stack<T> _stack = new Stack<T>();

        public T Current => _stack.Peek();

        public IDisposable SetCurrent(T item)
        {
            _stack.Push(item);
            return new CurrentScope<T>(_stack, item);
        }

        sealed class CurrentScope<T> : IDisposable where T : class
        {
            private readonly Stack<T> _stack;
            private readonly T _item;

            public CurrentScope(Stack<T> stack, T item)
            {
                _stack = stack;
                _item = item;
            }

            public void Dispose()
            {
                if (_item != _stack.Pop())
                    throw new InvalidOperationException("Current Stack out of sync.");
            }
        }
    }

}
