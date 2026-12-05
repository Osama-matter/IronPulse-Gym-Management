USE GymDB;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE Username='admin') INSERT dbo.Users(Username,[Password],FullName) VALUES('admin','admin123',N'Gym Administrator');
IF NOT EXISTS(SELECT 1 FROM dbo.Plans)
BEGIN INSERT dbo.Plans(PlanName,DurationDays,Price) VALUES(N'Basic 30',30,500),(N'Standard 90',90,1200),(N'Premium 180',180,2100),(N'Annual',365,3800),(N'Week Pass',7,180); END
IF NOT EXISTS(SELECT 1 FROM dbo.Members)
BEGIN INSERT dbo.Members(FullName,Phone,Gender,JoinDate) VALUES(N'Ahmed Hassan','01000000001','Male','2026-01-05'),(N'Mona Ali','01000000002','Female','2026-01-08'),(N'Omar Samir','01000000003','Male','2026-01-10'),(N'Sara Nabil','01000000004','Female','2026-01-13'),(N'Youssef Adel','01000000005','Male','2026-01-15'),(N'Nada Tarek','01000000006','Female','2026-01-19'),(N'Karim Hany','01000000007','Male','2026-01-22'),(N'Jana Ashraf','01000000008','Female','2026-01-25'),(N'Mahmoud Eid','01000000009','Male','2026-02-01'),(N'Rania Fathy','01000000010','Female','2026-02-03'); END
IF NOT EXISTS(SELECT 1 FROM dbo.Trainers) INSERT dbo.Trainers(FullName,Phone,Specialty,Salary) VALUES(N'Ahmed Coach','01110000001',N'Fitness',9000),(N'Mariam Coach','01110000002',N'Yoga',8500),(N'Hossam Coach','01110000003',N'Bodybuilding',11000);
IF NOT EXISTS(SELECT 1 FROM dbo.Subscriptions) INSERT dbo.Subscriptions(MemberID,PlanID,StartDate,EndDate,Status) SELECT TOP 10 m.MemberID,p.PlanID,DATEADD(day,-20,CONVERT(date,GETDATE())),DATEADD(day,p.DurationDays-20,CONVERT(date,GETDATE())),'Active' FROM dbo.Members m CROSS JOIN dbo.Plans p ORDER BY m.MemberID,p.PlanID;
IF NOT EXISTS(SELECT 1 FROM dbo.Payments) INSERT dbo.Payments(SubscriptionID,Amount,PaymentDate,PaymentMethod,UserID) SELECT SubscriptionID,500,StartDate,'Cash',1 FROM dbo.Subscriptions;
IF NOT EXISTS(SELECT 1 FROM dbo.Attendance) INSERT dbo.Attendance(MemberID,CheckInTime) SELECT TOP 5 MemberID,DATEADD(hour,-2,SYSDATETIME()) FROM dbo.Members ORDER BY MemberID;