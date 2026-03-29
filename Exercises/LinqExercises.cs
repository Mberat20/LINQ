using LinqConsoleLab.EN.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqConsoleLab.EN.Exercises;

public sealed class LinqExercises
{
    public IEnumerable<string> Task01_StudentsFromWarsaw()
    {
        return UniversityData.Students
            .Where(s => s.City == "Warsaw")
            .Select(s => $"{s.IndexNumber} - {s.FirstName} {s.LastName} - {s.City}");
    }

    public IEnumerable<string> Task02_StudentEmailAddresses()
    {
        return UniversityData.Students
            .Select(s => s.Email);
    }

    public IEnumerable<string> Task03_StudentsSortedAlphabetically()
    {
        return UniversityData.Students
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Select(s => $"{s.IndexNumber} - {s.FirstName} {s.LastName}");
    }

    public IEnumerable<string> Task04_FirstAnalyticsCourse()
    {
        var course = UniversityData.Courses
            .FirstOrDefault(c => c.Category == "Analytics");

        if (course != null)
        {
            return new List<string> { $"{course.Title} - {course.StartDate:yyyy-MM-dd}" };
        }
        
        return new List<string> { "No Analytics course found." };
    }

    public IEnumerable<string> Task05_IsThereAnyInactiveEnrollment()
    {
        bool hasInactive = UniversityData.Enrollments.Any(e => !e.IsActive);
        return new List<string> { hasInactive ? "Yes" : "No" };
    }

    public IEnumerable<string> Task06_DoAllLecturersHaveDepartment()
    {
        // All metodu koleksiyondaki tüm elemanlar şarta uyuyor mu diye bakar.
        bool allHaveDepartment = UniversityData.Lecturers.All(l => !string.IsNullOrEmpty(l.Department));
        return new List<string> { allHaveDepartment ? "Yes" : "No" };
    }

    public IEnumerable<string> Task07_CountActiveEnrollments()
    {
        int count = UniversityData.Enrollments.Count(e => e.IsActive);
        return new List<string> { count.ToString() };
    }

    public IEnumerable<string> Task08_DistinctStudentCities()
    {
        return UniversityData.Students
            .Select(s => s.City)
            .Distinct()
            .OrderBy(city => city);
    }

    public IEnumerable<string> Task09_ThreeNewestEnrollments()
    {
        return UniversityData.Enrollments
            .OrderByDescending(e => e.EnrollmentDate)
            .Take(3)
            .Select(e => $"{e.EnrollmentDate:yyyy-MM-dd} | StudentId: {e.StudentId} | CourseId: {e.CourseId}");
    }

    public IEnumerable<string> Task10_SecondPageOfCourses()
    {
        return UniversityData.Courses
            .OrderBy(c => c.Title)
            .Skip(2) // İlk 2 kaydı atla (1. sayfa)
            .Take(2) // Sonraki 2 kaydı al (2. sayfa)
            .Select(c => $"{c.Title} ({c.Category})");
    }

    public IEnumerable<string> Task11_JoinStudentsWithEnrollments()
    {
        return UniversityData.Students
            .Join(UniversityData.Enrollments,
                  student => student.Id,
                  enrollment => enrollment.StudentId,
                  (student, enrollment) => $"{student.FirstName} {student.LastName} - {enrollment.EnrollmentDate:yyyy-MM-dd}");
    }

    public IEnumerable<string> Task12_StudentCoursePairs()
    {
        return UniversityData.Enrollments
            .Join(UniversityData.Students, 
                  e => e.StudentId, s => s.Id, (e, s) => new { Enrollment = e, Student = s })
            .Join(UniversityData.Courses, 
                  x => x.Enrollment.CourseId, c => c.Id, 
                  (x, c) => $"{x.Student.FirstName} {x.Student.LastName} - {c.Title}");
    }

    public IEnumerable<string> Task13_GroupEnrollmentsByCourse()
    {
        return UniversityData.Enrollments
            .Join(UniversityData.Courses, e => e.CourseId, c => c.Id, (e, c) => new { Enrollment = e, Course = c })
            .GroupBy(x => x.Course.Title)
            .Select(group => $"{group.Key}: {group.Count()} enrollments");
    }

