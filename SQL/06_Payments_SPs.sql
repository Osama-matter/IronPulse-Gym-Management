USE GymDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_AddPayment @SubscriptionID int,@Amount decimal(12,2),@PaymentDate date,@PaymentMethod nvarchar(10),@UserID int AS BEGIN SET NOCOUNT ON; IF @Amount<=0 THROW 50008,'Amount must be greater than zero.',1; IF @PaymentMethod NOT IN('Cash','Card') THROW 50009,'Payment method must be Cash or Card.',1; IF NOT EXISTS(SELECT 1 FROM Subscriptions WHERE SubscriptionID=@SubscriptionID) THROW 50010,'Subscription does not exist.',1; INSERT Payments(SubscriptionID,Amount,PaymentDate,PaymentMethod,UserID) VALUES(@SubscriptionID,@Amount,@PaymentDate,@PaymentMethod,@UserID); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetAllPayments AS BEGIN SET NOCOUNT ON; SELECT p.PaymentID,p.SubscriptionID,p.Amount,p.PaymentDate,p.PaymentMethod,p.UserID,u.FullName UserName FROM Payments p JOIN Users u ON u.UserID=p.UserID ORDER BY p.PaymentDate DESC,p.PaymentID DESC; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetPaymentsBySubscription @SubscriptionID int AS BEGIN SET NOCOUNT ON; SELECT * FROM Payments WHERE SubscriptionID=@SubscriptionID ORDER BY PaymentDate DESC; END;
GO