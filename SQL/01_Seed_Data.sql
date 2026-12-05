USE GymManagement;
GO

-- 1) Users
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
    INSERT dbo.Users (Username, [Password], FullName)
    VALUES ('admin', 'admin123', N'Gym Administrator');
GO

-- 2) Plans
IF NOT EXISTS (SELECT 1 FROM dbo.Plans)
BEGIN
    INSERT dbo.Plans (PlanName, DurationDays, Price, [Description], IsActive) VALUES
    (N'Annual Pro',    365, 380.00, N'Full gym floor access, unlimited group classes, sauna, and 2 guest passes per month.', 1),
    (N'Quarterly Fit',  90, 105.00, N'Full gym floor access and 4 group classes per month.', 1),
    (N'Monthly Basic',  30,  39.00, N'Standard gym floor and locker room access.', 1),
    (N'Student Pass',   30,  29.00, N'Discounted monthly gym floor access with valid student ID.', 1),
    (N'VIP Personal',   30, 149.00, N'All-access membership plus 4 personal training sessions per month.', 1);
END
GO

-- 3) Members
IF NOT EXISTS (SELECT 1 FROM dbo.Members)
BEGIN
    INSERT dbo.Members (FullName, Phone, Gender, Email, BirthDate, Address, JoinDate) VALUES
    (N'Ahmed Hassan', '01000000001', 'Male',   N'ahmed.hassan@mail.com', '1994-05-14', N'15 El Tahrir St, Cairo',    '20260105'),
    (N'Mona Ali',     '01000000002', 'Female', N'mona.ali@mail.com',     '1997-11-02', N'22 Abbas El Akkad, Cairo',  '20260108'),
    (N'Omar Samir',   '01000000003', 'Male',   N'omar.samir@mail.com',   '1989-02-23', N'8 Makram Ebeid, Cairo',     '20260110'),
    (N'Sara Nabil',   '01000000004', 'Female', N'sara.nabil@mail.com',   '1996-08-19', N'40 Dokki St, Giza',         '20260113'),
    (N'Youssef Adel', '01000000005', 'Male',   N'youssef.adel@mail.com', '1992-01-30', N'11 Maadi Degla, Cairo',     '20260115'),
    (N'Nada Tarek',   '01000000006', 'Female', N'nada.tarek@mail.com',   '2001-07-08', N'5 Zamalek St, Cairo',       '20260119'),
    (N'Karim Hany',   '01000000007', 'Male',   N'karim.hany@mail.com',   '1995-03-12', N'19 Heliopolis, Cairo',      '20260122'),
    (N'Jana Ashraf',  '01000000008', 'Female', N'jana.ashraf@mail.com',  '1999-09-25', N'33 Sheikh Zayed, Giza',     '20260125'),
    (N'Mahmoud Eid',  '01000000009', 'Male',   N'mahmoud.eid@mail.com',  '1991-12-04', N'7 Mohandessin, Giza',       '20260201'),
    (N'Rania Fathy',  '01000000010', 'Female', N'rania.fathy@mail.com',  '1998-06-17', N'14 New Cairo, Cairo',       '20260203');
END
GO

-- 4) Trainers
IF NOT EXISTS (SELECT 1 FROM dbo.Trainers)
BEGIN
    INSERT dbo.Trainers (FullName, Phone, Email, Specialty, HourlyRate, IsAvailable) VALUES
    (N'Lucas Vance',  '01110000001', N'lucas.vance@ironpulse.fit', N'Strength & Conditioning', 65.00, 1),
    (N'Maya Lin',     '01110000002', N'maya.lin@ironpulse.fit',    N'HIIT & Cardio',           55.00, 1),
    (N'Omar Farooq',  '01110000003', N'omar.farooq@ironpulse.fit', N'Mobility & Yoga',         50.00, 1),
    (N'Tessa Reid',   '01110000004', N'tessa.reid@ironpulse.fit',  N'Olympic Lifting',         70.00, 0);
END
GO

-- 5) Subscriptions: one per member, plans rotate, all still active
IF NOT EXISTS (SELECT 1 FROM dbo.Subscriptions)
BEGIN
    DECLARE @PlanCount int  = (SELECT COUNT(*) FROM dbo.Plans);
    DECLARE @Today     date = CONVERT(date, GETDATE());

    INSERT dbo.Subscriptions (MemberID, PlanID, StartDate, EndDate, Status)
    SELECT m.MemberID,
           p.PlanID,
           DATEADD(day, -5, @Today),
           DATEADD(day, p.DurationDays - 5, @Today),
           'Active'
    FROM (SELECT MemberID, ROW_NUMBER() OVER (ORDER BY MemberID) AS rn
          FROM dbo.Members) m
    JOIN (SELECT PlanID, DurationDays, ROW_NUMBER() OVER (ORDER BY PlanID) AS rn
          FROM dbo.Plans) p
      ON p.rn = ((m.rn - 1) % @PlanCount) + 1;
END
GO

-- 6) Payments: real plan price + admin's real UserID
IF NOT EXISTS (SELECT 1 FROM dbo.Payments)
BEGIN
    DECLARE @AdminID int = (SELECT UserID FROM dbo.Users WHERE Username = 'admin');

    INSERT dbo.Payments (SubscriptionID, Amount, PaymentDate, PaymentMethod, UserID)
    SELECT s.SubscriptionID, p.Price, s.StartDate, 'Cash', @AdminID
    FROM dbo.Subscriptions s
    JOIN dbo.Plans p ON p.PlanID = s.PlanID;
END
GO

-- 7) Attendance data (some still in gym, some checked out)
IF NOT EXISTS (SELECT 1 FROM dbo.Attendance)
BEGIN
    INSERT dbo.Attendance (MemberID, CheckInTime, CheckOutTime)
    SELECT TOP 3 MemberID, DATEADD(hour, -2, SYSDATETIME()), NULL
    FROM dbo.Members
    ORDER BY MemberID ASC;

    INSERT dbo.Attendance (MemberID, CheckInTime, CheckOutTime)
    SELECT TOP 2 MemberID, DATEADD(hour, -5, SYSDATETIME()), DATEADD(hour, -3, SYSDATETIME())
    FROM dbo.Members
    ORDER BY MemberID DESC;
END
GO

-- Quick verification
SELECT 'Users' AS TableName, COUNT(*) AS Rows FROM dbo.Users
UNION ALL SELECT 'Plans',         COUNT(*) FROM dbo.Plans
UNION ALL SELECT 'Members',       COUNT(*) FROM dbo.Members
UNION ALL SELECT 'Trainers',      COUNT(*) FROM dbo.Trainers
UNION ALL SELECT 'Subscriptions', COUNT(*) FROM dbo.Subscriptions
UNION ALL SELECT 'Payments',      COUNT(*) FROM dbo.Payments
UNION ALL SELECT 'Attendance',    COUNT(*) FROM dbo.Attendance;
GO
