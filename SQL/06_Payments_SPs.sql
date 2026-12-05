USE GymManagement;
GO

CREATE OR ALTER PROCEDURE dbo.sp_AddPayment
    @SubscriptionID int,
    @Amount         decimal(12,2),
    @PaymentDate    date,
    @PaymentMethod  nvarchar(10),
    @UserID         int,
    @NewPaymentID   int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Amount <= 0
        THROW 50008, 'Amount must be greater than zero.', 1;

    IF @PaymentMethod NOT IN ('Cash', 'Card')
        THROW 50009, 'Payment method must be Cash or Card.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Subscriptions WHERE SubscriptionID = @SubscriptionID)
        THROW 50010, 'Subscription does not exist.', 1;

    INSERT INTO dbo.Payments (SubscriptionID, Amount, PaymentDate, PaymentMethod, UserID)
    VALUES (@SubscriptionID, @Amount, @PaymentDate, @PaymentMethod, @UserID);

    SET @NewPaymentID = SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetAllPayments
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pay.PaymentID,
        pay.SubscriptionID,
        m.FullName AS MemberName,
        pay.Amount,
        pay.PaymentDate,
        pay.PaymentMethod,
        pay.UserID,
        u.FullName AS UserName
    FROM dbo.Payments pay
    JOIN dbo.Subscriptions s ON s.SubscriptionID = pay.SubscriptionID
    JOIN dbo.Members m       ON m.MemberID       = s.MemberID
    JOIN dbo.Users u         ON u.UserID         = pay.UserID
    ORDER BY pay.PaymentDate DESC, pay.PaymentID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetPaymentsBySubscription
    @SubscriptionID int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PaymentID,
        SubscriptionID,
        Amount,
        PaymentDate,
        PaymentMethod,
        UserID
    FROM dbo.Payments
    WHERE SubscriptionID = @SubscriptionID
    ORDER BY PaymentDate DESC;
END;
GO
