using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;
using System.Collections.Generic;

namespace StudentManagementSystem.BLL
{
    public class ClassBLL
    {
        private readonly ClassDAL _classDAL;

        public ClassBLL()
        {
            _classDAL = new ClassDAL();
        }

        public bool AddClass(Class classObj, out string message)
        {
            message = string.Empty;

            // Validation
            if (string.IsNullOrWhiteSpace(classObj.ClassCode))
            {
                message = "Class code is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(classObj.ClassName))
            {
                message = "Class name is required.";
                return false;
            }

            return _classDAL.AddClass(classObj, out message);
        }

        public bool UpdateClass(Class classObj, out string message)
        {
            return _classDAL.UpdateClass(classObj, out message);
        }

        public bool DeleteClass(int classId, out string message)
        {
            return _classDAL.DeleteClass(classId, out message);
        }

        public List<Class> GetAllClasses(out string message)
        {
            return _classDAL.GetAllClasses(out message);
        }

        public List<Class> GetActiveClasses(out string message)
        {
            return _classDAL.GetActiveClasses(out message);
        }

        public Class GetClassById(int id, out string message)
        {
            return _classDAL.GetClassById(id, out message);
        }

        internal object GetStudentById(int studentId, out string sErr)
        {
            throw new NotImplementedException();
        }
    }
}