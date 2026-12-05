using System;
using System.Collections.Generic;
using System.Data;

namespace GymManagement.Data;

/// <summary>
/// Centralized realistic sample data matching the UI reference mockups.
/// Replace calls to this class with DAL/stored-procedure calls when wiring the database.
/// </summary>
public static class SampleData
{
    public static DataTable GetExpiringSubscriptions()
    {
        var dt = new DataTable();
        dt.Columns.Add("Member ID", typeof(string));
        dt.Columns.Add("Full Name", typeof(string));
        dt.Columns.Add("Plan", typeof(string));
        dt.Columns.Add("Expires", typeof(string));
        dt.Columns.Add("Status", typeof(string));

        dt.Rows.Add("MEM-1043", "Priya Nair", "Monthly Basic", "2026-12-05", "1 day left");
        dt.Rows.Add("MEM-1045", "Sofia Morales", "Quarterly Fit", "2026-12-07", "3 days left");
        dt.Rows.Add("MEM-1046", "Devon Brooks", "VIP Personal", "2026-12-09", "5 days left");
        dt.Rows.Add("MEM-1047", "Hannah Lindqvist", "Student Pass", "2026-12-10", "6 days left");
        dt.Rows.Add("MEM-1044", "Marcus Chen", "Annual Pro", "2026-12-11", "7 days left");
        return dt;
    }

    public static IReadOnlyList<(string Month, decimal Amount, string Label, bool IsPeak)> GetMonthlyRevenueSeries() =>
        new List<(string, decimal, string, bool)>
        {
            ("Jul", 18.2m, "$18.2k", false),
            ("Aug", 19.5m, "$19.5k", false),
            ("Sep", 21.1m, "$21.1k", false),
            ("Oct", 20.4m, "$20.4k", false),
            ("Nov", 22.1m, "$22.1k", false),
            ("Dec", 24.9m, "$24.9k", true)
        };

    public static DataTable GetMembers()
    {
        var dt = new DataTable();
        dt.Columns.Add("ID", typeof(string));
        dt.Columns.Add("Full Name", typeof(string));
        dt.Columns.Add("Phone", typeof(string));
        dt.Columns.Add("Gender", typeof(string));
        dt.Columns.Add("Birth Date", typeof(string));
        dt.Columns.Add("Email", typeof(string));
        dt.Columns.Add("Address", typeof(string));

        dt.Rows.Add("MEM-1042", "Jordan Alvarez", "(555) 234-8910", "Male", "1994-05-14", "jordan.alvarez@mail.com", "418 Oakridge Ave, Apt 4B, Austin, TX 78704");
        dt.Rows.Add("MEM-1043", "Priya Nair", "(555) 391-4420", "Female", "1997-11-02", "priya.nair@mail.com", "210 Congress Ave, Austin, TX 78701");
        dt.Rows.Add("MEM-1044", "Marcus Chen", "(555) 812-0093", "Male", "1989-02-23", "marcus.chen@mail.com", "92 Barton Springs Rd, Austin, TX 78704");
        dt.Rows.Add("MEM-1045", "Sofia Morales", "(555) 604-7712", "Female", "1996-08-19", "sofia.morales@mail.com", "1504 S Lamar Blvd, Austin, TX 78704");
        dt.Rows.Add("MEM-1046", "Devon Brooks", "(555) 745-3189", "Male", "1992-01-30", "devon.brooks@mail.com", "732 E 6th St, Austin, TX 78702");
        dt.Rows.Add("MEM-1047", "Hannah Lindqvist", "(555) 920-6631", "Female", "2001-07-08", "hannah.l@mail.com", "305 Guad St, Austin, TX 78705");
        return dt;
    }

    public static DataTable GetPlans()
    {
        var dt = new DataTable();
        dt.Columns.Add("Plan ID", typeof(string));
        dt.Columns.Add("Plan Name", typeof(string));
        dt.Columns.Add("Duration", typeof(string));
        dt.Columns.Add("Price", typeof(string));
        dt.Columns.Add("Status", typeof(string));
        dt.Columns.Add("Days", typeof(int));
        dt.Columns.Add("NumericPrice", typeof(decimal));
        dt.Columns.Add("Description", typeof(string));

        dt.Rows.Add("PLN-01", "Annual Pro", "365 days", "$380.00", "Active", 365, 380.00m, "Full gym floor access, unlimited group classes, sauna, and 2 guest passes per month.");
        dt.Rows.Add("PLN-02", "Quarterly Fit", "90 days", "$105.00", "Active", 90, 105.00m, "Full gym floor access and 4 group classes per month.");
        dt.Rows.Add("PLN-03", "Monthly Basic", "30 days", "$39.00", "Active", 30, 39.00m, "Standard gym floor and locker room access.");
        dt.Rows.Add("PLN-04", "Student Pass", "30 days", "$29.00", "Active", 30, 29.00m, "Discounted monthly gym floor access with valid student ID.");
        dt.Rows.Add("PLN-05", "VIP Personal", "30 days", "$149.00", "Active", 30, 149.00m, "All-access membership plus 4 personal training sessions per month.");
        return dt;
    }