    public IEnumerable<string> Task14_AverageGradePerCourse()
    {
        return UniversityData.Enrollments
            .Where(e => e.FinalGrade != null) // Sadece not girilmişleri al
            .Join(UniversityData.Courses, e => e.CourseId, c => c.Id, (e, c) => new { Enrollment = e, Course = c })
            .GroupBy(x => x.Course.Title)
            .Select(group => $"{group.Key} - Avg Grade: {group.Average(x => x.Enrollment.FinalGrade):F2}");
    }

    public IEnumerable<string> Task15_LecturersAndCourseCounts()
    {
        // GroupJoin kullanarak Left Join mantığı kuruyoruz
        return UniversityData.Lecturers
            .GroupJoin(UniversityData.Courses,
                       lecturer => lecturer.Id,
                       course => course.LecturerId,
                       (lecturer, courses) => $"{lecturer.FirstName} {lecturer.LastName}: {courses.Count()} courses");
    }

    public IEnumerable<string> Task16_HighestGradePerStudent()
    {
        return UniversityData.Enrollments
            .Where(e => e.FinalGrade != null)
            .Join(UniversityData.Students, e => e.StudentId, s => s.Id, (e, s) => new { Enrollment = e, Student = s })
            .GroupBy(x => new { x.Student.FirstName, x.Student.LastName })
            .Select(group => $"{group.Key.FirstName} {group.Key.LastName} - Max Grade: {group.Max(x => x.Enrollment.FinalGrade)}");
    }

    // --- CHALLENGES ---

    public IEnumerable<string> Challenge01_StudentsWithMoreThanOneActiveCourse()
    {
        return UniversityData.Enrollments
            .Where(e => e.IsActive)
            .Join(UniversityData.Students, e => e.StudentId, s => s.Id, (e, s) => new { Enrollment = e, Student = s })
            .GroupBy(x => new { x.Student.FirstName, x.Student.LastName })
            .Where(group => group.Count() > 1) // Sadece 1'den fazla kaydı olanlar (HAVING)
            .Select(group => $"{group.Key.FirstName} {group.Key.LastName} - {group.Count()} active courses");
    }

    public IEnumerable<string> Challenge02_AprilCoursesWithoutFinalGrades()
    {
        return UniversityData.Courses
            .Where(c => c.StartDate.Month == 4 && c.StartDate.Year == 2026)
            .Join(UniversityData.Enrollments, c => c.Id, e => e.CourseId, (c, e) => new { Course = c, Enrollment = e })
            .GroupBy(x => x.Course.Title)
            .Where(group => group.All(x => x.Enrollment.FinalGrade == null)) // Gruptaki tüm kayıtların FinalGrade'i null olmalı
            .Select(group => group.Key);
    }

    public IEnumerable<string> Challenge03_LecturersAndAverageGradeAcrossTheirCourses()
    {
        return UniversityData.Lecturers
            .Join(UniversityData.Courses, l => l.Id, c => c.LecturerId, (l, c) => new { Lecturer = l, Course = c })
            .Join(UniversityData.Enrollments, x => x.Course.Id, e => e.CourseId, (x, e) => new { x.Lecturer, Enrollment = e })
            .Where(x => x.Enrollment.FinalGrade != null)
            .GroupBy(x => new { x.Lecturer.FirstName, x.Lecturer.LastName })
            .Select(group => $"{group.Key.FirstName} {group.Key.LastName} - Avg Final Grade: {group.Average(x => x.Enrollment.FinalGrade):F2}");
    }

    public IEnumerable<string> Challenge04_CitiesAndActiveEnrollmentCounts()
    {
        return UniversityData.Students
            .Join(UniversityData.Enrollments, s => s.Id, e => e.StudentId, (s, e) => new { Student = s, Enrollment = e })
            .Where(x => x.Enrollment.IsActive)
            .GroupBy(x => x.Student.City)
            .OrderByDescending(group => group.Count())
            .Select(group => $"{group.Key} - {group.Count()} active enrollments");
    }
}