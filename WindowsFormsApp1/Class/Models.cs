using System;

namespace ChildrenCenter.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }

    public class Parent
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Child
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public int ParentId { get; set; }
        public string ParentName { get; set; }
        public string MedicalInfo { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Teacher
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Specialization { get; set; }
        public decimal Salary { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ScheduleItem
    {
        public int Id { get; set; }
        public DateTime WeekStartDate { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan TimeSlot { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public int ChildId { get; set; }
        public string ChildName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AttendanceRecord
    {
        public int Id { get; set; }
        public int ScheduleId { get; set; }
        public int ChildId { get; set; }
        public string ChildName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; } // "", "нб", "о", "б"
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}