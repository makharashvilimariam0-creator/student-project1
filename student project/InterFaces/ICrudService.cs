using System;
using System.Collections.Generic;
using System.Text;

namespace student_project.InterFaces
{
    internal interface ICrudService<T>
    {
        void Create(T newItem);
        T? GetValueById(int id);
        IEnumerable<T> GetAll();
        bool UpdateById(int id, T item);
        bool DeleteById(int id);
    }
}
