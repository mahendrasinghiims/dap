IF OBJECT_ID('dbo.tbl_PSTPayable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_PSTPayable
    (
        ID DECIMAL(18, 0) IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        CompanyName NVARCHAR(200) NOT NULL,
        MonthName NVARCHAR(50) NULL,
        MonthNo INT NULL,
        TotalPSTPaid DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalPSTPaid DEFAULT (0),
        TotalPSTReceived DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalPSTReceived DEFAULT (0),
        TotalPSTPayable DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalPSTPayable DEFAULT (0),
        TotalAmountPaid DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalAmountPaid DEFAULT (0),
        TotalBalance DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalBalance DEFAULT (0),
        IsQuaterly BIT NOT NULL CONSTRAINT DF_tbl_PSTPayable_IsQuaterly DEFAULT (0),
        QuarterName NVARCHAR(10) NULL,
        IsPenality BIT NOT NULL CONSTRAINT DF_tbl_PSTPayable_IsPenality DEFAULT (0),
        PenalityAmount DECIMAL(18, 2) NULL,
        PenalityAmountPaid DECIMAL(18, 2) NULL,
        PSTFileName NVARCHAR(MAX) NULL,
        Remarks NVARCHAR(500) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_tbl_PSTPayable_CreatedDate DEFAULT (GETDATE()),
        UpdatedDate DATETIME NOT NULL CONSTRAINT DF_tbl_PSTPayable_UpdatedDate DEFAULT (GETDATE())
    );
END
GO
