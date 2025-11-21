using System;

namespace DAL.Interfaces
{
    public interface IProvider<T>
    {
        List<T> Load();
        void Save(List<T> list);
    }
}
