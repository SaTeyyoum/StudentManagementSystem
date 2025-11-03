using MySql.Data.MySqlClient;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;
using System.Collections.Generic;

namespace StudentManagementSystem.BLL
{
    public class EnrollmentBLL
    {
        private readonly EnrollmentDAL _enrollmentDAL;
        private readonly ClassDAL _classDAL;

        public EnrollmentBLL()
        {
            _enrollmentDAL = new EnrollmentDAL();
            _classDAL = new ClassDAL();
        }

        public bool EnrollStudent(Enrollment enrollment, out string message)
        {
            message = string.Empty;

            // Check if class is full
            var classObj = _classDAL.GetClassById(enrollment.ClassId, out string error);
            if (classObj != null && classObj.IsFull)
            {
                message = "Class is full!";
                return false;
            }

            // Check if already enrolled
            if (_enrollmentDAL.IsStudentEnrolled(enrollment.StudentId, enrollment.ClassId))
            {
                message = "Student is already enrolled in this class!";
                return false;
            }

            return _enrollmentDAL.EnrollStudent(enrollment, out message);
        }

        public bool UpdateEnrollment(Enrollment enrollment, out string message)
        {
            return _enrollmentDAL.UpdateEnrollment(enrollment, out message);
        }

        public bool DeleteEnrollment(int enrollmentId, out string message)
        {
            return _enrollmentDAL.DeleteEnrollment(enrollmentId, out message);
        }

        public List<Enrollment> GetAllEnrollments(out string message)
        {
            return _enrollmentDAL.GetAllEnrollments(out message);
        }

        public List<Enrollment> GetEnrollmentsByStudent(int studentId, out string message)
        {
            return _enrollmentDAL.GetEnrollmentsByStudent(studentId, out message);
        }

        public List<Enrollment> GetEnrollmentsByClass(int classId, string statusFilter, out string errorMessage)
        {
            return _enrollmentDAL.GetEnrollmentsByClass(classId, statusFilter, out errorMessage);
        }

        internal object GetEnrollmentsByClass(int classId, out string errorMessage)
        {
            throw new NotImplementedException();
        }

        internal object GetEnrollmentByStudentAndClass(int studentId, int selectedClassId, out object _)
        {
            throw new NotImplementedException();
        }
    }
}