    public static DataTable GetSubscriptions()
    {
        var dt = new DataTable();
        dt.Columns.Add("Sub ID", typeof(string));
        dt.Columns.Add("Member", typeof(string));
        dt.Columns.Add("Plan", typeof(string));
        dt.Columns.Add("Start Date", typeof(string));
        dt.Columns.Add("End Date", typeof(string));
        dt.Columns.Add("Price", typeof(string));
        dt.Columns.Add("Status", typeof(string));

        dt.Rows.Add("SUB-501", "Jordan Alvarez", "Annual Pro", "2026-01-15", "2027-01-15", "$380.00", "Active");
        dt.Rows.Add("SUB-502", "Priya Nair", "Monthly Basic", "2026-11-05", "2026-12-05", "$39.00", "Expiring Soon");
        dt.Rows.Add("SUB-503", "Marcus Chen", "Annual Pro", "2025-12-11", "2026-12-11", "$380.00", "Expiring Soon");
        dt.Rows.Add("SUB-498", "Derek Cho", "Student Pass", "2026-10-18", "2026-11-17", "$29.00", "Expired");
        dt.Rows.Add("SUB-495", "Nadia Patel", "Quarterly Fit", "2026-09-01", "2026-11-30", "$105.00", "Cancelled");
        return dt;
    }

    public static DataTable GetPayments()
    {
        var dt = new DataTable();
        dt.Columns.Add("Receipt #", typeof(string));
        dt.Columns.Add("Member", typeof(string));
        dt.Columns.Add("Subscription", typeof(string));
        dt.Columns.Add("Method", typeof(string));
        dt.Columns.Add("Amount", typeof(string));
        dt.Columns.Add("Paid Date", typeof(string));

        dt.Rows.Add("RCP-8821", "Jordan Alvarez", "SUB-501", "Card", "$380.00", "2026-12-04");
        dt.Rows.Add("RCP-8820", "Devon Brooks", "SUB-499", "Cash", "$149.00", "2026-12-03");
        dt.Rows.Add("RCP-8819", "Sofia Morales", "SUB-496", "Card", "$105.00", "2026-12-02");
        dt.Rows.Add("RCP-8818", "Hannah Lindqvist", "SUB-494", "Cash", "$29.00", "2026-12-01");
        return dt;
    }

    public static DataTable GetTrainers()
    {
        var dt = new DataTable();
        dt.Columns.Add("ID", typeof(string));
        dt.Columns.Add("Full Name", typeof(string));
        dt.Columns.Add("Specialty", typeof(string));
        dt.Columns.Add("Rate / Hr", typeof(string));
        dt.Columns.Add("Status", typeof(string));
        dt.Columns.Add("Phone", typeof(string));
        dt.Columns.Add("Email", typeof(string));
        dt.Columns.Add("NumericRate", typeof(decimal));

        dt.Rows.Add("TRN-01", "Lucas Vance", "Strength & Conditioning", "$65.00", "Available", "(555) 412-9033", "lucas.vance@ironpulse.fit", 65.00m);
        dt.Rows.Add("TRN-02", "Maya Lin", "HIIT & Cardio", "$55.00", "Available", "(555) 310-8841", "maya.lin@ironpulse.fit", 55.00m);
        dt.Rows.Add("TRN-03", "Omar Farooq", "Mobility & Yoga", "$50.00", "Available", "(555) 782-1940", "omar.farooq@ironpulse.fit", 50.00m);
        dt.Rows.Add("TRN-04", "Tessa Reid", "Olympic Lifting", "$70.00", "On Leave", "(555) 609-5521", "tessa.reid@ironpulse.fit", 70.00m);
        return dt;
    }

    public static DataTable GetTodayAttendance()
    {
        var dt = new DataTable();
        dt.Columns.Add("Member ID", typeof(string));
        dt.Columns.Add("Full Name", typeof(string));
        dt.Columns.Add("Check-In", typeof(string));
        dt.Columns.Add("Check-Out", typeof(string));
        dt.Columns.Add("Status", typeof(string));

        dt.Rows.Add("MEM-1042", "Jordan Alvarez", "02:41 PM", "—", "In Gym");
        dt.Rows.Add("MEM-1045", "Sofia Morales", "01:50 PM", "—", "In Gym");
        dt.Rows.Add("MEM-1044", "Marcus Chen", "11:15 AM", "12:38 PM", "Checked Out");
        dt.Rows.Add("MEM-1043", "Priya Nair", "08:05 AM", "09:12 AM", "Checked Out");
        return dt;
    }
}
